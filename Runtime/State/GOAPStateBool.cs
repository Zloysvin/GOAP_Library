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
            set => boolValue = value is bool b ? b : bool.Parse(value.ToString());
        }

        public bool BoolValue
        {
            get => boolValue;
            set
            {
                var oldValue = boolValue;
                boolValue = value;
                if (oldValue != value)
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

        public override void SetValue(object value, bool fireEvent = true)
        {
            boolValue = value is bool b ? b : bool.Parse(value.ToString());
            if (fireEvent)
            {
                FireStateUpdated();
            }
        }

        public override Type GetValueType() => typeof(bool);
    }
}
