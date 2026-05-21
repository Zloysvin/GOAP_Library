using System;

namespace GOAP
{
    /// <summary>
    /// A float state instance.
    /// Created from GOAPStateDataFloat assets by state managers.
    /// </summary>
    public class GOAPStateFloat : GOAPState
    {
        private float floatValue;

        public override object Value
        {
            get => floatValue;
            set => floatValue = value is float f ? f : float.Parse(value.ToString());
        }

        public float FloatValue
        {
            get => floatValue;
            set
            {
                var oldValue = floatValue;
                floatValue = value;
                if (oldValue != value)
                {
                    FireStateUpdated();
                }
            }
        }

        public GOAPStateFloat(string stateName, float initialValue) 
            : base(stateName, null, initialValue)
        {
            floatValue = initialValue;
        }

        public override void SetValue(object value, bool fireEvent = true)
        {
            floatValue = value is float f ? f : float.Parse(value.ToString());
            if (fireEvent)
            {
                FireStateUpdated();
            }
        }

        public override Type GetValueType() => typeof(float);
    }
}
