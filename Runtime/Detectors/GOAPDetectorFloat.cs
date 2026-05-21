using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Detects a float value from a public property or method and updates a GOAPStateFloat.
    /// </summary>
    [AddComponentMenu("GOAP/Detectors/Float Detector")]
    public class GOAPDetectorFloat : GOAPDetector
    {
        [Header("Float Source")]
        [Tooltip("GameObject containing the float value (null = use this GameObject).")]
        [SerializeField] private GameObject sourceObject;

        [Tooltip("Component type name that holds the float value.")]
        [SerializeField] private string componentName;

        [Tooltip("Property/field name of the float value.")]
        [SerializeField] private string floatPropertyName;

        [Header("Alternative: Direct Value Reference")]
        [Tooltip("Direct reference to a MonoBehaviour with a public float property.")]
        [SerializeField] private MonoBehaviour floatSource;

        protected override void CheckState()
        {
            float value = GetFloatValue();
            SetValue(value);
        }

        private float GetFloatValue()
        {
            if (floatSource != null)
            {
                return GetFloatFromMonoBehaviour(floatSource);
            }

            var go = sourceObject ?? gameObject;
            
            if (!string.IsNullOrEmpty(floatPropertyName))
            {
                var comp = GetComponentByName(go);
                if (comp != null)
                {
                    return GetFloatFromComponent(comp, floatPropertyName);
                }
            }

            return 0f;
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

        private float GetFloatFromMonoBehaviour(MonoBehaviour mb)
        {
            var type = mb.GetType();
            var prop = type.GetProperty(floatPropertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (prop != null && (prop.PropertyType == typeof(float) || prop.PropertyType == typeof(float?)))
            {
                return prop.GetValue(mb, null) is float f ? f : 0f;
            }
            var field = type.GetField(floatPropertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && (field.FieldType == typeof(float) || field.FieldType == typeof(float?)))
            {
                return field.GetValue(mb) is float f ? f : 0f;
            }
            return 0f;
        }

        private float GetFloatFromComponent(Component comp, string propertyName)
        {
            var type = comp.GetType();
            var prop = type.GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (prop != null && (prop.PropertyType == typeof(float) || prop.PropertyType == typeof(float?)))
            {
                return prop.GetValue(comp, null) is float f ? f : 0f;
            }
            var field = type.GetField(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && (field.FieldType == typeof(float) || field.FieldType == typeof(float?)))
            {
                return field.GetValue(comp) is float f ? f : 0f;
            }
            return 0f;
        }
    }
}
