using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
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
        public static ConcurrentDictionary<string, FoglightItemHostGroup> _foglightGroup =
            new ConcurrentDictionary<string, FoglightItemHostGroup>(StringComparer.Ordinal);

        public static List<FoglightItemHostGroupCache> ToHostGroupCache(this List<FoglightItemHostGroup> itemList)
        {
            if (itemList.IsNull()) return null;

            return itemList.Select(s => s.ToHostGroupCache()).ToList();
        }

        public static FoglightItemHostGroupCache ToHostGroupCache(this FoglightItemHostGroup item)
        {
            if (item.IsNull())
            {
                return new FoglightItemHostGroupCache();
            }

            return new FoglightItemHostGroupCache
            {
                Id = item.Id,
                Name = item.Name,
                Type = item.Type,
                HostId = item.HostId,
                Host = item.Host,
                HostType = item.HostType,
                DetailId = item.DetailId,
                DetailName = item.DetailName,
                DetailType = item.DetailType,
                Groups = item.Groups,
                VirtualCenter = item.VirtualCenter //21'0111 add VirtualCenter Info 
            };
        }

        public static List<FoglightItemHostGroup> ToHostGroup(this List<FoglightItemHostGroupCache> itemList)
        {
            if (itemList.IsNull()) return null;

            return itemList.Select(s => s.ToHostGroup()).ToList();
        }

        public static FoglightItemHostGroup ToHostGroup(this FoglightItemHostGroupCache item)
        {
            if (item.IsNull())
            {
                return new FoglightItemHostGroup();
            }

            return new FoglightItemHostGroup
            {
                Id = item.Id,
                Name = item.Name,
                Type = item.Type,
                HostId = item.HostId,
                Host = item.Host,
                HostType = item.HostType,
                DetailId = item.DetailId,
                DetailName = item.DetailName,
                DetailType = item.DetailType,
                Groups = item.Groups,
                VirtualCenter = item.VirtualCenter //21'0111 add VirtualCenter Info 
            };
        }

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
                    //20'12.28 if empty fill current detail.
                    hostGroup.DetailId = currentHostGroup.DetailId;
                    hostGroup.DetailName = currentHostGroup.DetailName;
                    hostGroup.DetailType = currentHostGroup.DetailType;
                    if (hostGroup.Groups.Count > 0)
                    {
                    }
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
                //20'1226
                //var services = hd["properties"].GetJToken("services");
                var services = thisHost?.SelectToken("$..services") ?? new JArray();


                foreach (var s in services)
                {
                    hostGroup.AddGroup(s.ToString());
                }

                //20'1228
                var virtualCenter = thisHost?.SelectToken("$..virtualCenter");
                if (virtualCenter.IsNotNull())
                {
                    if (virtualCenter.Type == JTokenType.String)
                    {
                        virtualCenter = currentObj.GetValueByUniqueId(virtualCenter);
                    }

                    if (virtualCenter.Type == JTokenType.Object)
                    {
                        var vcName = virtualCenter.GetJToken("name")?.ToString();
                        hostGroup.VirtualCenter = vcName; //21'0111 add VirtualCenter Info 

                        if (vcName.IsNotEmpty())
                        {
                            hostGroup.AddGroup($"VirtualCenter_{vcName}");
                        }
                    }

                    if (virtualCenter.Type == JTokenType.Array)
                    {
                        foreach (var v in virtualCenter)
                        {
                            var thisVc = v;
                            if (virtualCenter.Type == JTokenType.String)
                            {
                                thisVc = currentObj.GetValueByUniqueId(v);
                            }

                            var vcName = thisVc.GetJToken("name")?.ToString();
                            hostGroup.VirtualCenter = vcName; //21'0111 add VirtualCenter Info 
                            if (vcName.IsNotEmpty())
                            {
                                hostGroup.AddGroup($"VirtualCenter_{vcName}");
                            }
                        }
                    }
                }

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
                            hostGroup.DetailType =
                                hd.GetJToken("links").GetJToken("_link_to_type_")?.ToString().Replace("/type/", "") ??
                                "NA";

                            //20'12 26 get from services?"VirtualCenter_192.168.1.96",
                            //    "properties": {
                            //        "detail": [
                            //            {
                            //            "uniqueId": "ec7ab110-eb59-4c6e-a681-dd455bfe6fa2",
                            //        "name": "Oracle_11g_186_LM_7410",
                            //        "properties": {
                            //                "services": [
                            //                    "VMware",
                            //                "VirtualCenter_192.168.1.96",
                            //                "Datacenter_DSLab"
                            //            ]
                            //        },
                            //        "links": {
                            //                "_link_to_type_": "/type/ChargebackDeletedHost",
                            //            "_link_to_self_": "/topology/ec7ab110-eb59-4c6e-a681-dd455bfe6fa2"
                            //        }
                            //        }
                            //]
                        }
                    }
                    else
                    {
                        hostGroup.DetailId = thisDetail.GetJToken("uniqueId").ToString();
                        hostGroup.DetailName = thisDetail.GetJToken("name").ToString();
                        hostGroup.DetailType = thisDetail.GetJToken("links").GetJToken("_link_to_type_")?.ToString()
                                                   .Replace("/type/", "") ?? "NA";
                    }
                }
                else
                {
                    //20'12.28 if empty
                    if (hostGroup.DetailId.IsEmpty())
                    {
                        hostGroup.DetailId = hostGroup.HostId;
                        hostGroup.DetailName = hostGroup.Host;
                        hostGroup.DetailType = hostGroup.HostType;
                    }
                }
            }
            catch (Exception e)
            {
                //21'0104
                opStatus.AddTrace("ParseHostGroup: Error", true);
                opStatus.AddTrace(currentObj, true);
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
            this FoglightHelper foglightHelper,
            bool forceUpdate = false
        )
        {
            var opStatus = new OperationStatus();
            if (forceUpdate)
            {
                opStatus.AddTrace("ForceUpdate Clear Memory cache");
                _foglightGroup.Clear();
            }

            opStatus.Data = GetFoglightGroups();
            if (!forceUpdate && opStatus.Data.IsNotNull())
            {
                opStatus.AddTrace("Return from Memory cache");
                return opStatus;
            }

            try
            {
                //20.10.10
                var catchPath = string.Empty;
                if (foglightHelper.saveToCache)
                {
                    catchPath = Path.Combine(foglightHelper._cacheFolder, "FoglightGroup.json");
                    try
                    {
                        if (File.Exists(catchPath) &&
                            File.GetLastWriteTime(catchPath) > DateTime.Now.AddHours(-foglightHelper._cacheHour)
                        )
                        {
                            if (!forceUpdate)
                            {
                                //21'01-11
                                var cacheData =
                                    catchPath.ReadJsonFile<Dictionary<string, FoglightItemHostGroupCache>>();

                                foreach (var d in cacheData)
                                {
                                    _foglightGroup.AddOrUpdate(
                                        d.Key,
                                        d.Value.ToHostGroup(),
                                        (k, oldVal) => d.Value.ToHostGroup());
                                }

                                opStatus.Data = GetFoglightGroups();
                                Console.WriteLine($"GetHostGroup: return from cache file: {catchPath}");
                                return opStatus;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        //21'0104
                        opStatus.AddTrace("GetHostGroup Error", true);
                        opStatus.AddTrace(e, true);
                    }
                }

                var query = new Dictionary<string, object>();
                var path = "/type/FSMCategory/instances";
                //20.10.10
                query.Add("includePropertyPatterns", "applicationComponents,detail"); //,alarm.*,desc,shortDesc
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


                foreach (var g in data.Where(w =>
                    w["name"].ToString().Match("Dashboard") || w["name"].ToString().Match("VirtualCenter_")))
                {
                    var groupName = g["name"].ToString();
                    //var desc = g.SelectToken("$..desc")?.ToString() ?? "";
                    //var shortDesc = g.SelectToken("$..shortDesc")?.ToString() ?? "";
                    var applications = g.SelectToken("$..applicationComponents") ?? new JArray();

                    foreach (var app in applications)
                    {
                        try
                        {
                            var currentGroup = app.ParseHostGroup(ref opStatus, false);
                            currentGroup.AddGroup(groupName);
                            currentGroup.Id = currentGroup.HostId;

                            _foglightGroup.AddOrUpdate(
                                currentGroup.HostId,
                                currentGroup,
                                (k, oldVal) => currentGroup);
                        }
                        catch (Exception e)
                        {
                            //21'0104
                            opStatus.AddTrace("applications convert error", true);
                            opStatus.AddTrace(e, true);
                            opStatus.AddTrace(app, true);
                        }
                    }
                }
                //20'12.28 get from host
                /*
                 * host
                 *{
                        "uniqueId": "e48c1be7-0a2d-4446-9126-9b6cbce9f894",
                        "name": "oracle_11g_186_lm_9572",
                        "properties": {
                            "detail": [
                                {
                                    "uniqueId": "bacb8745-e119-479f-b5d1-bb952e868966",
                                    "name": "Oracle_11g_186_LM_9572",
                                    "properties": {
                                        "services": [
                                            "VMware",
                                            "VirtualCenter_192.168.1.96",
                                            "Datacenter_DSLab"
                                        ]
                                    },
                                    "links": {
                                        "_link_to_type_": "/type/ChargebackDeletedHost",
                                        "_link_to_self_": "/topology/bacb8745-e119-479f-b5d1-bb952e868966"
                                    }
                                }
                            ]
                        },
                        "links": {
                            "_link_to_type_": "/type/Host",
                            "_link_to_self_": "/topology/e48c1be7-0a2d-4446-9126-9b6cbce9f894"
                        }
                    },
               */
                //query = new Dictionary<string, object>();
                //path = "/type/Host/instances";
                ////20.10.10
                //query.Add("includePropertyPatterns", "controllingDomainRoot,detail,services,applicationComponents,parentService,virtualCenter"); //,alarm.*,desc,shortDesc
                //query.Add("excludePropertyPatterns", ".*");

                //query.Add("maxDepth", 3);
                //query.Add("maxObjectCount", 50000);
                //query.Add("showLinks", true);
                //opStatus.AddTrace($"Path: {path}");
                //opStatus.AddTrace(query);

                //request = foglightHelper.RestHelper.Get(path, null, query);

                //if (!request.Status)
                //{
                //    request.AddTrace(opStatus.TraceLog);
                //    return request;
                //}

                //opStatus.AddTrace(request.TraceLog);

                //data = ((JObject)request.Data)["data"] ?? new JArray();


                //foreach (var g in data)
                //{
                //    var groupName = g["name"].ToString();
                //    //if (!groupName.Match("smaclient1"))
                //    //{
                //    //    continue;
                //    //}
                //    //var desc = g.SelectToken("$..desc")?.ToString() ?? "";
                //    //var shortDesc = g.SelectToken("$..shortDesc")?.ToString() ?? "";
                //    //var applications = g.SelectToken("$..applicationComponents") ?? new JArray();

                //    //foreach (var app in applications)
                //    //{
                //    try
                //    {
                //        var currentGroup = g.ParseHostGroup(ref opStatus, false);
                //        currentGroup.AddGroup(groupName);
                //        currentGroup.Id = currentGroup.HostId;

                //        _foglightGroup.AddOrUpdate(
                //            currentGroup.HostId,
                //            currentGroup,
                //            (k, oldVal) => currentGroup);
                //    }
                //    catch (Exception e)
                //    {
                //        opStatus.AddTrace("host convert error");
                //        opStatus.AddTrace($"{e.Message}");
                //        opStatus.AddTrace($"a: {g}");
                //    }
                //    //}
                //}
                //get VMWChildService as Group
                query = new Dictionary<string, object>();
                path = "/type/VMWChildService/instances";
                //20.10.10
                query.Add("includePropertyPatterns", "applicationComponents,detail"); //,alarm.*,desc,shortDesc
                query.Add("excludePropertyPatterns", ".*");

                query.Add("maxDepth", 2);
                query.Add("maxObjectCount", 50000);
                query.Add("showLinks", true);
                opStatus.AddTrace($"Path: {path}");
                opStatus.AddTrace(query);

                request = foglightHelper.RestHelper.Get(path, null, query);

                if (!request.Status)
                {
                    request.AddTrace(opStatus.TraceLog);
                    return request;
                }

                opStatus.AddTrace(request.TraceLog);

                data = ((JObject) request.Data)["data"] ?? new JArray();


                foreach (var g in data.Where(w => w["name"].ToString().Match("VirtualCenter_|Dashboard")))
                {
                    var groupName = g["name"].ToString();
                    //var desc = g.SelectToken("$..desc")?.ToString() ?? "";
                    //var shortDesc = g.SelectToken("$..shortDesc")?.ToString() ?? "";
                    var applications = g.SelectToken("$..applicationComponents") ?? new JArray();

                    foreach (var app in applications)
                    {
                        try
                        {
                            var currentGroup = app.ParseHostGroup(ref opStatus, false);
                            currentGroup.AddGroup(groupName);
                            currentGroup.Id = currentGroup.HostId;

                            _foglightGroup.AddOrUpdate(
                                currentGroup.HostId,
                                currentGroup,
                                (k, oldVal) => currentGroup);
                        }
                        catch (Exception e)
                        {
                            //21'0104
                            opStatus.AddTrace("applications convert error", true);
                            opStatus.AddTrace(e, true);
                            opStatus.AddTrace(app, true);
                        }
                    }
                }

                //20'12.28 get VC as Group
                //{{serverURL}}/{{apiPath}}/topology/75739736-6707-49e0-8c5c-10ee281b1a49?maxDepth=2
                //get VMWVirtualCenter as Group Collection 
                query = new Dictionary<string, object>();
                path = "/type/VMWVirtualCenter/instances";
                //20.10.10
                query.Add("includePropertyPatterns",
                    ".*Collection,virtualMachines,datacenters,datastores,vApps,esxServers,resourcePools"); //,alarm.*,desc,shortDesc
                query.Add("excludePropertyPatterns", ".*");

                query.Add("maxDepth", 2);
                query.Add("maxObjectCount", 50000);
                query.Add("showLinks", true);
                opStatus.AddTrace($"Path: {path}");
                opStatus.AddTrace(query);

                request = foglightHelper.RestHelper.Get(path, null, query);

                if (!request.Status)
                {
                    request.AddTrace(opStatus.TraceLog);
                    return request;
                }

                opStatus.AddTrace(request.TraceLog);

                data = ((JObject) request.Data)["data"] ?? new JArray();


                foreach (var g in data)
                {
                    var vcName = g["name"].ToString();
                    var groupName = $"VirtualCenter_{vcName}";
                    //var desc = g.SelectToken("$..desc")?.ToString() ?? "";
                    //var shortDesc = g.SelectToken("$..shortDesc")?.ToString() ?? "";

                    var virtualMachines = g.SelectToken("$..virtualMachines") ?? new JArray();

                    foreach (var app in virtualMachines)
                    {
                        try
                        {
                            var currentGroup = app.ParseHostGroup(ref opStatus, false);
                            currentGroup.AddGroup(groupName);
                            currentGroup.Id = currentGroup.HostId;
                            currentGroup.VirtualCenter = vcName; //21'0111 add VirtualCenter

                            _foglightGroup.AddOrUpdate(
                                currentGroup.HostId,
                                currentGroup,
                                (k, oldVal) => currentGroup);
                        }
                        catch (Exception e)
                        {
                            //21'0104
                            opStatus.AddTrace("virtuamMachines convert error", true);
                            opStatus.AddTrace(e, true);
                            opStatus.AddTrace(app, true);
                        }
                    }

                    var datacenters = g.SelectToken("$..datacenters") ?? new JArray();

                    foreach (var app in datacenters)
                    {
                        try
                        {
                            var currentGroup = app.ParseHostGroup(ref opStatus, false);
                            currentGroup.AddGroup(groupName);
                            currentGroup.Id = currentGroup.HostId;
                            currentGroup.VirtualCenter = vcName; //21'0111 add VirtualCenter

                            _foglightGroup.AddOrUpdate(
                                currentGroup.HostId,
                                currentGroup,
                                (k, oldVal) => currentGroup);
                        }
                        catch (Exception e)
                        {
                            //21'0104
                            opStatus.AddTrace("datacenter convert error", true);
                            opStatus.AddTrace(e, true);
                            opStatus.AddTrace(app, true);
                        }
                    }

                    var datastores = g.SelectToken("$..datastores") ?? new JArray();

                    foreach (var app in datastores)
                    {
                        try
                        {
                            var currentGroup = app.ParseHostGroup(ref opStatus, false);
                            currentGroup.AddGroup(groupName);
                            currentGroup.Id = currentGroup.HostId;
                            currentGroup.VirtualCenter = vcName; //21'0111 add VirtualCenter

                            _foglightGroup.AddOrUpdate(
                                currentGroup.HostId,
                                currentGroup,
                                (k, oldVal) => currentGroup);
                        }
                        catch (Exception e)
                        {
                            //21'0104
                            opStatus.AddTrace("datastores convert error", true);
                            opStatus.AddTrace(e, true);
                            opStatus.AddTrace(app, true);
                        }
                    }

                    var esxServers = g.SelectToken("$..esxServers") ?? new JArray();

                    foreach (var app in esxServers)
                    {
                        try
                        {
                            var currentGroup = app.ParseHostGroup(ref opStatus, false);
                            currentGroup.AddGroup(groupName);
                            currentGroup.Id = currentGroup.HostId;
                            currentGroup.VirtualCenter = vcName; //21'0111 add VirtualCenter

                            _foglightGroup.AddOrUpdate(
                                currentGroup.HostId,
                                currentGroup,
                                (k, oldVal) => currentGroup);
                        }
                        catch (Exception e)
                        {
                            opStatus.AddTrace("esxServer convert error", true);
                            opStatus.AddTrace(e, true);
                            opStatus.AddTrace(app, true);
                        }
                    }
                }


                opStatus.Data = GetFoglightGroups();
                try
                {
                    if (foglightHelper.saveToCache && catchPath.IsNotEmpty())
                    {
                        //20.10.10
                        //21'01-11
                        var groupCache = GetFoglightGroupsCache();
                        if (groupCache.IsNotNull())
                        {
                            var updateCache = groupCache.WriteJsonFile(catchPath);
                            if (!updateCache.Status)
                            {
                                Console.WriteLine($"GetGroup: {catchPath} save error");
                                Console.WriteLine(opStatus.Message);
                            }
                        }
                        else
                        {
                            Console.WriteLine("GetGroup: no Data return from GetFoglightGroups() ??");
                        }
                    }
                }
                catch (Exception e)
                {
                    //21'0104
                    opStatus.AddTrace($"GetGroup save cache to {catchPath} Error", true);
                    opStatus.AddTrace(e, true);
                }

                return opStatus;
            }
            catch (Exception e)
            {
                //21'0104
                opStatus.AddTrace("GetGroup Error", true);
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

        //21'0111
        private static Dictionary<string, FoglightItemHostGroupCache> GetFoglightGroupsCache()
        {
            if (_foglightGroup.Count == 0)
            {
                return null;
            }

            //https://stackoverflow.com/questions/4330702/how-can-i-convert-a-concurrentdictionary-to-a-dictionary
            //21'01-11 remove deleted item
            var groupdata = _foglightGroup
                .Where(w => !(w.Value.DetailType.Match("Deleted") || w.Value.Type.Match("Deleted")))
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value.ToHostGroupCache(),
                    StringComparer.Ordinal);
            return groupdata;
        }
    }
}