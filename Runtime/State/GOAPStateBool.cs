using System;

namespace GOAP
{
    /// <summary>
    /// A boolean state instance.
    /// Created from GOAPStateDataBool assets by state managers.
    /// </summary>
    public class GOAPStateBool : GOAPState
    {
        private bool boolValue;

        public override object Value
        {
            get => boolValue;
            set
            {
                var oldValue = boolValue;
                boolValue = value is bool b ? b : bool.Parse(value.ToString());
                if (oldValue != boolValue)
                {
                    FireStateUpdated();
                }
            }
        }

        public GOAPStateBool(string stateName, bool initialValue)
            : base(stateName, null, initialValue)
        {
            boolValue = initialValue;
        }

        public override Type GetValueType() => typeof(bool);
    }
}
