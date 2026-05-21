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
            set
            {
                var oldValue = stringValue;
                stringValue = value?.ToString() ?? "";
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

        public override Type GetValueType() => typeof(string);
    }
}
