using UnityEngine;

public interface IInteractable
{
    public bool AllowInteract(Player player) => true;
    public void Interact(Player player);
}
