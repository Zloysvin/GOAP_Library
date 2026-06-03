using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[assembly: InternalsVisibleTo("Assembly-CSharp-Editor")]

namespace GOAP
{
    /// <summary>
    /// Represents an effect that changes a state value.
    /// Effects are applied when an action completes.
    /// </summary>
    [Serializable]
    public class StateEffect
    {
        [Header("State Reference")]
        [Tooltip("Name of the state this effect modifies.")]
        [SerializeField] private string stateName;

        [Tooltip("Direct reference to a state data asset (optional - name is used if reference is null).")]
        [SerializeField] private GOAPStateData stateData;

        [Header("New Value")]
        
        [Tooltip("Value to set if the state is a Bool type.")]
        [SerializeField] private bool boolValue = false;

        [Tooltip("Value to set if the state is an Int type.")]
        [SerializeField] private int intValue = 0;

        [Tooltip("Value to set if the state is a Float type.")]
        [SerializeField] private float floatValue = 0f;

        [Tooltip("Value to set if the state is a String type.")]
        [SerializeField] private string stringValue = "";

        [Tooltip("Value to set if the state is a Vector3 type.")]
        [SerializeField] private Vector3 vectorValue = Vector3.zero;

        [Header("Custom Value")]
        [Tooltip("Custom object value to set. Takes priority over typed values.")]
        [SerializeField] private object customValue;

        public string StateName => stateName;
        public GOAPStateData StateData => stateData;
        
        /// <summary>
        /// Resolves the actual state name, checking both the name field and StateData reference.
        /// </summary>
        public string ResolvedStateName => string.IsNullOrEmpty(stateName) && stateData != null ? stateData.StateName : stateName;

        public object CustomValue
        {
            get => customValue;
            set => customValue = value;
        }
        
        internal object NewValue => customValue != null ? customValue : GetTypedValue();

        private object GetTypedValue()
        {
            if (floatValue != 0f) return floatValue;
            if (intValue != 0) return intValue;
            if (!string.IsNullOrEmpty(stringValue)) return stringValue;
            if (vectorValue != Vector3.zero) return vectorValue;
            return boolValue;
        }

        /// <summary>
        /// Applies this effect to the agent state manager.
        /// </summary>
        public void Apply(AgentStateManager manager)
        {
            if (string.IsNullOrEmpty(stateName) && stateData == null) return;

            var stateNameToUse = string.IsNullOrEmpty(stateName) ? stateData.StateName : stateName;
            var state = manager.GetState(stateNameToUse);
            if (state != null)
            {
                state.Value = NewValue;
            }
            else
            {
                Debug.LogWarning($"[StateEffect] State '{stateNameToUse}' not found in agent state manager.");
            }
        }

        /// <summary>
        /// Applies this effect to the global state manager.
        /// </summary>
        public void Apply(GlobalStateManager manager)
        {
            if (string.IsNullOrEmpty(stateName) && stateData == null) return;

            var stateNameToUse = string.IsNullOrEmpty(stateName) ? stateData.StateName : stateName;
            manager.SetStateValue(stateNameToUse, NewValue);
        }

        /// <summary>
        /// Creates a new StateEffect with a boolean value.
        /// </summary>
        public static StateEffect CreateBool(string stateName, bool value)
        {
            return new StateEffect { stateName = stateName, boolValue = value };
        }

        /// <summary>
        /// Creates a new StateEffect with an integer value.
        /// </summary>
        public static StateEffect CreateInt(string stateName, int value)
        {
            return new StateEffect { stateName = stateName, intValue = value };
        }

        /// <summary>
        /// Creates a new StateEffect with a float value.
        /// </summary>
        public static StateEffect CreateFloat(string stateName, float value)
        {
            return new StateEffect { stateName = stateName, floatValue = value };
        }

        /// <summary>
        /// Creates a new StateEffect with a string value.
        /// </summary>
        public static StateEffect CreateString(string stateName, string value)
        {
            return new StateEffect { stateName = stateName, stringValue = value };
        }

        /// <summary>
        /// Creates a new StateEffect with a Vector3 value.
        /// </summary>
        public static StateEffect CreateVector3(string stateName, Vector3 value)
        {
            return new StateEffect { stateName = stateName, vectorValue = value };
        }
    }
}
