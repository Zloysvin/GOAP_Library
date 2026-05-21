using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

namespace GOAP
{
    /// <summary>
    /// Comparison type for state requirements and goals.
    /// </summary>
    public enum ComparisonType
    {
        Equal,
        NotEqual,
        GreaterThan,
        LessThan,
        GreaterThanOrEqual,
        LessThanOrEqual
    }

    /// <summary>
    /// Base class for all GOAP action runtime instances.
    /// Each agent gets its own instance created from a GOAPActionData data asset.
    /// </summary>
    public abstract class GOAPAction
    {
        public string ActionName { get; internal set; }
        public float ActionWeight { get; internal set; }
        public List<StateRequirement> Preconditions { get; internal set; }
        public List<StateEffect> Effects { get; internal set; }
        public bool ApplyEffectsAutomatically { get; internal set; }
        public bool IsCoroutineAction { get; internal set; }
        public float CoroutineDuration { get; internal set; }

        private bool isExecuting;
        private bool isComplete;
        private float startTime;
        private List<object> oldValues;

        public bool IsExecuting => isExecuting;
        public bool IsComplete => isComplete;

        /// <summary>
        /// Event fired when this action starts executing.
        /// </summary>
        public event Action<GOAPAction> OnActionStart;

        /// <summary>
        /// Event fired when this action completes.
        /// </summary>
        public event Action<GOAPAction> OnActionComplete;

        /// <summary>
        /// Event fired when this action is interrupted/failed.
        /// </summary>
        public event Action<GOAPAction> OnActionFailed;

        /// <summary>
        /// Constructor - initializes from a ScriptableObject data asset.
        /// </summary>
        protected GOAPAction(GOAPActionData data)
        {
            data.InitializeData(this);
            
            isExecuting = false;
            isComplete = false;
            oldValues = new List<object>();
        }

        /// <summary>
        /// Checks if this action can be executed given the current agent states.
        /// </summary>
        public virtual bool CanExecute(AgentStateManager agentState)
        {
            if (isExecuting) return false;

            foreach (var requirement in Preconditions)
            {
                if (!requirement.IsMet(agentState))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Starts executing this action.
        /// For coroutine actions, this starts the timer.
        /// For custom actions, this calls OnExecute() then waits for Complete().
        /// </summary>
        public void Execute(AgentStateManager agentState, MonoBehaviour context)
        {
            isExecuting = true;
            isComplete = false;
            startTime = Time.time;
            oldValues.Clear();
            oldValues.Capacity = Effects.Count;

            foreach (var effect in Effects)
            {
                var state = agentState.GetState(effect.StateName);
                if (state != null)
                {
                    oldValues.Add(state.Value);
                }
                else
                {
                    oldValues.Add(null);
                }
            }

            OnActionStart?.Invoke(this);

            if (IsCoroutineAction)
            {
                context.StartCoroutine(ExecuteCoroutine(agentState));
            }
            else
            {
                OnExecute(agentState);
            }
        }

        private IEnumerator ExecuteCoroutine(AgentStateManager agentState)
        {
            yield return new WaitForSeconds(CoroutineDuration);

            isComplete = true;
            OnActionComplete?.Invoke(this);

            if (ApplyEffectsAutomatically)
            {
                ApplyEffects(agentState);
            }

            Cleanup();
        }

        protected virtual void OnExecute(AgentStateManager agentState)
        {
            Debug.LogError("No custom logic for action was implemented!");
        }

        public void Complete(AgentStateManager agentState)
        {
            isComplete = true;
            OnActionComplete?.Invoke(this);

            if (ApplyEffectsAutomatically)
            {
                ApplyEffects(agentState);
            }

            Cleanup();
        }

        /// <summary>
        /// Applies all effects to the agent state.
        /// </summary>
        public void ApplyEffects(AgentStateManager agentState)
        {
            for (int i = 0; i < Effects.Count; i++)
            {
                Effects[i].Apply(agentState);
            }
        }

        /// <summary>
        /// Rolls back all effects to their previous values.
        /// </summary>
        public void RollbackEffects(AgentStateManager agentState)
        {
            for (int i = 0; i < Effects.Count; i++)
            {
                if (i < oldValues.Count && oldValues[i] != null)
                {
                    var state = agentState.GetState(Effects[i].StateName);
                    if (state != null)
                    {
                        state.SetValue(oldValues[i]);
                    }
                }
            }
        }

        /// <summary>
        /// Interrupts the action and rolls back effects.
        /// </summary>
        public void Interrupt(AgentStateManager agentState)
        {
            RollbackEffects(agentState);
            Cleanup();
            OnActionFailed?.Invoke(this);
        }

        private void Cleanup()
        {
            isExecuting = false;
            isComplete = false;
        }

        /// <summary>
        /// For debugging - prints action info.
        /// </summary>
        public void PrintInfo()
        {
            Debug.Log($"[GOAPAction] {ActionName} (weight: {ActionWeight})");
            Debug.Log($"  Preconditions: {Preconditions.Count}");
            foreach (var req in Preconditions)
            {
                Debug.Log($"    {req.StateName} {req.ComparisonType} {req.ExpectedValue}");
            }
            Debug.Log($"  Effects: {Effects.Count}");
            foreach (var eff in Effects)
            {
                Debug.Log($"    {eff.StateName} = {eff.NewValue}");
            }
        }
    }
}
