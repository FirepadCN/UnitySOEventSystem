using System;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace GameEvents
{
    public interface IGameEventListener<T>
    {
        UnityEngine.Object Owner { get; }
        void OnEvent(T value);
        UniTask OnEventAsync(T value);
    }

    public abstract class GameEvent<T> : GameEventBase
    {
        private readonly HashSet<IGameEventListener<T>> _listeners = new();
        private readonly List<UnityEngine.Object> _ownersSnapshot = new();

        public void Register(IGameEventListener<T> listener)
        {
            if (listener == null) return;
            if (_listeners.Add(listener))
            {
#if UNITY_EDITOR
                if (listener.Owner != null && !_ownersSnapshot.Contains(listener.Owner))
                    _ownersSnapshot.Add(listener.Owner);
#endif
            }
        }

        public void Unregister(IGameEventListener<T> listener)
        {
            if (listener == null) return;
            if (_listeners.Remove(listener))
            {
#if UNITY_EDITOR
                _ownersSnapshot.Clear();
                foreach (var l in _listeners)
                    if (l.Owner != null && !_ownersSnapshot.Contains(l.Owner))
                        _ownersSnapshot.Add(l.Owner);
#endif
            }
        }

        public void Raise(T value)
        {
            var copy = ListPool<IGameEventListener<T>>.Get();
            try
            {
                foreach (var l in _listeners) copy.Add(l);
                foreach (var l in copy)
                {
                    try { l.OnEvent(value); }
                    catch (Exception e) { Debug.LogException(e); }
                }
            }
            finally { ListPool<IGameEventListener<T>>.Release(copy); }
        }

        public async UniTask RaiseAsync(T value)
        {
            var copy = ListPool<IGameEventListener<T>>.Get();
            try
            {
                foreach (var l in _listeners) copy.Add(l);
                foreach (var l in copy)
                {
                    try { await l.OnEventAsync(value); }
                    catch (Exception e) { Debug.LogException(e); }
                }
            }
            finally { ListPool<IGameEventListener<T>>.Release(copy); }
        }

        public override IReadOnlyList<UnityEngine.Object> Debug_GetOwners() => _ownersSnapshot;

#if UNITY_EDITOR
        public override void Editor_RaiseDummyOnce()
        {
            object dummy = typeof(T) == typeof(int) ? 1 :
                           typeof(T) == typeof(string) ? "Test" :
                           default(T);
            Raise((T)dummy);
        }
#endif
    }

    internal static class ListPool<TItem>
    {
        static readonly Stack<List<TItem>> Pool = new();
        public static List<TItem> Get() => Pool.Count > 0 ? Pool.Pop() : new List<TItem>();
        public static void Release(List<TItem> list)
        {
            list.Clear();
            Pool.Push(list);
        }
    }
}