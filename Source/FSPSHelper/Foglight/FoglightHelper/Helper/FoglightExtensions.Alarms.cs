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
                //21'01-28
                opStatus.AddTrace(thisSetting);
                //21'0116
                var query = new Dictionary<string, object>();
                var maxObjectCount = thisSetting.GetJToken("maxObjectCount")?.ToString() ?? "50000";
                //21' 0128
                var topn = thisSetting.GetJToken("topn")?.ToObject<int>() ?? 50;
                //if(topn <= 0)
                //{
                //    topn = 50;
                //}
                //21'0118 
                var sourceName = thisSetting.GetJToken("sourceName")?.ToString() ?? "VMW";
                //21' 0128
                var outdateTime = thisSetting.GetJToken("outdateTime")?.ToObject<double>() ?? 0 ;

                query.Add("maxObjectCount", maxObjectCount);

                var path = "/alarm/current"; //?maxObjectCount={maxObjectCount}
                var responseAlarms = foglightHelper.RestHelper.Get(path, null, query);

                if (!responseAlarms.Status)
                {
                    responseAlarms.AddTrace(opStatus.TraceLog);
                    return responseAlarms;
                }

                opStatus.AddTrace("GetCurrentAlert: start log");
                opStatus.AddTrace(responseAlarms.TraceLog);
                opStatus.AddTrace("GetCurrentAlert: end log");

                var data = ((JObject) responseAlarms.Data)["data"] ?? new JArray();

                var alarmList = new List<FoglightAlarmData>();
                var notMatch = 0;
                foreach (var a in data)
                {
                    try
                    {
                        if (a.Type == JTokenType.String)
                        {
                            //20.10.05
                            opStatus.AddTrace($"current {a} is string ? ");
                            continue;
                        }

                        var thisId = a.GetJToken("topologyObjectID").ToString();
                        //21'0111 cannot convert to alarm null exception with no rule 
                        //var host = hostInfo?.FirstOrDefault(s => s.Id == thisId) ?? new FoglightItemHostGroup();
                        var thisAlarm = new FoglightAlarmData();
                        thisAlarm.DetailId = thisAlarm.HostId = thisId;
                        thisAlarm.CreatedTimeRaw = a.GetJToken("CreatedTime")?.ToObject<double>() ?? 0;

                        thisAlarm.SourceName = a.GetJToken("SourceName")?.ToString() ?? "";

                        //21'0128
                        if (outdateTime > 0 && thisAlarm.CreatedTimeRaw < outdateTime)
                        {
                            Console.WriteLine($"[{thisAlarm.SourceName}] {thisAlarm.CreatedTimeRaw} < {outdateTime}");
                            notMatch++;
                            continue;
                        }

                        thisAlarm.Message = a.GetJToken("message")?.ToString() ?? "";
                        thisAlarm.AcknowledgedTimeRaw = a.GetJToken("AcknowledgedTime")?.ToObject<double>() ?? 0;
                        thisAlarm.Acknowledged = a.GetJToken("Acknowledged")?.ToObject<bool>() ?? false;
                        thisAlarm.Cleared = a.GetJToken("Cleared")?.ToObject<bool>() ?? false;
                        thisAlarm.ClearedTimeRaw = a.GetJToken("ClearedTime")?.ToObject<double>() ?? 0;
                        
                        thisAlarm.RuleId = a.GetJToken("RuleId")?.ToString() ?? "";
                        thisAlarm.RuleName = a.GetJToken("RuleName")?.ToString() ?? "";
                        thisAlarm.Severity = a.GetJToken("Severity")?.ToObject<int>() ?? 0;
                        thisAlarm.SourceId = a.GetJToken("SourceId")?.ToString() ?? "";
                        thisAlarm.TopologyObjectId = a.GetJToken("TopologyObjectId").ToString();
                        
                            //.Where(w => outdateTime > 0 || w.CreatedTimeRaw >= outdateTime)

                        if (thisAlarm.SourceName.StringFilter(sourceName))
                        {
                            alarmList.Add(thisAlarm);
                        }
                        else
                        {
                            Console.WriteLine($"[{thisAlarm.SourceName}] not in [{sourceName}]");
                            notMatch++;
                        }
                    }
                    catch (Exception e)
                    {
                        //21'0104
                        opStatus.AddTrace("GetCurrentAlarmsData Convert Error", true);
                        opStatus.AddTrace(a, true);
                        opStatus.AddTrace(e, true);
                    }
                }

                //21'0116
                alarmList = alarmList
                    //.Where(w => w.SourceName.StringFilter(sourceName))
                    .OrderByDescending(o => o.Severity)
                    //21'0128
                    .ThenByDescending(o => o.CreatedTimeRaw)
                    .ToList();
                var getHostList = new List<string>();
                getHostList.AddRange(
                    alarmList.Where(w => w.Severity == 4).Take(topn).Select(s => s.TopologyObjectId)
                );
                getHostList.AddRange(
                    alarmList.Where(w => w.Severity == 3).Take(topn).Select(s => s.TopologyObjectId)
                );

                getHostList.AddRange(
                    alarmList.Where(w => w.Severity == 2).Take(topn).Select(s => s.TopologyObjectId)
                );
                //get only topn 
                var topologyData = foglightHelper.GetTopologybyIds(
                    getHostList,
                    setting
                );
                var hostInfo = new List<FoglightItemHostGroup>();
                if (topologyData.Status)
                {
                    hostInfo = (List<FoglightItemHostGroup>) topologyData.Data ?? new List<FoglightItemHostGroup>();
                    foreach (var h in hostInfo)
                    {
                        foreach (var a in alarmList.Where(w => w.TopologyObjectId == h.Id))
                        {
                            a.Name = h.Name;
                            a.Host = h.Host;
                            a.HostId = h.HostId;
                            a.DetailId = h.DetailId;
                            a.DetailName = h.DetailName;
                            a.HostType = h.HostType;
                            a.DetailType = h.DetailType;
                            a.Groups = h.Groups;
                        }
                    }
                }
                else
                {
                    //21' 01 15
                    opStatus.AddTrace("GetCurrentAlarmsData: Cannot get toplogyObjectID", true);
                    opStatus.AddTrace(topologyData.TraceLog, true);
                    //Console.WriteLine($"GetCurrentAlarmsData: cannot get toplogyObjectId");
                }

                opStatus.AddTrace("GetTopologybyIds: start log");
                opStatus.AddTrace(topologyData.TraceLog);
                opStatus.AddTrace("GetTopologybyIds: end log");


                Console.WriteLine(
                    $"GetCurrentAlarmsData: Response: {data.Count()} vs Convert: {alarmList.Count}+ notMatch:{notMatch}");
                opStatus.Data = alarmList;
            }
            catch (Exception e)
            {
                //21'0104
                opStatus.AddTrace("GetCurrentAlarmsData Error", true);
                opStatus.Exception(e);
            }

            return opStatus;
        }
    }
}