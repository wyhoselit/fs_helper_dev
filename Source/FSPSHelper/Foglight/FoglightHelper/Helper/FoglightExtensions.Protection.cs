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
        public static OperationStatus GetCurrentTask(
            this FoglightHelper foglightHelper,
            object setting = null
        )
        {
            //20 09 29
            var opStatus = new OperationStatus();
            opStatus.AddTrace(setting);

            try
            {
                var thisSetting = setting.ToJObject();
                var timeRangeHour = thisSetting?.GetValue("timeRangeHour")?.ToObject<double>() ?? 24.0;
                var failedOnly = thisSetting?.GetValue("failedOnly")?.ToObject<bool>() ?? true;
                var rrTypeQuery = new
                {
                    Type = "RRCore",
                    Host = "host",
                    //getRaw = true
                };
                var rrType = foglightHelper.GetItemData(rrTypeQuery);
                if (!rrType.Status)
                {
                    rrType.AddTrace(opStatus.TraceLog);
                    return rrType;
                }
                //20 10 01
                //var rrData = ((JObject) rrType.Data)["data"] ?? new JArray();
                var rrData = rrType.Data as List<FoglightItemHostGroup> ?? new List<FoglightItemHostGroup>();

                var taskList = new List<FoglightTaskData>();

                foreach (var rr in rrData)
                {
                    //var id = rr.GetJToken("uniqueId").ToString();
                    //var name = rr.GetJToken("name").ToString();
                    var path = $"/topology/{rr.Id}/jobs/latest?maxObjectCount=10000&maxDepth=2";
                    var request = foglightHelper.RestHelper.Get(path);
                    if (!request.Status)
                    {
                        request.AddTrace(opStatus.TraceLog);
                        return request;
                    }

                    opStatus.AddTrace(request.TraceLog);
                    try
                    {
                        var data = ((JObject)request.Data)["data"]["properties"]["value"] ?? new JArray();
                        opStatus.AddTrace($"GetCurrentTask: Return #{data.Count()}");

                        var taskData = data.Where(s => s["properties"]["endTime"].ToObject<DateTime>() >
                                                       DateTime.Now.AddHours(-1 * timeRangeHour))
                            .ToList();

                        opStatus.AddTrace($"GetCurrentTask: #{taskData.Count} < {DateTime.Now.AddHours(-1*timeRangeHour)}");
                        if (failedOnly)
                        {
                            taskData = taskData.Where(w => w["properties"]["status"].ToString() == "Failed")
                                .ToList();
                            opStatus.AddTrace($"GetCurrentTask: #failed {taskData.Count}  {failedOnly}");
                        }

                        foreach (var t in taskData)
                        {
                            try
                            {
                                var d = t["properties"];
                                //20 10 01
                                var thisTask = new FoglightTaskData(rr)
                                {
                                    //Id = id,
                                    //Name = name,
                                    //HostId = id,
                                    //Host = name,
                                    //DetailName = name,
                                    StartTime = d.GetJToken("startTime")?.ToObject<DateTime>()??new DateTime(),
                                    EndTime = d.GetJToken("endTime")?.ToObject<DateTime>() ?? new DateTime(),
                                    Summary = d.GetJToken("summary")?.ToString() ?? string.Empty,
                                    JobType = d.GetJToken("jobType")?.ToString() ?? string.Empty,
                                    Status = d.GetJToken("status")?.ToString() ?? string.Empty,
                                    WorkUnit = d.GetJToken("workUnit")?.ToString() ?? string.Empty,
                                    SearchBeginTime = d.GetJToken("searchBeginTime")?.ToObject<DateTime>()?? new DateTime(),
                                    SearchEndTime = d.GetJToken("searchEndTime")?.ToObject<DateTime>()?? new DateTime(),
                                    TotalWork = d.GetJToken("totalWork")?.ToObject<double>()?? 0,
                                    ElapsedTime = d.GetJToken("elapsedTime")?.ToObject<double>()??0
                                };
                                taskList.Add(thisTask);
                            }
                            catch (Exception e)
                            {

                                opStatus.AddTrace($"GetCurrentTask: Convert task Error");
                                opStatus.AddTrace(t);
                                opStatus.AddTrace(e);
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        opStatus.AddTrace($"GetCurrentTask: Convert {rr.Name} task Error");
                        opStatus.AddTrace(e);
                    }

                   
                }

                opStatus.Data = taskList;

            }
            catch (Exception e)
            {
                opStatus.AddTrace($"GetCurrentTask: Error");
                opStatus.Exception(e);
            }


            return opStatus;
        }
    }
}