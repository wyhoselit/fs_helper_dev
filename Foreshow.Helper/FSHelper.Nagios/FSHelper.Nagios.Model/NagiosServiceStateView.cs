using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;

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
        public int ServiceCurrentState { get; set; }
        public string ServicePerfData { get; set; }
        public string ServiceOutput { get; set; }
        public DateTime StatusUpdateTime { get; set; }

        public virtual List<string> ServicePerfList
        {
            get
            {
//load1 = 0.060; 15.000; 30.000; 0; load5 = 0.030; 10.000; 20.000; 0; load15 = 0.050; 5.000; 10.000; 0;
//time=0.005436s;;;0.000000 size=290B;;;0
//in=.691760Mb/s;500;800 out=16.122856Mb/s;500;800
//users=0;5;10;0
//swap=3999MB;0;0;0;3999
//procs=144;200;250;0;
                var data = new List<string>();

                return data;
            }
        }

        public virtual string RawData
        {
            get
            {
                return "HostGroup=" + HostGroup + "&" +
                   "HostAlias=" + HostAlias + "&" +
                   "HostDisplayName=" + HostDisplayName + "&" +
                   "ServiceDisplayName=" + ServiceDisplayName + "&" +
                   "ServiceCurrentState=" + ServiceCurrentState + "&" +
                   "ServicePerfData=" + ServicePerfData + "&" +
                   "ServiceOutput=" + ServiceOutput + "&" +
                   "StatusUpdateTime=" + StatusUpdateTime.ToString("O");
            }
            
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}
