using System;

namespace GOAP
{
    /// <summary>
    /// An integer state instance.
    /// Created from GOAPStateDataInt assets by state managers.
    /// </summary>
    public class GOAPStateInt : GOAPState
    {
        private int intValue;

        public override object Value
        {
            get => intValue;
            set => intValue = value is int i ? i : int.Parse(value.ToString());
        }

        public int IntValue
        {
            get => intValue;
            set
            {
                var oldValue = intValue;
                intValue = value;
                if (oldValue != value)
                {
                    FireStateUpdated();
                }
            }
        }

        public GOAPStateInt(string stateName, int initialValue) 
            : base(stateName, null, initialValue)
        {
            intValue = initialValue;
        }

        public override void SetValue(object value, bool fireEvent = true)
        {
            intValue = value is int i ? i : int.Parse(value.ToString());
            if (fireEvent)
            {
                FireStateUpdated();
            }
        }

        public override Type GetValueType() => typeof(int);
    }
}
