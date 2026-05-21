using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Base class for state detectors.
    /// Detectors monitor world state and update GOAPState values accordingly.
    /// Attach to agent objects to detect agent-level states, or to scene objects for global states.
    /// </summary>
    public abstract class GOAPDetector : MonoBehaviour
    {
        [Header("Detector Settings")]
        [Tooltip("The name of the state this detector updates.")]
        [SerializeField] private string targetStateName;

        [Tooltip("Whether this detector is active.")]
        [SerializeField] private bool isActive = true;

        [Tooltip("Update interval in seconds. 0 = every frame.")]
        [SerializeField] private float updateInterval = 0.1f;

        [Header("State Priority")]
        [Tooltip("If true, prioritize agent states over global states when both have the same name.")]
        [SerializeField] private bool preferAgentState = false;

        private float lastUpdateTime;
        private bool isGlobal;

        /// <summary>
        /// The target state this detector updates.
        /// </summary>
        public GOAPState TargetState { get; private set; }

        public string TargetStateName => targetStateName;
        public bool IsActive => isActive;
        public float UpdateInterval => updateInterval;
        public bool PreferAgentState => preferAgentState;

        private void Start()
        {
            if (updateInterval <= 0)
            {
                updateInterval = 0.1f;
            }
            ResolveTargetState();
        }

        private void Update()
        {
            if (!isActive) return;

            var currentTime = Time.time;
            if (currentTime - lastUpdateTime >= updateInterval)
            {
                CheckState();
                lastUpdateTime = currentTime;
            }
        }

        /// <summary>
        /// Resolves the target state from GlobalStateManager or AgentStateManager.
        /// Priority depends on preferAgentState setting:
        /// - If preferAgentState is false (default): Global states are checked first
        /// - If preferAgentState is true: Agent states are checked first
        /// </summary>
        public void ResolveTargetState()
        {
            if (string.IsNullOrEmpty(targetStateName))
            {
                Debug.LogWarning($"[GOAPDetector] No target state name set on {name}.");
                return;
            }

            var agentStateMgr = GetComponentInParent<AgentStateManager>();
            var gms = GlobalStateManager.Instance;

            if (preferAgentState)
            {
                // Priority: Agent state first, then global
                if (agentStateMgr != null && agentStateMgr.HasState(targetStateName))
                {
                    TargetState = agentStateMgr.GetState(targetStateName);
                    isGlobal = false;
                    return;
                }
                if (gms != null && gms.HasState(targetStateName))
                {
                    TargetState = gms.GetState(targetStateName);
                    isGlobal = true;
                    return;
                }
            }
            else
            {
                // Priority: Global state first, then agent (default behavior)
                if (gms != null && gms.HasState(targetStateName))
                {
                    TargetState = gms.GetState(targetStateName);
                    isGlobal = true;
                    return;
                }
                if (agentStateMgr != null && agentStateMgr.HasState(targetStateName))
                {
                    TargetState = agentStateMgr.GetState(targetStateName);
                    isGlobal = false;
                    return;
                }
            }

            Debug.LogWarning($"[GOAPDetector] Target state '{targetStateName}' not found on {name}.");
        }

        /// <summary>
        /// Called at each update interval. Should call SetValue() with the new value.
        /// </summary>
        protected abstract void CheckState();

        /// <summary>
        /// Sets the value of the target state.
        /// </summary>
        protected void SetValue(object value)
        {
            if (TargetState != null)
            {
                TargetState.SetValue(value);
            }
        }

        /// <summary>
        /// Re-resolves the target state. Call this if states change at runtime.
        /// </summary>
        public void RefreshTargetState()
        {
            TargetState = null;
            ResolveTargetState();
        }
    }
}
