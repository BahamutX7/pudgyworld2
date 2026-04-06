using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(ModuleSyncManager))]
public class ModuleSyncManagerEditor : Editor
{
    private const float RowPaddingY = 6f;
    private const float RowMinHeightLines = 1f;
    private const float RowMaxHeight = 220f;

    private ModuleSyncManager _moduleSyncer;

    // Set by event handler (possibly from any thread). Consumed on main thread in EditorUpdate.
    private volatile bool _needsRepaint;

    // Snapshot used for rendering (only touched on main thread)
    private List<Row> _cachedRows = new List<Row>(128);
    private int _lastSeenModulesSignature;

    // UI state
    private bool _modulesFoldout = true;
    private string _ownerSearch = "";
    private ushort? _ownerSearchParsed;
    private Vector2 _scroll;

    // Only rebuild UI cache when something actually changed (event or poll)
    private bool _cacheDirty = true;

    private void OnEnable()
    {
        _moduleSyncer = (ModuleSyncManager)target;

        if (_moduleSyncer != null)
        {
            _moduleSyncer.OnServerModuleChanged += HandleServerModuleChanged;
            _lastSeenModulesSignature = ComputeModulesSignatureSafe(_moduleSyncer.Modules);
            _cacheDirty = true;
            RebuildCacheIfNeeded();
        }

        EditorApplication.update += EditorUpdate;
    }

    private void OnDisable()
    {
        if (_moduleSyncer != null)
            _moduleSyncer.OnServerModuleChanged -= HandleServerModuleChanged;

        EditorApplication.update -= EditorUpdate;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (_moduleSyncer == null)
            _moduleSyncer = (ModuleSyncManager)target;

        if (_moduleSyncer == null)
        {
            EditorGUILayout.HelpBox("ModuleSyncManager target is null.", MessageType.Warning);
            return;
        }

        EditorGUILayout.Space(8);

        DrawRuntimeHeader();

        EditorGUILayout.Space(6);

        _modulesFoldout = EditorGUILayout.Foldout(_modulesFoldout, "Modules", true);
        if (_modulesFoldout)
        {
            DrawModuleSearchBar();
            EditorGUILayout.Space(4);

            // Ensure rows are up to date before drawing.
            RebuildCacheIfNeeded();

            DrawModulesList();
        }
    }

    private void DrawRuntimeHeader()
    {
        EditorGUILayout.LabelField("Runtime", EditorStyles.boldLabel);

        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.LabelField("ID", _moduleSyncer.id.ToString());

            var behaviourStr = _moduleSyncer.ToString();
            if (!string.IsNullOrEmpty(behaviourStr))
                EditorGUILayout.LabelField("Info", behaviourStr, EditorStyles.wordWrappedLabel);
        }
    }

    private void DrawModuleSearchBar()
    {
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.LabelField("Search", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            _ownerSearch = EditorGUILayout.TextField(new GUIContent("Owner UID"), _ownerSearch);
            if (EditorGUI.EndChangeCheck())
            {
                _ownerSearchParsed = TryParseUShort(_ownerSearch, out var parsed) ? parsed : (ushort?)null;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(new GUIContent("Tip"),
                    new GUIContent("Enter an Owner UID to filter modules. Leave blank to show all."),
                    EditorStyles.miniLabel);

                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Clear", GUILayout.Width(60)))
                {
                    _ownerSearch = "";
                    _ownerSearchParsed = null;
                    GUI.FocusControl(null);
                }
            }
        }
    }

    private void DrawModulesList()
    {
        var modules = _moduleSyncer.Modules;
        if (modules == null)
        {
            EditorGUILayout.HelpBox("Modules is null.", MessageType.Info);
            return;
        }

        // Count matches for current filter
        int total = modules.Count;
        int shown = _cachedRows.Count;

        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.LabelField($"Showing {shown} / {total}", EditorStyles.miniLabel);
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Refresh", GUILayout.Width(70)))
            {
                _cacheDirty = true;
                RebuildCacheIfNeeded();
            }
        }

        if (total == 0)
        {
            EditorGUILayout.HelpBox("No modules.", MessageType.Info);
            return;
        }

        if (shown == 0)
        {
            EditorGUILayout.HelpBox("No modules match the current filter.", MessageType.Info);
            return;
        }

        // Header row
        using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
        {
            GUILayout.Label("Owner UID", EditorStyles.boldLabel, GUILayout.Width(80));
            GUILayout.Label("Local ID", EditorStyles.boldLabel, GUILayout.Width(60));
            GUILayout.Label("Module", EditorStyles.boldLabel);
        }

        // Scrollable list
        _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.MinHeight(120), GUILayout.MaxHeight(320));
        try
        {
            for (int i = 0; i < _cachedRows.Count; i++)
            {
                var row = _cachedRows[i];

                using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(row.OwnerUID.ToString(), GUILayout.Width(80));
                    EditorGUILayout.LabelField(row.LocalModuleID.ToString(), GUILayout.Width(60));

                    string text = row.ModuleString ?? "null";

                    // Compute available width for the module column inside the horizontal scope.
                    // Subtract the fixed columns + a little safety for margins/scrollbar.
                    float available =
                        EditorGUIUtility.currentViewWidth
                        - 80f - 60f
                        - 40f; // fudge for padding/scrollbar

                    available = Mathf.Max(100f, available);

                    // Calculate wrapped height for the selectable label.
                    float textHeight = EditorStyles.wordWrappedLabel.CalcHeight(new GUIContent(text), available);

                    float minHeight = EditorGUIUtility.singleLineHeight * RowMinHeightLines;
                    float rowHeight = Mathf.Clamp(textHeight + RowPaddingY, minHeight, RowMaxHeight);

                    EditorGUILayout.SelectableLabel(
                        text,
                        EditorStyles.wordWrappedLabel,
                        GUILayout.Height(rowHeight)
                    );
                }
            }
        }
        finally
        {
            EditorGUILayout.EndScrollView();
        }
    }

    private void HandleServerModuleChanged()
    {
        // May run off-main-thread: do NOT touch Unity APIs.
        // Mark cache dirty and request a repaint on main thread.
        _cacheDirty = true;
        _needsRepaint = true;
    }

    private void EditorUpdate()
    {
        if (_moduleSyncer == null)
            return;

        // Event-driven repaint: repaint immediately even if mouse isn't hovering.
        if (_needsRepaint)
        {
            _needsRepaint = false;

            // Ensure our cached rows are rebuilt on the main thread before repaint
            _lastSeenModulesSignature = ComputeModulesSignatureSafe(_moduleSyncer.Modules);
            RebuildCacheIfNeeded();

            Repaint();
            return;
        }

        // Fallback poll: catch cases where the subscription wasn't attached to the live instance.
        var currentSig = ComputeModulesSignatureSafe(_moduleSyncer.Modules);
        if (currentSig != _lastSeenModulesSignature)
        {
            _lastSeenModulesSignature = currentSig;
            _cacheDirty = true;
            RebuildCacheIfNeeded();
            Repaint();
        }
    }

    private void RebuildCacheIfNeeded()
    {
        if (!_cacheDirty)
            return;

        _cacheDirty = false;

        var modules = _moduleSyncer != null ? _moduleSyncer.Modules : null;
        _cachedRows.Clear();

        if (modules == null || modules.Count == 0)
            return;

        // Filter (optional)
        ushort? filterOwner = _ownerSearchParsed;
        bool useFilter = filterOwner.HasValue;

        // Stable ordering for readability
        foreach (var kvp in modules.OrderBy(k => k.Key.ownerUID).ThenBy(k => k.Key.localModuleID))
        {
            var id = kvp.Key;

            if (useFilter && id.ownerUID != filterOwner.Value)
                continue;

            var module = kvp.Value;

            _cachedRows.Add(new Row
            {
                OwnerUID = id.ownerUID,
                LocalModuleID = id.localModuleID,
                ModuleString = module != null ? module.ToString() : null
            });
        }
    }

    private static bool TryParseUShort(string s, out ushort value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(s))
            return false;

        s = s.Trim();

        // Allow decimal only (cleaner for debugging); extend if you want hex.
        return ushort.TryParse(s, out value);
    }

    private static int ComputeModulesSignatureSafe(IReadOnlyDictionary<ModuleID, BaseObjectModule> modules)
    {
        if (modules == null)
            return 0;

        unchecked
        {
            int hash = 17;
            hash = (hash * 31) + modules.Count;

            foreach (var kvp in modules)
            {
                hash = (hash * 31) + kvp.Key.GetHashCode();
                hash = (hash * 31) + (kvp.Value != null ? kvp.Value.GetHashCode() : 0);
            }

            return hash;
        }
    }

    private struct Row
    {
        public ushort OwnerUID;
        public byte LocalModuleID;
        public string ModuleString;
    }
}
#endif
