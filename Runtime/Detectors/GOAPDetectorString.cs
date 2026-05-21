using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Detects a string value from a public property or method and updates a GOAPStateString.
    /// </summary>
    [AddComponentMenu("GOAP/Detectors/String Detector")]
    public class GOAPDetectorString : GOAPDetector
    {
        [Header("String Source")]
        [Tooltip("GameObject containing the string value (null = use this GameObject).")]
        [SerializeField] private GameObject sourceObject;

        [Tooltip("Component type name that holds the string value.")]
        [SerializeField] private string componentName;

        [Tooltip("Property/field name of the string value.")]
        [SerializeField] private string stringPropertyName;

        [Header("Alternative: Direct Value Reference")]
        [Tooltip("Direct reference to a MonoBehaviour with a public string property.")]
        [SerializeField] private MonoBehaviour stringSource;

        protected override void CheckState()
        {
            string value = GetStringValue();
            SetValue(value);
        }

        private string GetStringValue()
        {
            if (stringSource != null)
            {
                return GetStringFromMonoBehaviour(stringSource);
            }

            var go = sourceObject ?? gameObject;
            
            if (!string.IsNullOrEmpty(stringPropertyName))
            {
                var comp = GetComponentByName(go);
                if (comp != null)
                {
                    return GetStringFromComponent(comp, stringPropertyName);
                }
            }

            return "";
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

        private string GetStringFromMonoBehaviour(MonoBehaviour mb)
        {
            var type = mb.GetType();
            var prop = type.GetProperty(stringPropertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (prop != null && prop.PropertyType == typeof(string))
            {
                return prop.GetValue(mb, null) as string ?? "";
            }
            var field = type.GetField(stringPropertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && field.FieldType == typeof(string))
            {
                return field.GetValue(mb) as string ?? "";
            }
            return "";
        }

        private string GetStringFromComponent(Component comp, string propertyName)
        {
            var type = comp.GetType();
            var prop = type.GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (prop != null && prop.PropertyType == typeof(string))
            {
                return prop.GetValue(comp, null) as string ?? "";
            }
            var field = type.GetField(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && field.FieldType == typeof(string))
            {
                return field.GetValue(comp) as string ?? "";
            }
            return "";
        }
    }
}
