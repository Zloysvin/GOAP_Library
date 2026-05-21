using System;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Represents a precondition requirement for an action.
    /// Defines what state value is needed to execute an action.
    /// </summary>
    [Serializable]
    public class StateRequirement
    {
        [Header("State Reference")]
        [Tooltip("Name of the state this requirement checks.")]
        [SerializeField] private string stateName;

        [Tooltip("Direct reference to a state data asset (optional - name is used if reference is null).")]
        [SerializeField] private GOAPStateData stateData;

        [Header("Expected Value")]
        [Tooltip("How to compare the state value.")]
        [SerializeField] private ComparisonType comparison = ComparisonType.Equal;
        
        [Tooltip("Expected value if the state is a Bool type.")]
        [SerializeField] private bool boolValue = false;

        [Tooltip("Expected value if the state is an Int type.")]
        [SerializeField] private int intValue = 0;

        [Tooltip("Expected value if the state is a Float type.")]
        [SerializeField] private float floatValue = 0f;

        [Tooltip("Expected value if the state is a String type.")]
        [SerializeField] private string stringValue = "";

        [Tooltip("Expected value if the state is a Vector3 type.")]
        [SerializeField] private Vector3 vectorValue = Vector3.zero;

        [Header("Custom Value")]
        [Tooltip("Custom object value for complex state comparisons. Takes priority over typed values.")]
        [SerializeField] private object customValue;

        public string StateName => stateName;
        public GOAPStateData StateData => stateData;
        public ComparisonType ComparisonType => comparison;
        
        /// <summary>
        /// Resolves the actual state name, checking both the name field and StateData reference.
        /// </summary>
        public string ResolvedStateName => string.IsNullOrEmpty(stateName) && stateData != null ? stateData.StateName : stateName;

        public object CustomValue
        {
            get => customValue;
            set => customValue = value;
        }
        
        internal object ExpectedValue => customValue != null ? customValue : GetTypedValue();

        private object GetTypedValue()
        {
            if (floatValue != 0f) return floatValue;
            if (intValue != 0) return intValue;
            if (!string.IsNullOrEmpty(stringValue)) return stringValue;
            if (vectorValue != Vector3.zero) return vectorValue;
            return boolValue;
        }

        /// <summary>
        /// Checks if the requirement is met by the given state.
        /// </summary>
        public bool IsMet(GOAPState state)
        {
            if (state == null) return false;

            var stateValue = state.Value;
            return CompareValues(stateValue, ExpectedValue, comparison);
        }

        /// <summary>
        /// Checks if the requirement is met by the agent state manager.
        /// </summary>
        public bool IsMet(AgentStateManager agentState)
        {
            if (string.IsNullOrEmpty(stateName) && stateData == null) return true;

            var stateNameToUse = string.IsNullOrEmpty(stateName) ? stateData.StateName : stateName;
            var state = agentState.GetState(stateNameToUse);
            return IsMet(state);
        }

        /// <summary>
        /// Compares two values using the specified comparison type.
        /// </summary>
        public static bool CompareValues(object actual, object expected, ComparisonType comparison)
        {
            if (actual == null || expected == null)
            {
                return comparison == ComparisonType.NotEqual;
            }

            try
            {
                switch (comparison)
                {
                    case ComparisonType.Equal:
                        return Equals(actual, expected);

                    case ComparisonType.NotEqual:
                        return !Equals(actual, expected);

                    case ComparisonType.GreaterThan:
                        return Compare(actual, expected) > 0;

                    case ComparisonType.LessThan:
                        return Compare(actual, expected) < 0;

                    case ComparisonType.GreaterThanOrEqual:
                        return Compare(actual, expected) >= 0;

                    case ComparisonType.LessThanOrEqual:
                        return Compare(actual, expected) <= 0;

                    default:
                        return Equals(actual, expected);
                }
            }
            catch
            {
                Debug.LogWarning($"[StateRequirement] Failed to compare values: {actual} vs {expected}");
                return false;
            }
        }

        private static int Compare(object a, object b)
        {
            if (a is IComparable)
            {
                return ((IComparable)a).CompareTo(b);
            }
            if (a is float || a is double || a is float?)
            {
                return Mathf.Approximately(Convert.ToSingle(a), Convert.ToSingle(b)) ? 0 :
                       Convert.ToSingle(a) > Convert.ToSingle(b) ? 1 : -1;
            }
            return 0;
        }

        /// <summary>
        /// Creates a new StateRequirement with a boolean expected value.
        /// </summary>
        public static StateRequirement CreateBool(string stateName, ComparisonType comparison, bool value)
        {
            return new StateRequirement { stateName = stateName, comparison = comparison, boolValue = value };
        }

        /// <summary>
        /// Creates a new StateRequirement with an integer expected value.
        /// </summary>
        public static StateRequirement CreateInt(string stateName, ComparisonType comparison, int value)
        {
            return new StateRequirement { stateName = stateName, comparison = comparison, intValue = value };
        }

        /// <summary>
        /// Creates a new StateRequirement with a float expected value.
        /// </summary>
        public static StateRequirement CreateFloat(string stateName, ComparisonType comparison, float value)
        {
            return new StateRequirement { stateName = stateName, comparison = comparison, floatValue = value };
        }

        /// <summary>
        /// Creates a new StateRequirement with a string expected value.
        /// </summary>
        public static StateRequirement CreateString(string stateName, ComparisonType comparison, string value)
        {
            return new StateRequirement { stateName = stateName, comparison = comparison, stringValue = value };
        }

        /// <summary>
        /// Creates a new StateRequirement with a Vector3 expected value.
        /// </summary>
        public static StateRequirement CreateVector3(string stateName, ComparisonType comparison, Vector3 value)
        {
            return new StateRequirement { stateName = stateName, comparison = comparison, vectorValue = value };
        }
    }
}
