using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Detects a boolean value from a public property or method and updates a GOAPStateBool.
    /// </summary>
    [AddComponentMenu("GOAP/Detectors/Bool Detector")]
    public class GOAPDetectorBool : GOAPDetector
    {
        [Header("Bool Source")]
        [Tooltip("GameObject containing the boolean value (null = use this GameObject).")]
        [SerializeField] private GameObject sourceObject;

        [Tooltip("Component type that holds the boolean value.")]
        [SerializeField] private string componentName;

        [Tooltip("Property/field name of the boolean value.")]
        [SerializeField] private string boolPropertyName;

        [Header("Alternative: Direct Value Reference")]
        [Tooltip("Direct reference to a MonoBehaviour with a public bool property.")]
        [SerializeField] private MonoBehaviour boolSource;

        protected override void CheckState()
        {
            bool value = GetBoolValue();
            SetValue(value);
        }

        private bool GetBoolValue()
        {
            if (boolSource != null)
            {
                return GetBoolFromMonoBehaviour(boolSource);
            }

            var go = sourceObject ?? gameObject;
            
            if (!string.IsNullOrEmpty(boolPropertyName))
            {
                var comp = GetComponentByName(go);
                if (comp != null)
                {
                    return GetBoolFromComponent(comp, boolPropertyName);
                }
            }

            return false;
        }

        private Component GetComponentByName(GameObject go)
        {
            if (string.IsNullOrEmpty(componentName)) return null;

            System.Type compType = null;
            
            compType = System.Type.GetType(componentName);
            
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

        private bool GetBoolFromMonoBehaviour(MonoBehaviour mb)
        {
            var type = mb.GetType();
            // Try property first
            var prop = type.GetProperty(boolPropertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (prop != null && prop.PropertyType == typeof(bool))
            {
                return (bool)prop.GetValue(mb, null);
            }
            // Try field
            var field = type.GetField(boolPropertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && field.FieldType == typeof(bool))
            {
                return (bool)field.GetValue(mb);
            }
            return false;
        }

        private bool GetBoolFromComponent(Component comp, string propertyName)
        {
            var type = comp.GetType();
            var prop = type.GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (prop != null && prop.PropertyType == typeof(bool))
            {
                return (bool)prop.GetValue(comp, null);
            }
            var field = type.GetField(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && field.FieldType == typeof(bool))
            {
                return (bool)field.GetValue(comp);
            }
            return false;
        }
    }
}
