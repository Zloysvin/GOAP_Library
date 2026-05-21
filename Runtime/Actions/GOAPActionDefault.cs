using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Default concrete implementation of GOAPAction.
    /// Use this as a base class for custom action runtime instances.
    ///
    /// Create custom actions by extending this class:
    ///
    /// public class MyAttackAction : GOAPActionDefault
    /// {
    ///     protected MyAttackAction(GOAPActionData data) : base(data) { }
    ///
    ///     protected override void OnExecute(AgentStateManager agentState)
    ///     {
    ///         // Your custom logic here
    ///         // Call Complete(agentState) when done
    ///     }
    /// }
    ///
    /// And create a matching ScriptableObject:
    ///
    /// [CreateAssetMenu(menuName = "GOAP/Actions/Attack")]
    /// public class MyAttackActionData : GOAPDefaultActionScriptableObject
    /// {
    ///     protected override GOAPAction CreateRuntimeInstance()
    ///     {
    ///         return new MyAttackAction(this);
    ///     }
    /// }
    /// </summary>
    public class GOAPActionDefault : GOAPAction
    {
        public GOAPActionDefault(GOAPActionData data) : base(data)
        {
        }

        protected override void OnExecute(AgentStateManager agentState)
        {
            Debug.Log($"[GOAPActionDefault] OnExecute called for '{ActionName}'. Override this method in your custom action.");
        }
    }
}
