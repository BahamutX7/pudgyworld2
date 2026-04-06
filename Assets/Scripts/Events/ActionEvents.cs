using System;
using UnityEngine;

public class ActionEvents : MonoBehaviour
{
    public event Action<BaseCharacter, BaseObject> ObjectThrown = delegate { };

    public void OnObjectThrown(BaseCharacter source, BaseObject thrownObj) => ObjectThrown?.Invoke(source, thrownObj);
}
