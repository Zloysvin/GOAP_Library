using System;

namespace GOAP
{
    /// <summary>
    /// A string state instance.
    /// Created from GOAPStateDataString assets by state managers.
    /// </summary>
    public class GOAPStateString : GOAPState
    {
        private string stringValue = "";

        public override object Value
        {
            get => stringValue;
            set => stringValue = value?.ToString() ?? "";
        }

        public string StringValue
        {
            get => stringValue;
            set
            {
                var oldValue = stringValue;
                stringValue = value ?? "";
                if (oldValue != stringValue)
                {
                    FireStateUpdated();
                }
            }
        }

        public GOAPStateString(string stateName, string initialValue) 
            : base(stateName, null, initialValue)
        {
            stringValue = initialValue ?? "";
        }

        public override void SetValue(object value, bool fireEvent = true)
        {
            stringValue = value?.ToString() ?? "";
            if (fireEvent)
            {
                FireStateUpdated();
            }
        }

        public override Type GetValueType() => typeof(string);
    }
}
