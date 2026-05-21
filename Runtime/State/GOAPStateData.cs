using System;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Base class for all GOAP state data.
    /// This is a ScriptableObject that contains only immutable data defined in the editor.
    /// Never changes during execution - instances are created via CreateInstance().
    /// </summary>
    public abstract class GOAPStateData : ScriptableObject
    {
        [Header("State Identification")]
        [Tooltip("Unique name for this state. Used to reference in actions and goals.")]
        [SerializeField] private string stateName;

        [Tooltip("Internal ID for state comparison. Auto-generated if empty.")]
        [SerializeField] private string stateId;

        public string StateName => stateName;
        public string StateId => string.IsNullOrEmpty(stateId) ? (stateId = Guid.NewGuid().ToString()) : stateId;

        /// <summary>
        /// Factory method - creates an instance from this data.
        /// Override this in derived classes to return custom instance types.
        /// </summary>
        public abstract GOAPState CreateInstance();

        public void PrintInfo()
        {
            Debug.Log($"[GOAPStateData] {name} (name: {stateName}, id: {StateId})");
        }
    }

    /// <summary>
    /// Generic base class for typed state data.
    /// </summary>
    public abstract class GOAPStateData<T> : GOAPStateData
    {
        [Header("Initial Value")]
        [Tooltip("The initial value for this state.")]
        [SerializeField] private T initialValue;

        public T InitialValue => initialValue;
    }

    /// <summary>
    /// Bool state data asset.
    /// </summary>
    [CreateAssetMenu(menuName = "GOAP/States/Bool State Data", order = 0)]
    public class GOAPStateDataBool : GOAPStateData<bool>
    {
        public override GOAPState CreateInstance()
        {
            return new GOAPStateBool(StateName, InitialValue);
        }
    }

    /// <summary>
    /// Int state data asset.
    /// </summary>
    [CreateAssetMenu(menuName = "GOAP/States/Int State Data", order = 1)]
    public class GOAPStateDataInt : GOAPStateData<int>
    {
        public override GOAPState CreateInstance()
        {
            return new GOAPStateInt(StateName, InitialValue);
        }
    }

    /// <summary>
    /// Float state data asset.
    /// </summary>
    [CreateAssetMenu(menuName = "GOAP/States/Float State Data", order = 2)]
    public class GOAPStateDataFloat : GOAPStateData<float>
    {
        public override GOAPState CreateInstance()
        {
            return new GOAPStateFloat(StateName, InitialValue);
        }
    }

    /// <summary>
    /// String state data asset.
    /// </summary>
    [CreateAssetMenu(menuName = "GOAP/States/String State Data", order = 3)]
    public class GOAPStateDataString : GOAPStateData<string>
    {
        public override GOAPState CreateInstance()
        {
            return new GOAPStateString(StateName, InitialValue);
        }
    }

    /// <summary>
    /// Vector3 state data asset.
    /// </summary>
    [CreateAssetMenu(menuName = "GOAP/States/Vector3 State Data", order = 4)]
    public class GOAPStateDataVector3 : GOAPStateData<Vector3>
    {
        public override GOAPState CreateInstance()
        {
            return new GOAPStateVector3(StateName, InitialValue);
        }
    }
}
