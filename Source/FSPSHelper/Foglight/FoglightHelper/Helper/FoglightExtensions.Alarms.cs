using System;
using System.Collections.Generic;
using System.Linq;
using FoglightHelper.Model;
using FSPSHelper;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using Newtonsoft.Json.Linq;

namespace FoglightHelper
{
    public static partial class FoglightExtensions
    {
        public static OperationStatus GetCurrentAlarmsData(
            this FoglightHelper foglightHelper,
            object setting = null)
        {
            //if (setting == null)
            //{
            //    return OperationStatus.CreateFromException("setting is null", new NullReferenceException("setting"));
            //}

            var opStatus = new OperationStatus();
            opStatus.AddTrace(setting);
            try
            {
                var thisSetting = setting.ToJObject();

                var path = "/alarm/current";
                var responseAlarms = foglightHelper.RestHelper.Get(path);
                if (!responseAlarms.Status)
                {
                    responseAlarms.AddTrace(opStatus.TraceLog);
                    return responseAlarms;
                }

                opStatus.AddTrace(responseAlarms.TraceLog);

                var data = ((JObject) responseAlarms.Data)["data"] ?? new JArray();

                var topologyData = foglightHelper.GetTopologybyIds(
                        data
                            .Select(s => s.SelectToken("topologyObjectID").ToString()).ToList()
                    );
                var hostInfo = new List<FoglightItemHostGroup>();
                if (topologyData.Status)
                {
                    hostInfo = (List<FoglightItemHostGroup>)topologyData.Data ?? new List<FoglightItemHostGroup>();
                }

                var alarmList = new List<FoglightAlarmData>();
                foreach (var a in data)
                {
                    try
                    {
                        var thisId = a.GetJToken("topologyObjectID").ToString();
                        var host = hostInfo?.First(s => s.Id == thisId) ?? new FoglightItemHostGroup();
                        var thisAlarm = new FoglightAlarmData(host);
                        thisAlarm.Message = a.GetJToken("message").ToString();
                        thisAlarm.AcknowledgedTimeRaw = a.GetJToken("AcknowledgedTime").ToObject<double>();
                        thisAlarm.Acknowledged = a.GetJToken("Acknowledged").ToObject<bool>();
                        thisAlarm.Cleared = a.GetJToken("Cleared").ToObject<bool>();
                        thisAlarm.ClearedTimeRaw = a.GetJToken("ClearedTime").ToObject<double>();
                        thisAlarm.CreatedTimeRaw = a.GetJToken("CreatedTime").ToObject<double>();
                        thisAlarm.RuleId = a.GetJToken("RuleId").ToString();
                        thisAlarm.RuleName = a.GetJToken("RuleName").ToString();
                        thisAlarm.Severity = a.GetJToken("Severity").ToObject<int>();
                        thisAlarm.SourceId = a.GetJToken("SourceId").ToString();
                        thisAlarm.SourceName = a.GetJToken("SourceName").ToString();
                        thisAlarm.TopologyObjectId = a.GetJToken("TopologyObjectId").ToString();
                        alarmList.Add(thisAlarm);
                    }
                    catch (Exception e)
                    {
                        
                        opStatus.AddTrace("GetCurrentAlarmsData Convert Error");
                        opStatus.AddTrace(a);
                        opStatus.Exception(e);
                    }
                }
                opStatus.Data = alarmList;



            }
            catch (Exception e)
            {

                opStatus.AddTrace("GetCurrentAlarmsData Error");
                opStatus.Exception(e);
            }

            return opStatus;
        }
    }
}