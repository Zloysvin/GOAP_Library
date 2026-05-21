using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Default concrete implementation of GOAPActionData.
    /// Use this as a base class for custom action data assets.
    ///
    /// Create custom action data by extending this class:
    ///
    /// [CreateAssetMenu(menuName = "GOAP/Actions/My Custom Action")]
    /// public class MyCustomActionData : GOAPDefaultActionData
    /// {
    ///     public override GOAPAction CreateRuntimeInstance()
    ///     {
    ///         return new MyCustomAction(this);
    ///     }
    /// }
    /// </summary>
    [CreateAssetMenu(menuName = "GOAP/Actions/Default Action", order = 0)]
    public class GOAPDefaultActionData : GOAPActionData
    {
        public override GOAPAction CreateRuntimeInstance()
        {
            return new GOAPActionDefault(this);
        }
    }
}
