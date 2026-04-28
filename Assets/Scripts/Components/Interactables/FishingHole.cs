using UnityEngine;

public class FishingHole : InteractableObject
{
    [Header("Visuals")]
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _outOfRangeColor = Color.white;
    [SerializeField] private Color _withinRangeColor = Color.white;

    public override void Interact(Player player)
    {
        if (player == null) return;

        player.OnStartedFishing();
    }

    protected override void OnLocalPlayerEnteredRange(Player player)
    {
        SetColor(_withinRangeColor);
    }

    protected override void OnLocalPlayerExitedRange(Player player)
    {
        SetColor(_outOfRangeColor);
    }

    private void SetColor(Color color)
    {
        if (_renderer == null) return;

        _renderer.material.color = color;
    }
}
