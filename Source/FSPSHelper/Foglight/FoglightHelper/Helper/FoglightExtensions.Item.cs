using System;
using System.Collections.Generic;
using FoglightHelper.Model;
using FSPSHelper;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using Newtonsoft.Json.Linq;

namespace FoglightHelper
{
    public static partial class FoglightExtensions
    {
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

                var maxDepth = thisSetting.GetJObject("maxDepth")?.ToString() ?? "2";
                var maxObjectCount = thisSetting.GetJObject("maxObjectCount")?.ToString() ?? "50000";
                var showLink = thisSetting.GetJObject("showLink")?.ToObject<bool>() ?? true;
                var hostProperty = thisSetting.GetJObject("host")?.ToString() ?? "controllingDomainRoot";
                var includeProperty = thisSetting.GetJObject("include")?.ToString();
                var excludeProperty = thisSetting.GetJObject("exclude")?.ToString();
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

                if (thisSetting.GetJObject("showLocal").IsNotNull())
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

                if (thisSetting.GetJObject("getRaw").IsNotNull())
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
                            
                            
                            thisItem = hostId.ParseHostGroup(ref opStatus);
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
                        if (thisItem.Type == "NA")
                        {

                        }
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
                opStatus.AddTrace("GetItemData Error");
                opStatus.Exception(e);
            }

            return opStatus;
        }
    }
}