using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{
    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    public class NagiosPerfValue
    {
        private double _amount;

        public string Description { get; set; }

        public NagiosPerfValue()
        {
            
        }

        public NagiosPerfValue(Double amount, string unit="", string description="")
        {
            Amount = amount;
            Unit = unit;
            Description = description;
        }
        public double Amount
        {
            get
            {
                return _amount;;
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
