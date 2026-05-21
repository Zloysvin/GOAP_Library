using System.Collections.Generic;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Main agent component that ties together state management, actions, goals, and planning.
    /// Requires an AgentStateManager component.
    /// 
    /// Actions are assigned as ScriptableObject data assets in the inspector.
    /// At Awake(), these are converted to runtime instances (GOAPAction) for execution.
    /// </summary>
    [RequireComponent(typeof(AgentStateManager))]
    public class GOAPAgent : MonoBehaviour
    {
        [Header("Agent Configuration")]
        [Tooltip("List of available action data assets for this agent. These are converted to runtime instances in Awake().")]
        [SerializeField] private List<GOAPActionData> availableActionData = new List<GOAPActionData>();

        [Tooltip("The active goal for this agent.")]
        [SerializeField] private GOAPGoal activeGoal;

        [Tooltip("Update interval for this agent's planning cycle. 0 = use global default.")]
        [SerializeField] private float updateInterval = 0f;

        [Header("Debug")]
        [Tooltip("Show debug logs for planning and execution.")]
        [SerializeField] private bool debugLogs = false;

        private AgentStateManager stateManager;
        private GOAPPlanner planner;

        private List<GOAPAction> availableActions = new List<GOAPAction>();

        private List<GOAPAction> currentPlan = new List<GOAPAction>();
        private int currentPlanIndex = 0;
        private bool isPlanning = false;
        private bool isExecutingAction = false;

        // Events
        public event System.Action<GOAPAgent> OnPlanFound;
        public event System.Action<GOAPAgent> OnPlanFailed;
        public event System.Action<GOAPAgent> OnPlanComplete;
        public event System.Action<GOAPAgent, GOAPAction> OnActionStarted;
        public event System.Action<GOAPAgent, GOAPAction> OnActionCompleted;

        // Properties
        public AgentStateManager StateManager => stateManager;
        public List<GOAPAction> AvailableActions => availableActions;
        public GOAPGoal ActiveGoal { get => activeGoal; set => activeGoal = value; }
        public List<GOAPAction> CurrentPlan => currentPlan;
        public int CurrentPlanIndex => currentPlanIndex;
        public bool IsPlanning => isPlanning;
        public bool IsExecutingAction => isExecutingAction;
        public float UpdateInterval => updateInterval > 0 ? updateInterval : 0.5f;

        private void Awake()
        {
            stateManager = GetComponent<AgentStateManager>();
            planner = GetComponent<GOAPPlanner>();
            if (planner == null)
            {
                planner = gameObject.AddComponent<GOAPPlanner>();
            }

            ConvertActionData();
        }

        private void ConvertActionData()
        {
            foreach (var actionData in availableActionData)
            {
                if (actionData != null)
                {
                    var action = actionData.CreateRuntimeInstance();
                    availableActions.Add(action);
                }
            }
        }

        private void Update()
        {
            if (!isPlanning && !isExecutingAction && activeGoal != null)
            {
                if (!planner.CheckGoalMet(stateManager, activeGoal))
                {
                    StartPlanning();
                }
            }
        }

        /// <summary>
        /// Starts the planning process.
        /// </summary>
        public void StartPlanning()
        {
            if (isPlanning) return;
            if (activeGoal == null)
            {
                LogDebug("No active goal set.");
                return;
            }

            isPlanning = true;
            LogDebug("Starting planning...");

            var plan = planner.Plan(stateManager, activeGoal, availableActions);
            isPlanning = false;

            if (plan != null && plan.Count > 0)
            {
                currentPlan = plan;
                currentPlanIndex = 0;
                LogDebug($"Plan found with {plan.Count} actions.");
                OnPlanFound?.Invoke(this);
                ExecuteNextAction();
            }
            else
            {
                LogDebug("No plan found.");
                OnPlanFailed?.Invoke(this);
            }
        }

        /// <summary>
        /// Executes the next action in the plan.
        /// </summary>
        public void ExecuteNextAction()
        {
            if (currentPlan == null || currentPlanIndex >= currentPlan.Count)
            {
                OnPlanComplete?.Invoke(this);
                return;
            }

            var action = currentPlan[currentPlanIndex];
            if (action == null)
            {
                currentPlanIndex++;
                ExecuteNextAction();
                return;
            }

            if (action.CanExecute(stateManager))
            {
                isExecutingAction = true;
                LogDebug($"Executing action: {action.ActionName}");
                
                action.OnActionComplete += OnActionCompletedEvent;
                
                action.Execute(stateManager, this);
                OnActionStarted?.Invoke(this, action);
            }
            else
            {
                LogDebug($"Action '{action.ActionName}' cannot execute (preconditions not met).");
                // Action can't execute, mark as complete and move to next
                currentPlanIndex++;
                ExecuteNextAction();
            }
        }

        /// <summary>
        /// Called when the currently executing action fires its OnActionComplete event.
        /// </summary>
        private void OnActionCompletedEvent(GOAPAction action)
        {
            action.OnActionComplete -= OnActionCompletedEvent;
            
            if (currentPlanIndex < currentPlan.Count)
            {
                LogDebug($"Action completed (event): {action.ActionName}");
                OnActionCompleted?.Invoke(this, action);
            }

            currentPlanIndex++;
            isExecutingAction = false;

            if (currentPlanIndex < currentPlan.Count)
            {
                ExecuteNextAction();
            }
            else
            {
                LogDebug("Plan complete!");
                OnPlanComplete?.Invoke(this);
            }
        }

        /// <summary>
        /// Called when the current action completes.
        /// For coroutine actions, this is called automatically.
        /// For custom actions, call this from your custom code.
        /// </summary>
        public void OnCurrentActionComplete()
        {
            if (currentPlanIndex < currentPlan.Count)
            {
                var action = currentPlan[currentPlanIndex];
                LogDebug($"Action completed: {action.ActionName}");
                OnActionCompleted?.Invoke(this, action);
            }

            currentPlanIndex++;
            isExecutingAction = false;

            if (currentPlanIndex < currentPlan.Count)
            {
                ExecuteNextAction();
            }
            else
            {
                LogDebug("Plan complete!");
                OnPlanComplete?.Invoke(this);
            }
        }

        /// <summary>
        /// Stops the current planning and execution.
        /// </summary>
        public void StopPlanning()
        {
            isPlanning = false;
            isExecutingAction = false;
            currentPlan.Clear();
            currentPlanIndex = 0;
            LogDebug("Planning stopped.");
        }

        /// <summary>
        /// Checks if the current goal is met.
        /// </summary>
        public bool IsGoalMet()
        {
            if (activeGoal == null) return false;
            return planner.CheckGoalMet(stateManager, activeGoal);
        }

        /// <summary>
        /// Adds an action data asset to the agent's available actions.
        /// A runtime instance will be created automatically.
        /// </summary>
        public void AddActionData(GOAPActionData actionData)
        {
            if (actionData != null && !availableActionData.Contains(actionData))
            {
                availableActionData.Add(actionData);
                var runtime = actionData.CreateRuntimeInstance();
                availableActions.Add(runtime);
            }
        }

        /// <summary>
        /// Adds a runtime action directly (for programmatic use).
        /// </summary>
        public void AddAction(GOAPAction action)
        {
            if (action != null && !availableActions.Contains(action))
            {
                availableActions.Add(action);
            }
        }

        /// <summary>
        /// Removes an action data asset from the agent's available actions.
        /// </summary>
        public void RemoveActionData(GOAPActionData actionData)
        {
            if (actionData == null) return;

            availableActionData.Remove(actionData);

            var runtime = availableActions.Find(a => a != null && a.ActionName == actionData.name);
            if (runtime != null)
            {
                availableActions.Remove(runtime);
            }
        }

        /// <summary>
        /// Removes a runtime action from the agent's available actions.
        /// </summary>
        public void RemoveAction(GOAPAction action)
        {
            availableActions.Remove(action);
        }

        /// <summary>
        /// For debugging - prints agent info.
        /// </summary>
        public void PrintInfo()
        {
            Debug.Log($"=== GOAP Agent: {name} ===");
            stateManager.PrintAllStates();
            Debug.Log($"Available Actions: {availableActions.Count}");
            foreach (var action in availableActions)
            {
                if (action != null)
                {
                    Debug.Log($"  - {action.ActionName} (weight: {action.ActionWeight})");
                }
            }
            if (activeGoal != null)
            {
                Debug.Log("Active Goal:");
                activeGoal.PrintInfo();
            }
            if (currentPlan.Count > 0)
            {
                Debug.Log($"Current Plan ({currentPlanIndex}/{currentPlan.Count}):");
                for (int i = 0; i < currentPlan.Count; i++)
                {
                    var prefix = i == currentPlanIndex ? "> " : "  ";
                    Debug.Log($"{prefix}- {currentPlan[i]?.ActionName}");
                }
            }
        }

        private void LogDebug(string message)
        {
            if (debugLogs)
            {
                Debug.Log($"[GOAPAgent:{name}] {message}");
            }
        }
    }
}
