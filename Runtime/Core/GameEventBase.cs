using System.Collections.Generic;
using UnityEngine;

namespace GameEvents
{
    public abstract class GameEventBase : ScriptableObject
    {
        public abstract IReadOnlyList<Object> Debug_GetOwners();
#if UNITY_EDITOR
        public abstract void Editor_RaiseDummyOnce();
#endif
    }
}