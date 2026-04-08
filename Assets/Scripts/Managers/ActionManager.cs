using PurrNet;
using PurrNet.Packing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ActionManager : NetworkBehaviour
{
    public static ActionManager Instance { get; private set; }

    
    public static async void ProcessAction<TArgs, TResult>(ActionType actionType, TArgs args, bool allowRetry = true)
        where TArgs : struct, IPackedAuto
        where TResult : struct, IPackedAuto, IEquatable<TResult>
    {
        if (Instance == null) return;

        ActionResult localResult = default;
        BaseAction<TArgs, TResult> baseAction = null;

        // Pack args once (original packs right before server call; safe to do earlier)
        var packedArgs = Packer.PackToBytes(args);

        if (!Instance.isServer)
        {
            localResult = Instance.TryPredictLocal(actionType, packedArgs, out baseAction);
            if (localResult.result != ActionResult.ResultMode.Success) return;
        }

        var serverResult = await PerformActionOnServerBytes(actionType, packedArgs);

        if (Instance == null || Instance.isServer) return;

        switch (serverResult.result)
        {
            case ActionResult.ResultMode.Success:
                if (localResult.Equals<TResult>(serverResult))
                {
                    baseAction.OnActionValidated(serverResult);
                }
                else
                {
                    goto case ActionResult.ResultMode.Fail;
                }
                break;

            case ActionResult.ResultMode.Fail:
                if (!baseAction.TryResolveConflict(localResult, serverResult))
                {
                    await baseAction.OnResolveConflictFailed();
                }
                break;
        }
    }

    private ActionResult TryPredictLocal<TArgs, TResult>(
        ActionType actionType,
        byte[] packedArgs,
        out BaseAction<TArgs, TResult> baseAction)
        where TArgs : struct, IPackedAuto
        where TResult : struct, IPackedAuto, IEquatable<TResult>
    {
        baseAction = null;

        if (actionType == ActionType.Error)
        {
            Debug.LogError($"(ActionManager) Received Error ActionType with Args {Packer.UnpackFromBytes<TArgs>(packedArgs)}");
            return default;
        }

        if (!TryGetCodec(actionType, out var codec))
        {
            Debug.LogError($"(ActionManager) Unsupported ActionType {actionType}");
            return default;
        }

        var result = codec.TryPerformLocal(packedArgs, out var baseActionObj);

        // The registry guarantees the factory type matches the generic parameters for this call site.
        baseAction = baseActionObj as BaseAction<TArgs, TResult>;
        return result;
    }

    [ServerRpc]
    private static Task<ActionResult> PerformActionOnServerBytes(
        ActionType actionType,
        byte[] packedArgs,
        RPCInfo info = default)
    {
        if (Instance == null)
            return Task.FromResult(new ActionResult(ActionResult.ResultMode.Retry, null));

        if (!TryGetCodec(actionType, out var codec))
        {
            Debug.LogError($"(ActionManager) Unsupported packed ActionType={actionType}");
            return Task.FromResult(default(ActionResult));
        }

        var result = codec.ExecuteServer(packedArgs);

        if (result.result != ActionResult.ResultMode.Success)
            return Task.FromResult(result);

        var packedResult = PackResultByType(codec, actionType, result.context);

        foreach (var player in PlayerManager.CurrentPlayers)
        {
            if (Instance.localPlayer.Value == player) continue;
            if (info.sender == player) continue;

            SendValidatedActionToClient(player, actionType, packedArgs, packedResult);
        }
        
        return Task.FromResult(result);
    }

    private static byte[] PackResultByType(IActionCodec codec, ActionType actionType, object context)
    {
        try
        {
            return codec.PackResult(context);
        }
        catch (Exception e)
        {
            Debug.LogError($"(ActionManager) Cannot pack result for ActionType={actionType}. ContextType={context?.GetType()}. Exception={e}");
            return Array.Empty<byte>();
        }
    }

    [TargetRpc]
    private static void SendValidatedActionToClient(
        PlayerID target,
        ActionType actionType,
        byte[] packedArgs,
        byte[] packedResult)
    {
        if (Instance == null) return;
        Instance.OnReceiveValidatedAction(actionType, packedArgs, packedResult);
    }

    private void OnReceiveValidatedAction(ActionType actionType, byte[] packedArgs, byte[] packedResult)
    {
        if (ApplyValidatedActionByType(actionType, packedArgs, packedResult))
        {
            Debug.Log($"(ActionManager) Applied Validated Action of type {actionType}");
        }
        else
        {
            Debug.LogError($"(ActionManager) Client failed to apply validated action type={actionType}");
        }
    }

    private bool ApplyValidatedActionByType(ActionType actionType, byte[] packedArgs, byte[] packedResult)
    {
        if (!TryGetCodec(actionType, out var codec))
        {
            Debug.LogError($"(ActionManager) Unsupported validated apply ActionType={actionType}");
            return false;
        }

        return codec.ApplyValidated(packedArgs, packedResult);
    }

    #region Internal Types

    private interface IActionCodec
    {
        ActionType Type { get; }

        // Client: local prediction (creates BaseAction and calls TryPerformAction)
        ActionResult TryPerformLocal(byte[] packedArgs, out object baseActionObj);

        // Server: executes action (calls TryPerformAction with validation) and calls OnActionValidated on success
        ActionResult ExecuteServer(byte[] packedArgs);

        // Server -> clients: packs typed TResult from ActionResult.context
        byte[] PackResult(object context);

        // Client: applies validated action without TryPerformAction (creates BaseAction and calls OnActionValidated)
        bool ApplyValidated(byte[] packedArgs, byte[] packedResult);
    }

    private sealed class ActionCodec<TArgs, TResult> : IActionCodec
        where TArgs : struct, IPackedAuto
        where TResult : struct, IPackedAuto, IEquatable<TResult>
    {
        public ActionType Type { get; }

        private readonly Func<TArgs, BaseAction<TArgs, TResult>> _factory;

        public ActionCodec(ActionType type, Func<TArgs, BaseAction<TArgs, TResult>> factory)
        {
            Type = type;
            _factory = factory;
        }

        public ActionResult TryPerformLocal(byte[] packedArgs, out object baseActionObj)
        {
            baseActionObj = null;

            var args = Packer.UnpackFromBytes<TArgs>(packedArgs);
            var baseAction = _factory(args);

            if (baseAction == null) return default;

            baseActionObj = baseAction;

            if (!baseAction.TryResolveArgs())
                return default;

            if (baseAction.TryPerformAction(out var performed, skipValidation: true))
                return performed;

            return default;
        }

        public ActionResult ExecuteServer(byte[] packedArgs)
        {
            var args = Packer.UnpackFromBytes<TArgs>(packedArgs);
            var baseAction = _factory(args);

            if (baseAction == null) return default;

            if (!baseAction.TryResolveArgs())
                return default;

            if (!baseAction.TryPerformAction(out var performed, skipValidation: false))
                return default;

            if (performed.result == ActionResult.ResultMode.Success)
            {
                baseAction.OnActionValidated(performed);
            }

            return performed;
        }

        public byte[] PackResult(object context)
        {
            // Original code assumed context is the typed TResult when Success.
            // If it isn't, this will throw, which is consistent with “bad context” being a hard error.
            return Packer.PackToBytes((TResult)context);
        }

        public bool ApplyValidated(byte[] packedArgs, byte[] packedResult)
        {
            var args = Packer.UnpackFromBytes<TArgs>(packedArgs);
            var resultValue = Packer.UnpackFromBytes<TResult>(packedResult);

            var baseAction = _factory(args);
            if (baseAction == null) return false;

            if (!baseAction.TryResolveArgs())
                return false;

            var validated = new ActionResult(ActionResult.ResultMode.Success, resultValue);
            baseAction.OnActionValidated(validated);
            return true;
        }
    }

    #endregion

    private static readonly Dictionary<ActionType, IActionCodec> _codecs = BuildCodecs();

    private static Dictionary<ActionType, IActionCodec> BuildCodecs()
    {
        return new Dictionary<ActionType, IActionCodec>
        {
            //{ ActionType.Throw,       new ActionCodec<ThrowArgs, ThrowResult>(ActionType.Throw, a => new ThrowAction(a)) }
        };
    }

    private static bool TryGetCodec(ActionType actionType, out IActionCodec codec)
        => _codecs.TryGetValue(actionType, out codec);


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (Instance == this) Instance = null;
    }
}