using Cysharp.Threading.Tasks;
using GameEvents;
using UnityEngine;
using UnityEngine.Events;

public abstract class GameEventListener<T, TEvent> : MonoBehaviour, IGameEventListener<T>
    where TEvent : GameEvent<T>
{
    public TEvent gameEvent;
    [SerializeField] UnityEvent<T> response;

    public UnityEngine.Object Owner => this;

    protected virtual void OnEnable()
    {
        if (gameEvent) gameEvent.Register(this);
    }

    protected virtual void OnDisable()
    {
        if (gameEvent) gameEvent.Unregister(this);
    }

    public virtual void OnEvent(T value)
    {
        response?.Invoke(value);
    }

    public virtual UniTask OnEventAsync(T value)
    {
        OnEvent(value);
        return UniTask.CompletedTask;
    }
}