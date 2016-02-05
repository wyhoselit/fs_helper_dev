namespace FSHelper.Nagios.Model
{
    #region

    using System;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    #endregion

    public class NagiosPerfValue
    {
        private double _amount;

        public string Description { get; set; }

        public NagiosPerfValue()
        {
        }

        public NagiosPerfValue(Double amount, string unit = "", string description = "")
        {
            Amount = amount;
            Unit = unit;
            Description = description;
        }

        public double Amount
        {
            get
            {
                return _amount;
                ;
            }
            set
            {
                if (value == Double.MinValue)
                {
                    _amount = Double.NaN;
                }
                _amount = value;
            }
        }

        public string Unit { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}