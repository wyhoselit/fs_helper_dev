using System;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Newtonsoft.Json;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    [Serializable]
    public class IcingaServiceStateView
    {
        public string Id { get; set; }
        public string HostGroup { get; set; }
        public int InstanceId { get; set; }
        public int HostObjectId { get; set; }
        public int ServiceObjectId { get; set; }
        public string ServiceGroup { get; set; }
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

                return $"HostGroup={HostGroup}" +
                       $"&HostAlias={HostAlias}" +
                       $"&HostDisplay={HostDisplayName}" +
                       $"&ServiceDisplay={ServiceDisplayName}" +
                       $"&State={ServiceCurrentState}" +
                       $"&PerfData={ServicePerfData}" +
                       $"&Output={ServiceOutput}" +
                       $"&Update={StatusUpdateTime.ToString("O")}";
            }
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}