using System;
using System.Collections.Generic;
using System.Linq;
using FoglightHelper.Model;
using FSPSHelper;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using Newtonsoft.Json.Linq;
using RestSharp;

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

                return OperationStatus.CreateFromException("GetTopologybyIds ids is null", new NullReferenceException("NO ids defined."));
            }
            if (setting == null)
            {
                setting = new
                {
                    IncludePropertyPatterns = "controllingDomainRoot",
                    excludePropertyPatterns = ".*",
                };
            }
            var opStatus = new OperationStatus();
            opStatus.AddTrace(setting);
            try
            {
                var thisSetting = setting.ToJObject();

                var query = new Dictionary<string, object>();

                var maxDepth = thisSetting.GetJToken("maxDepth")?.ToString() ?? "2";
                var maxObjectCount = thisSetting.GetJToken("maxObjectCount")?.ToString() ?? "50000";
                var showLink = thisSetting.GetJToken("showLink")?.ToObject<bool>() ?? true;
                var hostProperty = thisSetting.GetJToken("host")?.ToString() ?? "controllingDomainRoot";
                var includeProperty = thisSetting.GetJToken("include")?.ToString();
                var excludeProperty = thisSetting.GetJToken("exclude")?.ToString();

                var path = $"/topology/topologyIds";
                query.Add("maxDepth", maxDepth);
                query.Add("maxObjectCount", maxObjectCount);
                query.Add("showLinks", showLink);
                query.Add("Id", ids);

                //ids.Distinct()
                //        .ToList()
                //        .ForEach(i => query.Add("Id",i));

                if (includeProperty.IsNotEmpty())
                {
                    query.Add("includePropertyPatterns", $"detail,alarm.*,{hostProperty},{includeProperty}");
                }
                else
                {
                    query.Add("includePropertyPatterns", $"{hostProperty},controllingDomainRoot,detail,alarm.*");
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

                opStatus.AddTrace($"GetTopologybyIds Path: {path}");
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
                var data = ((JObject)request.Data)["data"] ?? new JArray();
                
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


                        
                        allItemList.Add(thisItem);
                    }
                    catch (Exception e)
                    {
                        opStatus.AddTrace("cannot convert data");
                        opStatus.AddTrace(d);
                    }
                }


                opStatus.Data = allItemList;
            }
            catch (Exception e)
            {
                opStatus.AddTrace("GetTopologybyIds Exception");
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

                var query = new Dictionary<string, object>();

                var maxDepth = thisSetting.GetJToken("maxDepth")?.ToString() ?? "2";
                var maxObjectCount = thisSetting.GetJToken("maxObjectCount")?.ToString() ?? "50000";
                var showLink = thisSetting.GetJToken("showLink")?.ToObject<bool>() ?? true;
                var hostProperty = thisSetting.GetJToken("host")?.ToString() ?? "controllingDomainRoot";
                var includeProperty = thisSetting.GetJToken("include")?.ToString();
                var excludeProperty = thisSetting.GetJToken("exclude")?.ToString();
                var path = $"/type/{type}/instances";
                query.Add("maxDepth", maxDepth);
                query.Add("maxObjectCount", maxObjectCount);
                query.Add("showLinks", showLink);

                if (includeProperty.IsNotEmpty())
                {
                    query.Add("includePropertyPatterns", $"detail,alarm.*,{hostProperty},{includeProperty}");
                }
                else
                {
                    query.Add("includePropertyPatterns", $"{hostProperty},controllingDomainRoot,detail,alarm.*");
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


                        allItemList.Add(thisItem);
                    }
                    catch (Exception e)
                    {
                        opStatus.AddTrace("cannot convert data");
                        opStatus.AddTrace(d);
                        opStatus.AddTrace(e);
                    }
                }

                opStatus.Data = allItemList;
            }
            catch (Exception e)
            {
                opStatus.AddTrace("GetItemData Error");
                opStatus.Exception(e);
            }

            return opStatus;
        }
    }
}