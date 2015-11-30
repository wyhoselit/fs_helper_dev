using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FSHelper.Nagios.Model
{
    using Newtonsoft.Json;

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

         [JsonIgnore]
        public virtual string RawData
        {
            get
            {
               //return this.GetProperties()
               //     .Where(p => p.CanRead  && !p.GetGetMethod().IsVirtual )
               //     .Select(s => s.Name + "=" + s.GetValue(s.Name))
               //     .JoinFormat("&","");
                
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
