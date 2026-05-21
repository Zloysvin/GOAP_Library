using System;
using System.Collections.Generic;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Base class for all GOAP action data.
    /// This is a ScriptableObject that contains only immutable data defined in the editor.
    /// Never changes at runtime - runtime instances are created via CreateRuntimeInstance().
    /// </summary>
    public abstract class GOAPActionData : ScriptableObject
    {
        [Header("Action Info")]
        [Tooltip("Unique name for this action. Used for debugging.")]
        [SerializeField] public string actionName;

        [Tooltip("Cost/weight of this action. Lower = preferred.")]
        [SerializeField] public float actionWeight = 1f;

        [Header("Preconditions")]
        [Tooltip("States that must be true for this action to be executable.")]
        [SerializeField] public List<StateRequirement> preconditions = new List<StateRequirement>();

        [Header("Effects")]
        [Tooltip("State changes this action will apply when completed.")]
        [SerializeField] public List<StateEffect> effects = new List<StateEffect>();

        [Header("Execution Settings")]
        [Tooltip("If true, effects are applied automatically when action completes.")]
        [SerializeField] public bool applyEffectsAutomatically = true;

        [Tooltip("If true, action completes after coroutineDuration seconds (no custom code needed).")]
        [SerializeField] public bool isCoroutineAction = false;

        [Tooltip("Duration in seconds for coroutine actions.")]
        [SerializeField] public float coroutineDuration = 1f;

        public string ActionName { get; private set; }
        public float ActionWeight { get; private set; }
        public List<StateRequirement> Preconditions { get; private set; }
        public List<StateEffect> Effects { get; private set; }
        public bool ApplyEffectsAutomatically { get; private set; }
        public bool IsCoroutineAction { get; private set; }
        public float CoroutineDuration { get; private set; }

        public abstract GOAPAction CreateRuntimeInstance();

        public void InitializeData(GOAPAction action)
        {
            action.ActionName = actionName;
            action.ActionWeight = actionWeight;
            action.Preconditions = preconditions;
            action.Effects = effects;
            action.ApplyEffectsAutomatically = applyEffectsAutomatically;
            action.IsCoroutineAction = isCoroutineAction;
            action.CoroutineDuration = coroutineDuration;
        }

        /// <summary>
        /// For debugging - prints action info.
        /// </summary>
        public void PrintInfo()
        {
            Debug.Log($"[GOAPActionData] {name} (weight: {actionWeight})");
            Debug.Log($"  Preconditions: {preconditions.Count}");
            foreach (var req in preconditions)
            {
                Debug.Log($"    {req.StateName} {req.ComparisonType} {req.ExpectedValue}");
            }
            Debug.Log($"  Effects: {effects.Count}");
            foreach (var eff in effects)
            {
                Debug.Log($"    {eff.StateName} = {eff.NewValue}");
            }
        }
    }
}
