using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShadowRemnants.Core
{
    /// <summary>
    /// Type-safe event bus system for global decoupled communication.
    /// Supports Subscribe, Unsubscribe, and Publish.
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, object> _eventBindings = new Dictionary<Type, object>();

        /// <summary>
        /// Subscribes a listener to a specific event type.
        /// </summary>
        public static void Subscribe<T>(Action<T> listener) where T : struct
        {
            if (!_eventBindings.TryGetValue(typeof(T), out var bindings))
            {
                bindings = new List<Action<T>>();
                _eventBindings[typeof(T)] = bindings;
            }

            var list = (List<Action<T>>)bindings;
            if (!list.Contains(listener))
            {
                list.Add(listener);
            }
        }

        /// <summary>
        /// Unsubscribes a listener from a specific event type.
        /// </summary>
        public static void Unsubscribe<T>(Action<T> listener) where T : struct
        {
            if (_eventBindings.TryGetValue(typeof(T), out var bindings))
            {
                var list = (List<Action<T>>)bindings;
                list.Remove(listener);
            }
        }

        /// <summary>
        /// Publishes an event to all subscribers.
        /// </summary>
        public static void Publish<T>(T eventData) where T : struct
        {
            if (_eventBindings.TryGetValue(typeof(T), out var bindings))
            {
                var list = (List<Action<T>>)bindings;
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    list[i]?.Invoke(eventData);
                }
            }
        }
        
        /// <summary>
        /// Clears all event bindings. Useful when changing scenes.
        /// </summary>
        public static void ClearAll()
        {
            _eventBindings.Clear();
        }
    }
}
