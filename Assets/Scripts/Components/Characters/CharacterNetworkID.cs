using UnityEngine;

public class CharacterNetworkID : ObjectNetworkID
{
    public bool OwnerIsLocalPlayer
    {
        get
        {
            if (!localPlayer.HasValue) return false;
            if (!owner.HasValue) return false;
            return localPlayer.Value == owner.Value;
        }
    }

    protected override void HandleIDChanged()
    {
        if (!owner.HasValue) return;
        
        base.HandleIDChanged();
    }
}
