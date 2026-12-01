using System;
using System.Collections.Generic;
using UnityEngine;

public class EventHub
{
    protected Dictionary<GameEvent, List<Delegate>> _normalListeners = new();

    /// <summary>
    /// Normal listeners. Only listen for event fired AFTER subscription.
    /// </summary>
    /// <param name="callback"></param>
    public void AddListener(GameEvent eventName, Delegate callback)
    {
        if (callback == null)
        {
            return;
        }
        _normalListeners ??= new();
        if (!_normalListeners.ContainsKey(eventName))
        {
            _normalListeners.Add(eventName, new());
        }
        _normalListeners[eventName].Add(callback);
    }

    public void RemoveListener(GameEvent eventName, Delegate callback)
    {
        if (callback == null)
        {
            return;
        }
        _normalListeners ??= new();

        if (_normalListeners.ContainsKey(eventName))
        {
            _normalListeners[eventName].Remove(callback);
        }
    }

    public void InvokeEvent(GameEvent eventName)
    {
        Debug.Log($"Event invoke: {eventName} without param");

        if (_normalListeners.TryGetValue(eventName, out List<Delegate> callbacks))
        {
            callbacks.RemoveAll(item => item == null || item is not Action);
            foreach (var callback in callbacks)
            {
                (callback as Action).Invoke();
            }
        }
    }

    public void InvokeEvent<T>(GameEvent eventName, T param = default)
    {
        Debug.Log($"Event invoke: {eventName} with param: {param}");

        if (_normalListeners.TryGetValue(eventName, out List<Delegate> callbacks))
        {
            callbacks.RemoveAll(item => item == null || item is not Action<T>);
            foreach (var callback in callbacks)
            {
                (callback as Action<T>).Invoke(param);
            }
        }
    }
}

// public interface IEventListener
// {
//     public void ReceiveEvent(GameEvent eventName, object value);
// }
