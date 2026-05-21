using System;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Serializable goal class for inspector setup.
    /// Defines what state the agent wants to achieve and how to check if it's achieved.
    /// </summary>
    [Serializable]
    public class GOAPGoal
    {
        [Header("Goal Definition")]
        [Tooltip("Name of the target state this goal wants to achieve.")]
        [SerializeField] private string targetStateName;

        [Tooltip("Direct reference to a state data asset (optional - name is used if reference is null).")]
        [SerializeField] private GOAPStateData stateData;

        [Tooltip("How to compare the state value with the expected value.")]
        [SerializeField] private ComparisonType comparison = ComparisonType.Equal;

        [Header("Expected Value")]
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

        public string TargetStateName => targetStateName;
        public GOAPStateData StateData => stateData;
        public ComparisonType Comparison => comparison;
        public object CustomValue
        {
            get => customValue;
            set => customValue = value;
        }
        
        internal object ExpectedValue => customValue != null ? customValue : GetTypedValue();
        
        /// <summary>
        /// Resolves the actual target state name, checking both the name field and StateData reference.
        /// </summary>
        public string ResolvedTargetStateName => string.IsNullOrEmpty(targetStateName) && stateData != null ? stateData.StateName : targetStateName;

        /// <summary>
        /// Checks if the goal is met for this specific agent.
        /// </summary>
        public bool IsMet(AgentStateManager agentState)
        {
            var state = agentState.GetState(ResolvedTargetStateName);
            if (state == null) return false;

            return StateRequirement.CompareValues(state.Value, ExpectedValue, comparison);
        }

        /// <summary>
        /// Checks if the goal is met in the global state.
        /// </summary>
        public bool IsMetGlobal()
        {
            var gms = GlobalStateManager.Instance;
            if (gms == null) return false;

            var state = gms.GetState(ResolvedTargetStateName);
            if (state == null) return false;

            return StateRequirement.CompareValues(state.Value, ExpectedValue, comparison);
        }

        /// <summary>
        /// Checks if the goal is met by any given state.
        /// </summary>
        public bool IsMet(GOAPState state)
        {
            if (state == null) return false;
            return StateRequirement.CompareValues(state.Value, ExpectedValue, comparison);
        }

        private object GetTypedValue()
        {
            if (floatValue != 0f) return floatValue;
            if (intValue != 0) return intValue;
            if (!string.IsNullOrEmpty(stringValue)) return stringValue;
            if (vectorValue != Vector3.zero) return vectorValue;
            return boolValue;
        }

        /// <summary>
        /// Creates a new GOAPGoal with a boolean expected value.
        /// </summary>
        public static GOAPGoal CreateBool(string targetStateName, ComparisonType comparison, bool value)
        {
            return new GOAPGoal { targetStateName = targetStateName, comparison = comparison, boolValue = value };
        }

        /// <summary>
        /// Creates a new GOAPGoal with an integer expected value.
        /// </summary>
        public static GOAPGoal CreateInt(string targetStateName, ComparisonType comparison, int value)
        {
            return new GOAPGoal { targetStateName = targetStateName, comparison = comparison, intValue = value };
        }

        /// <summary>
        /// Creates a new GOAPGoal with a float expected value.
        /// </summary>
        public static GOAPGoal CreateFloat(string targetStateName, ComparisonType comparison, float value)
        {
            return new GOAPGoal { targetStateName = targetStateName, comparison = comparison, floatValue = value };
        }

        /// <summary>
        /// Creates a new GOAPGoal with a string expected value.
        /// </summary>
        public static GOAPGoal CreateString(string targetStateName, ComparisonType comparison, string value)
        {
            return new GOAPGoal { targetStateName = targetStateName, comparison = comparison, stringValue = value };
        }

        /// <summary>
        /// Creates a new GOAPGoal with a Vector3 expected value.
        /// </summary>
        public static GOAPGoal CreateVector3(string targetStateName, ComparisonType comparison, Vector3 value)
        {
            return new GOAPGoal { targetStateName = targetStateName, comparison = comparison, vectorValue = value };
        }

        /// <summary>
        /// For debugging - prints goal info.
        /// </summary>
        public void PrintInfo()
        {
            Debug.Log($"[GOAPGoal] Target: {targetStateName} {comparison} {ExpectedValue}");
        }
    }
}
