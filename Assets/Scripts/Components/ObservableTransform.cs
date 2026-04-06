using System;
using UnityEngine;

public class ObservableTransform : MonoBehaviour
{
    [SerializeField] private ValuesToObserve _valuesToObserve = ValuesToObserve.Everything;
    [SerializeField] private float _positionDifferenceThreshold = 0.01f;
    [SerializeField] private float _eulerAngleDifferenceThreshold = 0.01f;
    [SerializeField] private float _scaleDifferenceThreshold = 0.01f;

    public event Action onTransformStateChanged = delegate { };

    private TransformState? _previousTransformState;

    private void FixedUpdate()
    {
        CheckTransformState();
    }

    /// <summary>
    /// Check if the target tile and object should be updated based on the change in TransformState.
    /// </summary>
    private void CheckTransformState()
    {
        var currentTransformState = new TransformState(transform);
        if (_previousTransformState.HasValue && !ExceededDifferenceThreshold(_previousTransformState.Value, currentTransformState)) return;

        onTransformStateChanged?.Invoke();
        _previousTransformState = currentTransformState;
    }

    private bool ExceededDifferenceThreshold(TransformState previous, TransformState current)
    {
        if (_valuesToObserve.HasFlag(ValuesToObserve.XPosition) && DifferenceExceedsThreshold(s => s.position.x, _positionDifferenceThreshold)) return true;
        if (_valuesToObserve.HasFlag(ValuesToObserve.YPosition) && DifferenceExceedsThreshold(s => s.position.y, _positionDifferenceThreshold)) return true;
        if (_valuesToObserve.HasFlag(ValuesToObserve.ZPosition) && DifferenceExceedsThreshold(s => s.position.z, _positionDifferenceThreshold)) return true;
        if (_valuesToObserve.HasFlag(ValuesToObserve.XRotation) && DifferenceExceedsThreshold(s => s.eulerAngles.x, _eulerAngleDifferenceThreshold)) return true;
        if (_valuesToObserve.HasFlag(ValuesToObserve.YRotation) && DifferenceExceedsThreshold(s => s.eulerAngles.y, _eulerAngleDifferenceThreshold)) return true;
        if (_valuesToObserve.HasFlag(ValuesToObserve.ZRotation) && DifferenceExceedsThreshold(s => s.eulerAngles.z, _eulerAngleDifferenceThreshold)) return true;
        if (_valuesToObserve.HasFlag(ValuesToObserve.XScale) && DifferenceExceedsThreshold(s => s.scale.x, _scaleDifferenceThreshold)) return true;
        if (_valuesToObserve.HasFlag(ValuesToObserve.YScale) && DifferenceExceedsThreshold(s => s.scale.y, _scaleDifferenceThreshold)) return true;
        if (_valuesToObserve.HasFlag(ValuesToObserve.ZScale) && DifferenceExceedsThreshold(s => s.scale.z, _scaleDifferenceThreshold)) return true;

        bool DifferenceExceedsThreshold(Func<TransformState, float> getter, float threshold)
        {
            return Mathf.Abs(getter(current) - getter(previous)) > threshold;
        }

        return false;
    }

    [Flags]
    private enum ValuesToObserve
    {
        Nothing = 0,
        XPosition = 1 << 1,
        YPosition = 1 << 2,
        ZPosition = 1 << 3,
        XRotation = 1 << 4,
        YRotation = 1 << 5,
        ZRotation = 1 << 6,
        XScale = 1 << 7,
        YScale = 1 << 8,
        ZScale = 1 << 9,

        Everything = Position | Rotation | Scale,
        Position = XPosition | YPosition | ZPosition,
        Rotation = XRotation | YRotation | ZRotation,
        Scale = XScale | YScale | ZScale,
    }
}
