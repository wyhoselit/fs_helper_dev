using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{
    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    public class NagiosServicePerformanceRawView: NagiosServicePerformanceView
    {
        public NagiosPerfValue NagiosPerfValue { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}
