using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{
    public class NagiosServicesCache
    {
        public DateTime UpdateTime { get; set; }
        public NagiosServiceStateViews NagiosServices { get; set; }
    }
}
