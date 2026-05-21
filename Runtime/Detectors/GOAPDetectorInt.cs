using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Detects an integer value from a public property or method and updates a GOAPStateInt.
    /// </summary>
    [AddComponentMenu("GOAP/Detectors/Int Detector")]
    public class GOAPDetectorInt : GOAPDetector
    {
        [Header("Int Source")]
        [Tooltip("GameObject containing the integer value (null = use this GameObject).")]
        [SerializeField] private GameObject sourceObject;

        [Tooltip("Component type name that holds the integer value.")]
        [SerializeField] private string componentName;

        [Tooltip("Property/field name of the integer value.")]
        [SerializeField] private string intPropertyName;

        [Header("Alternative: Direct Value Reference")]
        [Tooltip("Direct reference to a MonoBehaviour with a public int property.")]
        [SerializeField] private MonoBehaviour intSource;

        protected override void CheckState()
        {
            int value = GetIntValue();
            SetValue(value);
        }

        private int GetIntValue()
        {
            if (intSource != null)
            {
                return GetIntFromMonoBehaviour(intSource);
            }

            var go = sourceObject ?? gameObject;
            
            if (!string.IsNullOrEmpty(intPropertyName))
            {
                var comp = GetComponentByName(go);
                if (comp != null)
                {
                    return GetIntFromComponent(comp, intPropertyName);
                }
            }

            return 0;
        }

        private Component GetComponentByName(GameObject go)
        {
            if (string.IsNullOrEmpty(componentName)) return null;

            System.Type compType = System.Type.GetType(componentName);
            
            if (compType == null)
            {
                var assemblies = System.AppDomain.CurrentDomain.GetAssemblies();
                foreach (var asm in assemblies)
                {
                    compType = asm.GetType(componentName);
                    if (compType != null) break;
                }
            }

            if (compType == null) return null;

            var comp = go.GetComponent(compType);
            if (comp == null) comp = go.GetComponentInParent(compType);
            if (comp == null) comp = go.GetComponentInChildren(compType);
            
            return comp;
        }

        private int GetIntFromMonoBehaviour(MonoBehaviour mb)
        {
            var type = mb.GetType();
            var prop = type.GetProperty(intPropertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (prop != null && (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?)))
            {
                return prop.GetValue(mb, null) is int i ? i : 0;
            }
            var field = type.GetField(intPropertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && (field.FieldType == typeof(int) || field.FieldType == typeof(int?)))
            {
                return field.GetValue(mb) is int j ? j : 0;
            }
            return 0;
        }

        private int GetIntFromComponent(Component comp, string propertyName)
        {
            var type = comp.GetType();
            var prop = type.GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (prop != null && (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?)))
            {
                return prop.GetValue(comp, null) is int i ? i : 0;
            }
            var field = type.GetField(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && (field.FieldType == typeof(int) || field.FieldType == typeof(int?)))
            {
                return field.GetValue(comp) is int j ? j : 0;
            }
            return 0;
        }
    }
}
