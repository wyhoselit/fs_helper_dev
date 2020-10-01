using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FoglightHelper.Model;
using FSPSHelper;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using Newtonsoft.Json.Linq;

namespace FoglightHelper
{
    public static partial class FoglightExtensions
    {
        public static ConcurrentDictionary<string, FoglightItemHostGroup> _foglightGroup =
            new ConcurrentDictionary<string, FoglightItemHostGroup>(StringComparer.Ordinal);

        public static FoglightItemHostGroup ParseHostGroup(this JToken currentObj,
            ref OperationStatus opStatus,
            bool cacheOnly = true)
        {
            var hostGroup = new FoglightItemHostGroup();
            if (currentObj.IsNull()) return hostGroup;
            if (currentObj.Type == JTokenType.String)
            {
                var thisKey = currentObj.ToString();

                if (_foglightGroup.TryGetValue(thisKey, out var currentHostGroup))
                {
                    //already have this Group
                    return currentHostGroup;
                    //return currentHostGroup.DeepCopy(); 
                }

                //not in index?
                //2020 09 25
                //optStatus.AddTrace($"{thisKey} not found in _foglightGroup? ");
                currentObj = currentObj.GetValueByUniqueId(thisKey);
            }

            try
            {
                hostGroup.HostId = currentObj.GetJToken("uniqueId").ToString();
                if (_foglightGroup.TryGetValue(hostGroup.HostId, out var currentHostGroup))
                {
                    if (cacheOnly)
                    {
                        return currentHostGroup;
                    }

                    //already have this Group
                    hostGroup.Groups = currentHostGroup.Groups;
                }

                hostGroup.Host = currentObj.GetJToken("name").ToString();


                var thisHost = currentObj.GetJToken("properties");
                if (thisHost.IsNotNull())
                {
                    //20 09 25
                    hostGroup.AlarmFatalCount = thisHost.GetJToken("alarmFatalCount")?.ToObject<int>() ?? 0;
                    hostGroup.AlarmAggregateFatalCount =
                        thisHost.GetJToken("alarmAggregateFatalCount")?.ToObject<int>() ?? 0;
                    hostGroup.AlarmTotalCount = thisHost.GetJToken("alarmTotalCount")?.ToObject<int>() ?? 0;
                    hostGroup.AlarmAggregateTotalCount =
                        thisHost.GetJToken("alarmAggregateTotalCount")?.ToObject<int>() ?? 0;
                    hostGroup.AlarmAggregateCriticalCount =
                        thisHost.GetJToken("alarmAggregateCriticalCount")?.ToObject<int>() ?? 0;
                    hostGroup.AlarmCriticalCount = thisHost.GetJToken("alarmCriticalCount")?.ToObject<int>() ?? 0;
                    hostGroup.AlarmAggregateWarningCount =
                        thisHost.GetJToken("alarmAggregateWarningCount")?.ToObject<int>() ?? 0;
                    hostGroup.AlarmWarningCount = thisHost.GetJToken("alarmWarningCount")?.ToObject<int>() ?? 0;
                }

                hostGroup.HostType =
                    currentObj["links"].GetJToken("_link_to_type_")?.ToString().Replace("/type/", "") ?? "NA";
                var thisDetail = thisHost.GetJToken("detail");

                if (thisDetail.IsNotNull())
                {
                    //try
                    //{
                        if (thisDetail.Type == JTokenType.String)
                        {
                            //20 09 25
                            thisDetail = currentObj.GetValueByUniqueId(thisDetail);
                        }

                    if (thisDetail.Type == JTokenType.Array)
                    {
                        if (thisDetail.Count() > 1)
                        {
                            opStatus.AddTrace($"number of detail more than 1 #{thisDetail.Count()}");
                        }

                        foreach (var d in thisDetail)
                        {
                            var hd = d;
                            if (d.Type == JTokenType.String)
                            {
                                hd = currentObj.GetValueByUniqueId(d);
                            }

                            hostGroup.DetailId = hd.GetJToken("uniqueId")?.ToString() ?? "";
                            hostGroup.DetailName = hd.GetJToken("name")?.ToString() ?? "";
                            // 20 09 26
                            hostGroup.DetailType = hd.GetJToken("links").GetJToken("_link_to_type_")?.ToString().Replace("/type/", "") ?? "NA";
                        }

                    }
                    else
                    {
                        hostGroup.DetailId = thisDetail.GetJToken("uniqueId").ToString();
                        hostGroup.DetailName = thisDetail.GetJToken("name").ToString();
                        hostGroup.DetailType = thisDetail.GetJToken("links").GetJToken("_link_to_type_")?.ToString().Replace("/type/", "") ?? "NA";
                    }
                }
                else
                {
                    hostGroup.DetailId = hostGroup.HostId;
                    hostGroup.DetailName = hostGroup.Host;
                    hostGroup.DetailType = hostGroup.HostType;
                }
            }
            catch (Exception e)
            {
                opStatus.AddTrace("ParseHostGroup: Error");
                opStatus.AddTrace(currentObj);
            }

            if (hostGroup.DetailType == "NA")
            {
                Console.WriteLine();
            }
            _foglightGroup.AddOrUpdate(
                hostGroup.HostId,
                hostGroup,
                (k, oldVal) => hostGroup);
            return hostGroup;
        }

        public static OperationStatus GetHostGroup(
            this FoglightHelper foglightHelper
        )
        {
            var opStatus = new OperationStatus();
            opStatus.Data = GetFoglightGroups();
            if (opStatus.Data.IsNotNull())
            {
                opStatus.AddTrace("Return from cache");
                return opStatus;
            }

            try
            {
                var query = new Dictionary<string, object>();
                var path = "/type/FSMCategory/instances";
                query.Add("includePropertyPatterns", "applicationComponents,detail,alarm.*");
                query.Add("excludePropertyPatterns", ".*");

                query.Add("maxDepth", 2);
                query.Add("maxObjectCount", 50000);
                query.Add("showLinks", true);
                opStatus.AddTrace($"Path: {path}");
                opStatus.AddTrace(query);

                var request = foglightHelper.RestHelper.Get(path, null, query);

                if (!request.Status)
                {
                    request.AddTrace(opStatus.TraceLog);
                    return request;
                }

                opStatus.AddTrace(request.TraceLog);

                var data = ((JObject) request.Data)["data"] ?? new JArray();


                foreach (var g in data.Where(w => w["name"].ToString().Match("Dashboard")))
                {
                    var groupName = g["name"].ToString();
                    var applications = g.SelectToken("$..applicationComponents") ?? new JArray();

                    foreach (var app in applications)
                    {
                        try
                        {
                            var currentGroup = app.ParseHostGroup(ref opStatus, false);
                            currentGroup.AddGroup(groupName);

                            _foglightGroup.AddOrUpdate(
                                currentGroup.HostId,
                                currentGroup,
                                (k, oldVal) => currentGroup);
                        }
                        catch (Exception e)
                        {
                            opStatus.AddTrace("applications convert error");
                            opStatus.AddTrace($"{e.Message}");
                            opStatus.AddTrace($"a: {app}");
                        }
                    }
                }


                opStatus.Data = GetFoglightGroups();

                return opStatus;
            }
            catch (Exception e)
            {
                opStatus.AddTrace("GetGroup Error");
                opStatus.Exception(e);
            }

            return opStatus;
        }

        private static Dictionary<string, FoglightItemHostGroup> GetFoglightGroups()
        {
            if (_foglightGroup.Count == 0)
            {
                return null;
            }
            //https://stackoverflow.com/questions/4330702/how-can-i-convert-a-concurrentdictionary-to-a-dictionary

            var groupdata = _foglightGroup.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value,
                StringComparer.Ordinal);
            return groupdata;
        }
    }
}