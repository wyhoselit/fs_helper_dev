using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Model
{
    [Serializable]
    public class   NagiosServiceStateView
    {
        public string HostGroup { get; set; }
        public string HostAlias { get; set; }
        public string HostDisplayName { get; set; }
        public string HostAddress { get; set; }
        public string ServiceDisplayName { get; set; }
        public string ServiceCurrentState { get; set; }
        public string ServicePerfData { get; set; }
        public string ServiceOutput { get; set; }
        public DateTime ServiceStatusUpdateTime { get; set; }

    }
}
