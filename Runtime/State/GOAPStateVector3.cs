using System;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// A Vector3 state instance.
    /// Created from GOAPStateDataVector3 assets by state managers.
    /// </summary>
    public class GOAPStateVector3 : GOAPState
    {
        private Vector3 vectorValue = Vector3.zero;

        public override object Value
        {
            get => vectorValue;
            set => vectorValue = value is Vector3 v ? v : ParseVector3(value.ToString());
        }

        public Vector3 VectorValue
        {
            get => vectorValue;
            set
            {
                var oldValue = vectorValue;
                vectorValue = value;
                if (oldValue != value)
                {
                    FireStateUpdated();
                }
            }
        }

        public GOAPStateVector3(string stateName, Vector3 initialValue) 
            : base(stateName, null, initialValue)
        {
            vectorValue = initialValue;
        }

        public override void SetValue(object value, bool fireEvent = true)
        {
            vectorValue = value is Vector3 v ? v : ParseVector3(value.ToString());
            if (fireEvent)
            {
                FireStateUpdated();
            }
        }

        public override Type GetValueType() => typeof(Vector3);

        private static Vector3 ParseVector3(string str)
        {
            if (string.IsNullOrEmpty(str)) return Vector3.zero;

            try
            {
                // Try parsing Unity format: (x, y, z)
                str = str.Trim('(', ')');
                var parts = str.Split(',');
                if (parts.Length >= 3)
                {
                    return new Vector3(
                        float.Parse(parts[0].Trim()),
                        float.Parse(parts[1].Trim()),
                        float.Parse(parts[2].Trim())
                    );
                }
            }
            catch
            {
                // Fall through to default
            }

            return Vector3.zero;
        }
    }
}
