using System;
using System.Collections.Generic;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Component attached to each agent to manage its unique states.
    /// Creates state instances from GOAPStateData templates on Awake.
    /// </summary>
    public class AgentStateManager : MonoBehaviour
    {
        [Header("Agent State Data (Templates)")]
        [Tooltip("List of state data assets that will be used to create runtime state instances for this agent.")]
        [SerializeField] private List<GOAPStateData> stateDataTemplates = new List<GOAPStateData>();
        
        private List<GOAPState> agentStates = new List<GOAPState>();

        private Dictionary<string, GOAPState> stateRegistry;

        private void Awake()
        {
            InitializeStates();
            BuildRegistry();
        }

        private void InitializeStates()
        {
            foreach (var data in stateDataTemplates)
            {
                if (data != null && !string.IsNullOrEmpty(data.StateName))
                {
                    GOAPState instance = data.CreateInstance();
                    agentStates.Add(instance);
                }
            }
        }

        private void BuildRegistry()
        {
            stateRegistry = new Dictionary<string, GOAPState>();
            foreach (var state in agentStates)
            {
                if (state != null && !string.IsNullOrEmpty(state.StateName))
                {
                    stateRegistry[state.StateName] = state;
                }
            }
        }

        /// <summary>
        /// Adds a state instance to this agent.
        /// </summary>
        public void RegisterState(GOAPState state)
        {
            if (state == null || string.IsNullOrEmpty(state.StateName))
            {
                Debug.LogWarning("[AgentStateManager] Cannot add null or nameless state.");
                return;
            }
            if (!stateRegistry.ContainsKey(state.StateName))
            {
                stateRegistry[state.StateName] = state;
                agentStates.Add(state);
            }
            else
            {
                Debug.LogWarning($"[AgentStateManager] State '{state.StateName}' is already registered on agent '{name}'.");
            }
        }

        /// <summary>
        /// Adds a state data template and creates a runtime instance.
        /// </summary>
        public void RegisterStateData(GOAPStateData stateData)
        {
            if (stateData == null || string.IsNullOrEmpty(stateData.StateName))
            {
                Debug.LogWarning("[AgentStateManager] Cannot add null or nameless state data.");
                return;
            }

            if (stateRegistry.ContainsKey(stateData.StateName))
            {
                Debug.LogWarning($"[AgentStateManager] State '{stateData.StateName}' is already registered on agent '{name}'.");
                return;
            }

            GOAPState instance = stateData.CreateInstance();
            agentStates.Add(instance);
            stateRegistry[stateData.StateName] = instance;
        }

        /// <summary>
        /// Removes a state from this agent.
        /// </summary>
        public void RemoveState(string stateName)
        {
            if (stateRegistry.Remove(stateName))
            {
                agentStates.RemoveAll(s => s.StateName == stateName);
            }
        }

        /// <summary>
        /// Gets a state by name.
        /// </summary>
        public GOAPState GetState(string stateName)
        {
            stateRegistry.TryGetValue(stateName, out var state);
            return state;
        }

        /// <summary>
        /// Gets all agent states.
        /// </summary>
        public List<GOAPState> GetAllStates() => agentStates;

        /// <summary>
        /// Sets a state value by name.
        /// </summary>
        public void SetStateValue(string stateName, object value)
        {
            if (stateRegistry.TryGetValue(stateName, out var state))
            {
                state.SetValue(value);
            }
            else
            {
                Debug.LogWarning($"[AgentStateManager] State '{stateName}' not found on agent '{name}'.");
            }
        }

        /// <summary>
        /// Gets a state value by name.
        /// </summary>
        public object GetStateValue(string stateName)
        {
            if (stateRegistry.TryGetValue(stateName, out var state))
            {
                return state.Value;
            }
            Debug.LogWarning($"[AgentStateManager] State '{stateName}' not found on agent '{name}'.");
            return null;
        }

        /// <summary>
        /// Checks if a state exists.
        /// </summary>
        public bool HasState(string stateName) => stateRegistry.ContainsKey(stateName);

        /// <summary>
        /// For debugging - prints all states and their values.
        /// </summary>
        public void PrintAllStates()
        {
            Debug.Log($"=== Agent States ({name}) ===");
            foreach (var state in agentStates)
            {
                if (state != null)
                {
                    Debug.Log($"  {state.StateName}: {state.Value} ({state.GetValueType().Name})");
                }
            }
        }
    }
}
