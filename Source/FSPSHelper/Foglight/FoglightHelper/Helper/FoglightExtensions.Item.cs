using System;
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
        public static OperationStatus GetTopologybyIds(
            this FoglightHelper foglightHelper,
            List<string> ids,
            object setting = null
        )
        {
            if (ids == null || !ids.Any())
            {
                return OperationStatus.CreateFromException("GetTopologybyIds ids is null",
                    new NullReferenceException("NO ids defined."));
            }

            if (setting == null)
            {
                setting = new
                {
                    IncludePropertyPatterns = "controllingDomainRoot",
                    excludePropertyPatterns = ".*"
                };
            }

            var thisSetting = setting.ToJObject();

            var forceUpdate = thisSetting.GetJToken("forceUpdate")?.ToObject<bool>() ?? false;
            //21'0118 cannot get ~190 too may ids get 404 error
            var maxid = Convert.ToInt32(thisSetting.GetJToken("maxid")?.ToString() ?? "100");

            var opStatus = new OperationStatus();
            opStatus.AddTrace(setting);

            var newIds = new List<string>();

            var allItemList = new List<FoglightItemHostGroup>();
            //check id already in GetHostGroup?
            // 20.10.11
            var cachePath = Path.Combine(foglightHelper._cacheFolder, "topologyIds.json");
            var cacheTopologyIds = new List<FoglightItemHostGroup>();

            if (File.Exists(cachePath) && foglightHelper.saveToCache)
            {
                //21'0104
                //if (File.GetLastWriteTime(cachePath) > DateTime.Now.AddHours(- foglightHelper._cacheHour))
                //{
                if (!forceUpdate)
                {
                    cacheTopologyIds = cachePath.ReadJsonFile<List<FoglightItemHostGroup>>();
                }

                //}
            }

            //20.10.11
            //var getHostGroup = foglightHelper.GetHostGroup();
            var requestIds = ids.Distinct().ToList();
            foreach (var id in requestIds)
            {
                var cacheIds = cacheTopologyIds.Where(w => w.Id.Match(id));
                if (cacheIds.Any())
                {
                    allItemList.AddRange(cacheIds.ToList());
                    continue;
                }

                if (_foglightGroup.TryGetValue(id, out var currentHostGroup))
                {
                    allItemList.Add(currentHostGroup);
                    continue;
                }

                newIds.Add(id);
            }

            if (!newIds.Any())
            {
                //21'0118
                opStatus.AddTrace($"All Ids From cache {cachePath}");
                opStatus.Data = allItemList;
                return opStatus;
            }

            try
            {
                var query = new Dictionary<string, object>();

                var maxDepth = thisSetting.GetJToken("maxDepth")?.ToString() ?? "2";
                var maxObjectCount = thisSetting.GetJToken("maxObjectCount")?.ToString() ?? "50000";
                var showLink = thisSetting.GetJToken("showLink")?.ToObject<bool>() ?? true;
                var hostProperty = thisSetting.GetJToken("host")?.ToString() ?? "controllingDomainRoot";
                var includeProperty = thisSetting.GetJToken("include")?.ToString();
                var excludeProperty = thisSetting.GetJToken("exclude")?.ToString();

                var path = "/topology/topologyIds";
                query.Add("maxDepth", maxDepth);
                query.Add("maxObjectCount", maxObjectCount);
                query.Add("showLinks", showLink);


                //ids.Distinct()
                //        .ToList()
                //        .ForEach(i => query.Add("Id",i));

                if (includeProperty.IsNotEmpty())
                {
                    //20.10.10  ,alarm.*
                    query.Add("includePropertyPatterns", $"detail,{hostProperty},{includeProperty},virtualCenter");
                }
                else
                {
                    //20.10.10 ,alarm.*
                    //20.12.31 + virtualCenter as Group
                    query.Add("includePropertyPatterns", $"{hostProperty},controllingDomainRoot,detail,virtualCenter");
                }

                if (excludeProperty.IsNotEmpty())
                {
                    query.Add("excludePropertyPatterns", excludeProperty);
                }
                else
                {
                    query.Add("excludePropertyPatterns", ".*");
                }

                if (thisSetting.GetJToken("showLocal").IsNotNull())
                {
                    query.Add("showTopologyTypeLocalProperties", true);
                }

                var data = new JArray();
                //query["Id"] = "";
                //21'0115
                for (var i = 0; i < newIds.Count; i = i + maxid)
                {
                    var searchids = newIds.Skip(i).Take(maxid).ToList();
                    // Do something with 100 or remaining items
                    var searchid = searchids.JoinFormat("&", "Id={0}");

                    query.Add("Id", searchids);


                    var request = foglightHelper.RestHelper.Get(path, null, query);

                    if (!request.Status)
                    {
                        opStatus.AddTrace("cannot get ids info: {}", true);
                        opStatus.AddTrace($"GetTopologybyIds Path: {path}?{searchid}", true);
                        opStatus.AddTrace(request.Data, true);
                        opStatus.AddTrace(request.TraceLog, true);
                        //21' 0118
                        query.Remove("Id");
                        continue;
                    }


                    try
                    {
                        var thisArray = ((JObject) request.Data)["data"] ?? new JArray();
                        foreach (var item in thisArray)
                        {
                            data.Add(item);
                        }

                        opStatus.AddTrace($"GetTopologybyIds Path: {path}?{searchid}");
                        opStatus.AddTrace(request.TraceLog);
                        query.Remove("Id");
                    }
                    catch (Exception e)
                    {
                        opStatus.AddTrace($"GetTopologybyIds: {searchids.Count} Error", true);

                        opStatus.AddTrace($"GetTopologybyIds Path: {path}?{searchid}", true);
                        opStatus.AddTrace(request.TraceLog, true);
                        opStatus.AddTrace("GetTopologybyIds: request.Data \n =============================");
                        opStatus.AddTrace(request.Data, true); // searchids.ToList().Join(','), true);
                        opStatus.AddTrace("=============================");

                        opStatus.AddTrace(e, true);
                    }
                }


                opStatus.AddTrace(
                    $"GetTopologybyIds: All Ids: {requestIds.Count} request Ids: {newIds.Count} vs return object: {data.Count()}",
                    true);
                //var updateHostGroup = foglightHelper.GetHostGroup();

                foreach (var d in data)
                {
                    try
                    {
                        var thisItem = new FoglightItemHostGroup();
                        var thisd = d;

                        if (d.Type == JTokenType.String)
                        {
                            thisd = d.GetValueByUniqueId(d);
                            if (thisd.IsNull())
                            {
                                //21'0226 get from current data
                                try
                                {
                                    thisd = data.GetValueByUniqueId(d);
                                    if (thisd.IsNull())
                                    {
                                        opStatus.AddTrace($"GetTopologybyIds: cannot get {d}");
                                        if (_foglightGroup.TryGetValue(d.ToString(), out var currentHostGroup))
                                        {
                                            //already have this Group
                                            allItemList.Add(currentHostGroup);
                                            //return currentHostGroup.DeepCopy(); 
                                        }

                                        continue;
                                    }
                                }
                                catch (Exception e)
                                {
                                    opStatus.AddTrace($"GetTopologybyIds: cannot get {d}",true);
                                    opStatus.AddTrace(e,true);
                                    continue;
                                }
                            }
                        }

                        //20.10.05
                        var hostId = thisd["properties"]?.GetJToken(hostProperty);
                        if (hostId.IsNotNull())
                        {
                            thisItem.CopyPropertiesFrom(hostId.ParseHostGroup(ref opStatus));
                        }
                        else
                        {
                            //opStatus.AddTrace($"{thisd}no host?");
                            //opStatus.AddTrace(thisd);
                            thisItem = thisd.ParseHostGroup(ref opStatus);
                        }

                        thisItem.Id = thisd.GetJToken("uniqueId")?.ToString();
                        thisItem.Name = thisd.GetJToken("name")?.ToString();

                        thisItem.Type = thisd["links"].GetJToken("_link_to_type_")?.ToString().Replace("/type/", "") ??
                                        "NA";


                        //_foglightGroup.AddOrUpdate(
                        //    thisItem.Id,
                        //    thisItem,
                        //    (k, oldVal) => thisItem);

                        allItemList.Add(thisItem);
                    }
                    catch (Exception e)
                    {
                        //21'0104
                        opStatus.AddTrace("cannot convert data", true);
                        opStatus.AddTrace(d, true);
                        opStatus.AddTrace(e, true);
                    }
                }

                if (foglightHelper.saveToCache)
                {
                    //20.10.10
                    try
                    {
                        //var memoryGroup = GetFoglightGroups();
                        if (allItemList.Any())
                        {
                            allItemList.WriteJsonFile(cachePath);
                            //21'0104
                            Console.WriteLine(
                                $"GetTopologybyIds: save #{allItemList.Count} (All:{requestIds.Count} newIds: {newIds.Count}) to {cachePath}");
                        }
                        else
                        {
                            Console.WriteLine($"GetTopologybyIds: allItemList{allItemList.Count} no data?");
                        }
                    }
                    catch (Exception e)
                    {
                        //21'0104
                        opStatus.AddTrace($"GetTopologybyIds save cache to {cachePath} Error", true);
                        opStatus.AddTrace(e, true);
                    }
                }

                opStatus.Data = allItemList;
            }
            catch (Exception e)
            {
                opStatus.AddTrace("GetTopologybyIds Exception", true);
                opStatus.Exception(e);
            }

            return opStatus;
        }


        public static OperationStatus GetItemData(
            this FoglightHelper foglightHelper,
            object setting
        )
        {
            if (setting == null)
            {
                return OperationStatus.CreateFromException("setting is null", new NullReferenceException());
            }

            var opStatus = new OperationStatus();
            opStatus.AddTrace(setting);
            try
            {
                var thisSetting = setting.ToJObject();

                var type = thisSetting.GetJToken("type")?.ToString(); //.SelectToken($"$..type")?.ToString();

                if (type.IsEmpty())
                {
                    opStatus.Exception(new NullReferenceException());
                    opStatus.Message = "type is not define";
                    return opStatus;
                }

                //20.10.11
                var forceUpdate = thisSetting.GetJToken("forceUpdate")?.ToObject<bool>() ?? false;

                var query = new Dictionary<string, object>();

                var maxDepth = thisSetting.GetJToken("maxDepth")?.ToString() ?? "3";
                var maxObjectCount = thisSetting.GetJToken("maxObjectCount")?.ToString() ?? "50000";
                var showLink = thisSetting.GetJToken("showLink")?.ToObject<bool>() ?? true;
                var hostProperty = thisSetting.GetJToken("host")?.ToString() ?? "controllingDomainRoot";
                var includeProperty = thisSetting.GetJToken("include")?.ToString();
                var excludeProperty = thisSetting.GetJToken("exclude")?.ToString();
                //20.10.10
                var cacheFolder = thisSetting.GetJToken("cacheFolder")?.ToString();
                var thisCachePath = string.Empty;
                if (cacheFolder.IsNotEmpty())
                {
                    foglightHelper.SetCacheFolder(cacheFolder);
                }

                if (foglightHelper.saveToCache)
                {
                    thisCachePath = Path.Combine(foglightHelper._cacheFolder, $"{type}.json");
                    try
                    {
                        //20.10.11
                        if (File.Exists(thisCachePath)
                            && File.GetLastWriteTime(thisCachePath) > DateTime.Now.AddHours(-
                                foglightHelper._cacheHour))
                        {
                            if (!forceUpdate)
                            {
                                var cacheData = thisCachePath.ReadJsonFile<List<FoglightItemHostGroup>>();
                                if (cacheData.Any())
                                {
                                    //21'0119 add cache to memory for current session use.
                                    foreach (var thisItem in cacheData)
                                    {
                                        _foglightGroup.AddOrUpdate(
                                            thisItem.Id,
                                            thisItem,
                                            (k, oldVal) => thisItem);
                                    }

                                    Console.WriteLine(
                                        $"GetItemData: {type} Return From Cache {cacheData.Count} @{thisCachePath}");
                                    //21'0111 
                                    opStatus.Data = cacheData.Where(w =>
                                        !(w.DetailType.Match("Deleted") || w.Type.Match("Deleted"))).ToList();
                                    return opStatus;
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        //21'0104
                        opStatus.AddTrace($"GetItemData: Get From cache file [{thisCachePath}] Error", true);
                        opStatus.AddTrace(e, true);
                    }
                }


                var path = $"/type/{type}/instances";
                query.Add("maxDepth", maxDepth);
                query.Add("maxObjectCount", maxObjectCount);
                query.Add("showLinks", showLink);

                if (includeProperty.IsNotEmpty())
                {
                    //20.10.10 ,alarm.*

                    query.Add("includePropertyPatterns",
                        $"detail,services,{hostProperty},{includeProperty},virtualCenter");
                }
                else
                {
                    //20.10.10
                    //20'12.31 virtualCenter as Group
                    query.Add("includePropertyPatterns",
                        $"{hostProperty},controllingDomainRoot,detail,services,virtualCenter"); //,alarm.*
                }

                if (excludeProperty.IsNotEmpty())
                {
                    query.Add("excludePropertyPatterns", excludeProperty);
                }
                else
                {
                    query.Add("excludePropertyPatterns", ".*");
                }

                if (thisSetting.GetJToken("showLocal").IsNotNull())
                {
                    query.Add("showTopologyTypeLocalProperties", true);
                }

                opStatus.AddTrace($"Path: {path}");
                opStatus.AddTrace(query);

                var request = foglightHelper.RestHelper.Get(path, null, query);

                if (!request.Status)
                {
                    request.AddTrace(opStatus.TraceLog);
                    return request;
                }

                if (thisSetting.GetJToken("getRaw").IsNotNull())
                {
                    request.AddTrace(opStatus.TraceLog);
                    return request;
                }

                opStatus.AddTrace(request.TraceLog);
                var data = ((JObject) request.Data)["data"] ?? new JArray();
                var updateHostGroup = foglightHelper.GetHostGroup();
                var allItemList = new List<FoglightItemHostGroup>();

                foreach (var d in data)
                {
                    try
                    {
                        var thisItem = new FoglightItemHostGroup();
                        var thisd = d;

                        if (d.Type == JTokenType.String)
                        {
                            thisd = d.GetValueByUniqueId(d);
                        }

                        var hostId = thisd["properties"].GetJToken(hostProperty);
                        if (hostId.IsNotNull())
                        {
                            thisItem.CopyPropertiesFrom(hostId.ParseHostGroup(ref opStatus));
                        }
                        else
                        {
                            opStatus.AddTrace("no host?");
                            opStatus.AddTrace(thisd);
                            thisItem = thisd.ParseHostGroup(ref opStatus);
                        }

                        thisItem.Id = thisd.GetJToken("uniqueId")?.ToString();
                        thisItem.Name = thisd.GetJToken("name")?.ToString();

                        thisItem.Type = thisd["links"].GetJToken("_link_to_type_")?.ToString().Replace("/type/", "") ??
                                        "NA";

                        //21'0119 add for alarm use
                        _foglightGroup.AddOrUpdate(
                            thisItem.Id,
                            thisItem,
                            (k, oldVal) => thisItem);

                        allItemList.Add(thisItem);
                    }
                    catch (Exception e)
                    {
                        //21'0104
                        opStatus.AddTrace("cannot convert data", true);
                        opStatus.AddTrace(d, true);
                        opStatus.AddTrace(e, true);
                    }
                }

                if (foglightHelper.saveToCache && thisCachePath.IsNotEmpty())
                {
                    var cached = allItemList.WriteJsonFile(thisCachePath);
                    if (cached.Status)
                    {
                        Console.WriteLine($"GetItemData: save #{allItemList.Count} to {thisCachePath}");
                    }
                    else
                    {
                        Console.WriteLine($"GetItemData: save to {thisCachePath} Error");
                        Console.WriteLine(cached.Message);
                        Console.WriteLine(cached.TraceLog);
                    }
                }

                //21'01-11
                opStatus.Data = allItemList.Where(w => !(w.DetailType.Match("Deleted") || w.Type.Match("Deleted")))
                    .ToList();
            }
            catch (Exception e)
            {
                //21'0104
                opStatus.AddTrace("GetItemData Error", true);
                opStatus.Exception(e);
            }

            return opStatus;
        }
    }
}