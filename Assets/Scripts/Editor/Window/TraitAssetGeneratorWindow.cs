using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

public class TraitAssetGeneratorWindow : ExtendedEditorWindow
{
    private Object _sourceFolder;
    private string _sourceNameDelimiter = string.Empty;

    private Object _definitionsFolder;
    private Object _prefabsFolder;

    private List<(string message, MessageType type)> _generateDefinitionsResult = new();
    private List<(string message, MessageType type)> _generatePrefabsResult = new();

    private Vector2 _definitionsResultScrollPos;
    private Vector2 _prefabsResultScrollPos;

    [MenuItem("Tools/PudgyWorld/Trait Asset Generator")]
    public static void Open()
    {
        GetWindow<TraitAssetGeneratorWindow>();
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Folders", EditorStyles.boldLabel);
        _sourceFolder = EditorGUILayout.ObjectField("Source Folder", _sourceFolder, typeof(Object), false);
        _definitionsFolder = EditorGUILayout.ObjectField("Definitions Folder", _definitionsFolder, typeof(Object), false);
        _prefabsFolder = EditorGUILayout.ObjectField("Prefabs Folder", _prefabsFolder, typeof(Object), false);
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Config", EditorStyles.boldLabel);
        _sourceNameDelimiter = EditorGUILayout.TextField("Source Name Delimiter", _sourceNameDelimiter);
        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();

        DrawDefinitionsSection();

        DrawPrefabsSection();
        
        EditorGUILayout.EndHorizontal();
    }

    private void DrawDefinitionsSection()
    {
        EditorGUILayout.BeginVertical();

        if (GUILayout.Button("Generate Definitions"))
        {
            _generateDefinitionsResult = GenerateTraitDefinitions();
        }
        EditorGUILayout.Space();

        DrawResultsSection(_generateDefinitionsResult, ref _definitionsResultScrollPos);
        EditorGUILayout.EndVertical();
    }

    private void DrawPrefabsSection()
    {
        EditorGUILayout.BeginVertical();

        if (GUILayout.Button("Generate Prefabs"))
        {
            _generatePrefabsResult = GenerateTraitPrefabs();
        }
        EditorGUILayout.Space();

        DrawResultsSection(_generatePrefabsResult, ref _prefabsResultScrollPos);
        EditorGUILayout.EndVertical();
    }

    private void DrawResultsSection(List<(string message, MessageType type)> results, ref Vector2 scrollPos)
    {
        if (results == null || results.Count == 0) return;

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        foreach (var result in results)
        {
            EditorGUILayout.HelpBox(result.message, result.type);
        }

        EditorGUILayout.EndScrollView();
    }

    private List<(string, MessageType)> GenerateTraitDefinitions()
    {
        List<(string, MessageType)> result = new();

        if (_sourceFolder == null) { result.Add(("No source folder assigned.", MessageType.Error)); return result; }
        if (_definitionsFolder == null) { result.Add(("No definitions folder assigned.", MessageType.Error)); return result; }

        if (!FolderIsValid(_sourceFolder, out var sourcePath, out var sourceValidationResult)) { result.Add(sourceValidationResult); return result; }
        if (!FolderIsValid(_definitionsFolder, out var definitionsPath, out var definitionValidationResult)) { result.Add(definitionValidationResult); return result; }

        if (!TryGetSourceModels(sourcePath, out var models, out var getSourceModelsResult)) { result.Add(getSourceModelsResult); return result; };

        if (string.IsNullOrEmpty(_sourceNameDelimiter)) { result.Add(("No source name delimiter specified.", MessageType.Error)); return result; }

        int processCount = 0;
        int newDefinitionCount = 0;
        int skippedDefinitionCount = 0;

        bool processCanceled = false;

        try
        {
            foreach (var model in models)
            {
                processCount++;

                processCanceled = EditorUtility.DisplayCancelableProgressBar($"Processing {model.name}", $"Model {processCount}/{models.Count}", processCount / (float)models.Count);
                if (processCanceled) { result.Add(("Process canceled by user.", MessageType.Warning)); break; }

                string name = model.name.ToLower();
                string assetName = $"{name}.asset";
                string fullPath = definitionsPath + $"/{assetName}";

                // skip if already exists
                if (AssetDatabase.LoadAssetAtPath<TraitDefinition>(fullPath) != null)
                {
                    skippedDefinitionCount++;
                    continue;
                }

                // try deducing the trait type based on the name
                if (!TryGetTraitType(name, out var traitType))
                {
                    result.Add(($"Failed to deduct the trait type of model {fullPath}", MessageType.Warning));
                    continue;
                }

                // try deducing the display name based on the name
                if (!TryGetDisplayName(name, out var displayName))
                {
                    result.Add(($"Failed to deduct the display name of model {fullPath}", MessageType.Warning));
                    continue;
                }

                // try deducing the trait rarity based on the name
                if (!TryGetRarity(name, out var rarity))
                {
                    result.Add(($"Failed to deduct the rarity of model {fullPath}", MessageType.Warning));
                    continue;
                }

                TraitDefinition newInstance = CreateInstance<TraitDefinition>();
                newInstance.AssignID(name);
                newInstance.AssignType(traitType);
                newInstance.AssignDisplayName(displayName);
                newInstance.AssignRarity(rarity);

                AssetDatabase.CreateAsset(newInstance, fullPath);

                newDefinitionCount++;
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        if (processCanceled) return result;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        result.Add(($"Generated {newDefinitionCount} definitions. Skipped {skippedDefinitionCount} definitions.", MessageType.Info));

        return result;

        bool TryGetTraitType(string name, out TraitType type)
        {
            type = TraitType.Skin;

            if (string.IsNullOrEmpty(name)) return false;
            var split = name.Split(_sourceNameDelimiter);
            if (split.Length <= 0) return false;
            var first = split.First().ToLower();

            foreach (var value in System.Enum.GetValues(typeof(TraitType)))
            {
                if (value is not TraitType currentType) continue;

                if (!first.Equals(currentType.ToString().ToLower())) continue;

                type = currentType;
                return true;
            }

            return false;
        }

        bool TryGetDisplayName(string name, out string displayName)
        {
            displayName = name;
            if (string.IsNullOrEmpty(name)) return false;

            var split = name.Split(_sourceNameDelimiter);
            if (split.Length < 3) return false;

            var list = split.ToList();

            // assume first is TraitType and last is Rarity
            list.RemoveAt(0);
            list.RemoveAt(list.Count - 1);

            displayName = "";
            for (int i = 0; i < list.Count; i++)
            {
                displayName += list[i].FirstCharacterToUpper();
                if (i < list.Count - 1) displayName += " ";
            }

            return true;
        }

        bool TryGetRarity(string name, out TraitRarity rarity)
        {
            rarity = TraitRarity.Common;
            if (string.IsNullOrEmpty(name)) return false;

            var split = name.Split(_sourceNameDelimiter);
            if (split.Length <= 0) return false;
            var last = split.Last().ToLower();

            foreach (var value in System.Enum.GetValues(typeof(TraitRarity)))
            {
                if (value is not TraitRarity currentRarity) continue;

                if (!last.Equals(currentRarity.ToString().ToLower())) continue;

                rarity = currentRarity;
                return true;
            }

            return false;
        }
    }

    private List<(string, MessageType)> GenerateTraitPrefabs()
    {
        List<(string, MessageType)> result = new();

        if (_sourceFolder == null) { result.Add(("No source folder assigned.", MessageType.Error)); return result; }
        if (_definitionsFolder == null) { result.Add(("No definitions folder assigned.", MessageType.Error)); return result; }
        if (_prefabsFolder == null) { result.Add(("No prefabs folder assigned.", MessageType.Error)); return result; }

        if (!FolderIsValid(_sourceFolder, out var sourcePath, out var sourceValidationResult)) { result.Add(sourceValidationResult); return result; }
        if (!FolderIsValid(_definitionsFolder, out var definitionsPath, out var definitionValidationResult)) { result.Add(definitionValidationResult); return result; }
        if (!FolderIsValid(_prefabsFolder, out var prefabsPath, out var prefabValidationResult)) { result.Add(prefabValidationResult); return result; }

        if (!TryGetSourceModels(sourcePath, out var models, out var getSourceModelsResult)) { result.Add(getSourceModelsResult); return result; }

        if (AssetDatabase.FindAssets($"t:{nameof(TraitDefinition)}", new[] { definitionsPath }).Length == 0) { result.Add(("No definitions found at definitions folder. Generate definitions before prefabs.", MessageType.Error)); return result; }

        int processCount = 0;
        int newPrefabCount = 0;
        int skippedPrefabCount = 0;

        bool processCanceled = false;
        List<(GameObject newObject, string path)> assetsToSave = new();

        try
        {
            foreach (var model in models)
            {
                processCount++;

                processCanceled = EditorUtility.DisplayCancelableProgressBar($"Processing {model.name}", $"Model {processCount}/{models.Count}", processCount / (float)models.Count);
                if (processCanceled) { result.Add(("Process canceled by user.", MessageType.Warning)); break; }

                string name = model.name.ToLower();
                string prefabName = $"{name}.prefab";
                string assetName = $"{name}.asset";
                string fullPath = prefabsPath + $"/{prefabName}";
                string definitionAssetPath = definitionsPath + $"/{assetName}";

                // skip if already exists
                if (AssetDatabase.LoadAssetAtPath<GameObject>(fullPath) != null)
                {
                    skippedPrefabCount++;
                    continue;
                }

                // skip if no corresponding trait definition
                TraitDefinition correspondingDefinition = AssetDatabase.LoadAssetAtPath<TraitDefinition>(definitionAssetPath);
                if (correspondingDefinition == null)
                {
                    result.Add(($"The definitions folder doesn't contain a definition for {prefabName}.", MessageType.Warning));

                    skippedPrefabCount++;
                    continue;
                }

                // construct new prefab
                GameObject newObject = new GameObject(name);
                PlayerTrait newTrait = newObject.AddComponent<PlayerTrait>();
                GameObject newModel = PrefabUtility.InstantiatePrefab(model) as GameObject;
                newModel.transform.SetParent(newObject.transform);

                newTrait.AssignDefinition(correspondingDefinition);
                newTrait.AssignSkinnedMeshRenderer(newModel.GetComponentsInChildren<SkinnedMeshRenderer>());

                // queue for saving
                assetsToSave.Add((newObject, fullPath));

                newPrefabCount++;
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        if (processCanceled) return result;

        try
        {
            AssetDatabase.StartAssetEditing();

            // save all assets after
            for (int i = 0; i < assetsToSave.Count; i++)
            {
                var pair = assetsToSave[i];

                EditorUtility.DisplayProgressBar($"Saving prefab {pair.newObject.name}...", $"Prefab {i + 1}/{assetsToSave.Count}", i / (float)assetsToSave.Count);

                PrefabUtility.SaveAsPrefabAsset(pair.newObject, pair.path);
                DestroyImmediate(pair.newObject);
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            AssetDatabase.StopAssetEditing();
        }

        result.Add(($"Generated {newPrefabCount} prefabs. Skipped {skippedPrefabCount} prefabs.", MessageType.Info));

        return result;
    }

    private bool FolderIsValid(Object folder, out string path, out (string, MessageType) result)
    {
        result = default;

        // validate source folder
        path = AssetDatabase.GetAssetPath(folder);
        if (!AssetDatabase.IsValidFolder(path))
        {
            result = ($"{folder.name} is not a valid folder.", MessageType.Error);
            return false;
        }

        return true;
    }

    private bool TryGetSourceModels(string sourcePath, out List<GameObject> models, out (string, MessageType) result)
    {
        models = new();
        result = default;

        string[] traitGUIDs = AssetDatabase.FindAssets("t:Model", new[] { sourcePath });
        if (traitGUIDs.Length <= 0)
        {
            result = ("Source folder doesn't contain any models.", MessageType.Warning);
            return false;
        }

        foreach (var guid in traitGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            models.Add(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        }
        return true;
    }
}
