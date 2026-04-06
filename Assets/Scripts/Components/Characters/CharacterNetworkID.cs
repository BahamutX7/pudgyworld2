using UnityEngine;

public class CharacterNetworkID : ObjectNetworkID
{
    public bool OwnerIsLocalPlayer
    {
        get
        {
            if (!localPlayer.HasValue) return isServer;
            if (!owner.HasValue) return isServer;
            return localPlayer.Value == owner.Value;
        }
    }

    protected override void HandleIDChanged()
    {
        if (!owner.HasValue) return;
        
        base.HandleIDChanged();
    }
}
