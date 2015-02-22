using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;

namespace Foreshow.Helper.FET.Model.LogStatus.View
{
    public class LogStatusNodes : List<LogStatusNode>
    {
        public string Information
        {
            get
            {
                return this.ToJson(JsonFormatting.Indented)
                    
            }
        }
    }
}
