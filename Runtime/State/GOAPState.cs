using System;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Base class for all GOAP state instances.
    /// This is a plain C# class (not ScriptableObject) that contains mutable state value.
    /// Each state manager creates instances from GOAPStateData assets.
    /// </summary>
    public abstract class GOAPState
    {
        // Data properties (from GOAPStateData)
        public string StateName { get; }
        public string StateId { get; }

        /// <summary>
        /// Event fired when the state value is updated.
        /// </summary>
        public event Action<GOAPState> OnStateUpdated;

        /// <summary>
        /// Gets or sets the current value of the state.
        /// </summary>
        public abstract object Value { get; set; }

        /// <summary>
        /// Constructor - initializes from data.
        /// </summary>
        protected GOAPState(string stateName, string stateId, object initialValue)
        {
            StateName = stateName;
            StateId = string.IsNullOrEmpty(stateId) ? Guid.NewGuid().ToString() : stateId;
            Value = initialValue;
        }

        protected void FireStateUpdated()
        {
            OnStateUpdated?.Invoke(this);
        }

        /// <summary>
        /// Sets the value and optionally fires the update event.
        /// </summary>
        public abstract void SetValue(object value, bool fireEvent = true);

        /// <summary>
        /// Returns the type of value this state holds.
        /// </summary>
        public abstract Type GetValueType();

        /// <summary>
        /// Checks if this state matches another state by name.
        /// </summary>
        public bool Matches(string name) => StateName.Equals(name, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// For debugging - prints state info.
        /// </summary>
        public void PrintInfo()
        {
            Debug.Log($"[GOAPState] {StateName} (id: {StateId}) = {Value} ({GetValueType().Name})");
        }
    }
}
