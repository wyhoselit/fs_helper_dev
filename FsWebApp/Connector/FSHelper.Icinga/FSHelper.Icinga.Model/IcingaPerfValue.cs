using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    public class IcingaPerfValue
    {
        private double _amount;

        public IcingaPerfValue()
        {
        }

        public IcingaPerfValue(double amount, string unit = "", string description = "")
        {
            Amount = amount;
            Unit = unit;
            Description = description;
        }

        public string Description { get; set; }

        public double Amount
        {
            get
            {
                return _amount;
                ;
            }
            set
            {
                if (value == double.MinValue)
                {
                    _amount = double.NaN;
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