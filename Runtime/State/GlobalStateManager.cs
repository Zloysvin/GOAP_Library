using System;
using System.Collections.Generic;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Singleton that manages all global states in the scene.
    /// Global states are shared across all agents.
    /// Supports creating state instances from GOAPStateData assets.
    /// </summary>
    public class GlobalStateManager : MonoBehaviour
    {
        [Header("Global State Data (Templates)")]
        [Tooltip("List of state data assets that will be used to create runtime state instances.")]
        [SerializeField] private List<GOAPStateData> stateDataTemplates = new List<GOAPStateData>();
        
        private List<GOAPState> globalStates = new List<GOAPState>();

        private Dictionary<string, GOAPState> stateRegistry;
        private Dictionary<string, GOAPStateData> stateDataRegistry;
        private static GlobalStateManager instance;

        /// <summary>
        /// Singleton instance.
        /// </summary>
        public static GlobalStateManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<GlobalStateManager>();
                    if (instance == null)
                    {
                        var go = new GameObject("GlobalStateManager");
                        instance = go.AddComponent<GlobalStateManager>();
                    }
                }
                return instance;
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            InitializeStates();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        /// <summary>
        /// Initializes states by creating instances from data templates.
        /// </summary>
        private void InitializeStates()
        {
            stateDataRegistry = new Dictionary<string, GOAPStateData>();
            foreach (var data in stateDataTemplates)
            {
                if (data != null && !string.IsNullOrEmpty(data.StateName))
                {
                    if (!stateDataRegistry.ContainsKey(data.StateName))
                    {
                        stateDataRegistry[data.StateName] = data;
                    }
                    else
                    {
                        Debug.LogWarning($"[GlobalStateManager] Duplicate state data '{data.StateName}' found. Skipping.");
                    }
                }
            }

            globalStates.Clear();
            foreach (var kvp in stateDataRegistry)
            {
                GOAPState instance = kvp.Value.CreateInstance();
                globalStates.Add(instance);
            }

            BuildRegistry();
        }

        private void BuildRegistry()
        {
            stateRegistry = new Dictionary<string, GOAPState>();
            foreach (var state in globalStates)
            {
                if (state != null && !string.IsNullOrEmpty(state.StateName))
                {
                    stateRegistry[state.StateName] = state;
                }
            }
        }

        /// <summary>
        /// Registers a new global state instance.
        /// </summary>
        public void RegisterState(GOAPState state)
        {
            if (state == null || string.IsNullOrEmpty(state.StateName))
            {
                Debug.LogWarning("[GlobalStateManager] Cannot register null or nameless state.");
                return;
            }
            if (!stateRegistry.ContainsKey(state.StateName))
            {
                stateRegistry[state.StateName] = state;
                globalStates.Add(state);
            }
            else
            {
                Debug.LogWarning($"[GlobalStateManager] State '{state.StateName}' is already registered.");
            }
        }

        /// <summary>
        /// Registers a state data scriptable object.
        /// </summary>
        public void RegisterStateData(GOAPStateData stateData)
        {
            if (stateData == null || string.IsNullOrEmpty(stateData.StateName))
            {
                Debug.LogWarning("[GlobalStateManager] Cannot register null or nameless state data.");
                return;
            }

            if (stateDataRegistry.ContainsKey(stateData.StateName))
            {
                Debug.LogWarning($"[GlobalStateManager] State data '{stateData.StateName}' is already registered.");
                return;
            }

            stateDataRegistry[stateData.StateName] = stateData;
            GOAPState instance = stateData.CreateInstance();
            globalStates.Add(instance);
            stateRegistry[stateData.StateName] = instance;
        }

        /// <summary>
        /// Unregisters a global state.
        /// </summary>
        public void UnregisterState(GOAPState state)
        {
            if (state != null && stateRegistry.Remove(state.StateName))
            {
                globalStates.Remove(state);
            }
        }

        /// <summary>
        /// Gets a state instance by name.
        /// </summary>
        public GOAPState GetState(string stateName)
        {
            stateRegistry.TryGetValue(stateName, out var state);
            return state;
        }

        /// <summary>
        /// Gets all registered global states.
        /// </summary>
        public List<GOAPState> GetAllStates() => globalStates;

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
                Debug.LogWarning($"[GlobalStateManager] State '{stateName}' not found.");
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
            Debug.LogWarning($"[GlobalStateManager] State '{stateName}' not found.");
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
            Debug.Log("=== Global States ===");
            foreach (var state in globalStates)
            {
                if (state != null)
                {
                    Debug.Log($"  {state.StateName}: {state.Value} ({state.GetValueType().Name})");
                }
            }
        }
    }
}
