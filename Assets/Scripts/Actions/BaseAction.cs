using PurrNet.Packing;
using System;
using System.Threading.Tasks;
using UnityEngine;

public abstract class BaseAction<TArgs, TResult>
    where TArgs : struct, IPackedAuto
    where TResult : struct, IPackedAuto
{
    public abstract ActionType ActionType { get; }

    public TArgs Args { get; private set; }

    protected BaseObject _sourceObj;
    protected BaseCharacter _sourceCharacter;

    public BaseAction(TArgs args) { Args = args; }

    public abstract bool TryResolveArgs();
    public abstract bool TryPerformAction(out ActionResult result, bool skipValidation = false);
    public abstract Task OnResolveConflictFailed();
    protected abstract void OnActionValidated(TResult castedResult);
    protected abstract bool TryRestoreOriginalState();
    protected abstract bool TryCorrectMismatchedResults(TResult castedResult);
    protected abstract void InvokeFinalEvents(TResult castedResult);

    public void OnActionValidated(ActionResult validActionResult)
    {
        if (validActionResult.context is not TResult castedResult) 
        { 
            Debug.LogError($"({GetType()}) Failed to cast the server's result into a {typeof(TResult)}. " +
                $"Server's result: {validActionResult.context?.ToString() ?? null}"
            );
            return; }

        OnActionValidated(castedResult);
        InvokeFinalEvents(castedResult);
    }

    public bool TryResolveConflict(ActionResult prediction, ActionResult result)
    {
        Debug.LogWarning($"({GetType()}) Resolving conflict between:\nPREDICTION:\n{prediction}\nREAL RESULT:\n{result}");

        if (result.result != ActionResult.ResultMode.Success)
        {
            try
            {
                if (!TryRestoreOriginalState()) return false;
            }
            catch (Exception e)
            {
                Debug.LogError($"({GetType()}) Caught an error in TryRestoreOriginalState: {e.Message}\n{e.StackTrace}");
                return false;
            }
        }
        else
        {
            if (result.context is not TResult castedResult) { Debug.LogError($"({GetType()}) Failed to cast the server's result into a {typeof(TResult)}."); return false; }

            try
            {
                if (!TryCorrectMismatchedResults(castedResult)) return false;

                InvokeFinalEvents(castedResult);
            }
            catch (Exception e)
            {
                Debug.LogError($"({GetType()}) Caught an error in TryCorrectMismatchedResults: {e.Message}\n{e.StackTrace}");
                return false;
            }
        }

        Debug.Log($"({GetType()}) Successfully resolved the conflict between:\nPREDICTION:\n{prediction}\nREAL RESULT:\n{result}");
        return true;
    }

    protected bool TryResolveSource(ushort source)
    {
        if (!ObjectManager.TryGetObject(source, out _sourceObj)) { Debug.LogError($"(PickUpAction) Failed to get the Source of the action through ObjectManager with UID: {source}"); return false; }
        if (_sourceObj is not BaseCharacter character) { Debug.LogError($"(PickUpAction) Failed to convert the source into a BaseCharacter."); return false; }
        _sourceCharacter = character;

        return true;
    }
}
