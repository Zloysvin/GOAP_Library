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
            set
            {
                var oldValue = floatValue;
                floatValue = value is float f ? f : float.Parse(value.ToString());
                if (oldValue != floatValue)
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

        public override Type GetValueType() => typeof(float);
    }
}
