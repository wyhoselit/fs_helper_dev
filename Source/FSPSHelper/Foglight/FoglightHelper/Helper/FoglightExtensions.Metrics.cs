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
        public static OperationStatus GetMetricData(
            this FoglightHelper foglightHelper,
            object setting)
        {
            if (setting == null)
            {
                return OperationStatus.CreateFromException("setting is null", new NullReferenceException("setting"));
            }

            var opStatus = new OperationStatus();
            opStatus.AddTrace(setting);
            try
            {
                var thisSetting = setting.ToJObject();
                var metric = thisSetting.GetJToken("metric")?.ToString().Trim();

                if (metric.IsEmpty())
                {
                    opStatus.Exception(new NullReferenceException("metric is empty"));
                    opStatus.Message = "metric is empty";
                    return opStatus;
                }

                //get all item values
                var requestItem = foglightHelper.GetItemData(setting);
                if (!requestItem.Status)
                {
                    requestItem.AddTrace(opStatus.TraceLog);
                    return requestItem;
                }
                //https://support.quest.com/technical-documents/foglight/5.9.7/rest-api-reference-guide/4#428426

                var allItems = (List<FoglightItemHostGroup>) requestItem.Data;

                var maxDepth = thisSetting.GetJToken("maxDepth")?.ToString() ?? "2";
                var maxObjectCount = thisSetting.GetJToken("maxObjectCount")?.ToString() ?? "50000";
                var showLink = thisSetting.GetJToken("showLink").IsNotNull();
                var timeRangeHour = thisSetting.GetJToken("timeRangeHour")?.ToObject<int>() ?? 24;

                var path = "/topology/batchQuery";
                var bodyQuery = new FoglightQueryFilter();

                bodyQuery.startTime = DateTime.Now.AddHours(-timeRangeHour).DateTimeToUnixTimeMilliseconds();

                var allIds = allItems.Select(s => s.Id).ToList();
                foreach (var m in metric.Split(";"))
                {
                    var include = new FoglightInclude
                    {
                        ids = allIds,
                        observationName = m.Trim() //20.10.06
                    };
                    bodyQuery.includes.Add(include);
                }

                /*
                 *
                 
          $path = "/api/v1/topology/batchQuery"
          $body = @{
            includes = @(
              @{
                ids = (GetArrayFromQuery -d $topologyData.Id )
                observationName = $metric
              }

            )
            startTime = [DateTimeOffset]::Now.AddHours(-1*$timeRangeHour).ToUnixTimeMilliseconds()
            endTime = [DateTimeOffset]::Now.AddHours(10).ToUnixTimeMilliseconds()
            granularity = 0
            numberOfValue= 1
            retrievalType =  "AGGREGATE_AND_LAST"

          }
                 */
                var jsonBody = bodyQuery.ToJson();

                opStatus.AddTrace(bodyQuery);
                var requestMetric = foglightHelper.RestHelper.Post(path, null, null, bodyQuery.ToJson());
                if (!requestMetric.Status)
                {
                    requestMetric.AddTrace(opStatus.TraceLog);
                    return requestMetric;
                }

                opStatus.AddTrace(requestMetric.TraceLog);
                var data = ((JObject) requestMetric.Data)["data"] ?? new JArray();
                //LAST_N => lastNValues
                var lastNValues = ((JObject) requestMetric.Data)["data"]["lastNValues"] ?? null;

                //AGGREGATE => aggregateValues
                //RAW => 
                /*        "rawValues": {
            "a4f644dd-5d92-42e6-acc5-76a56f000bd9:utilization": {
                "observedValueEntities": [*/
                //var rawValues = ((JObject)requestMetric.Data)["data"]["rawValues"] ?? new JArray();
                //AGGREGATE_AND_LAST
                /*
                        "aggregateValues": {
            "97df2b6a-8f18-4139-b61b-c0f127566aa4:utilization": 
                 "lastValues": {
            "97df2b6a-8f18-4139-b61b-c0f127566aa4:utilization": {*/

                var formula = thisSetting.GetJToken("formula")?.ToString();

                var aggregateValues = ((JObject) requestMetric.Data)["data"]["aggregateValues"] ?? null;

                var lastValues = ((JObject) requestMetric.Data)["data"]["lastValues"] ?? null;
                var metricList = new List<FoglightMetricData>();
                foreach (var item in allItems)
                {
                    var thisVal = new FoglightMetricData(item);

                    foreach (var m in metric.Split(";"))
                    {
                        var thiskey = $"{item.Id}:{m}";
                        thisVal.Metric = m;
                        try
                        {
                            if (aggregateValues.IsNotNull())
                            {
                                thisVal.AggregateValues = aggregateValues.GetJToken(thiskey).ToMetricValue(formula);
                            }

                            if (lastValues.IsNotNull())
                            {
                                thisVal.LastValues = lastValues.GetJToken(thiskey).ToMetricValue(formula);
                            }

                            if (lastNValues.IsNotNull() && lastNValues.Any())
                            {
                                thisVal.LastNValues = lastNValues.GetJToken(thiskey)["observedValueEntities"]
                                    .Select(s => s.ToMetricValue(formula)).ToList();
                            }

                            metricList.Add(thisVal);
                        }
                        catch (Exception e)
                        {
                            //21'0104
                            opStatus.AddTrace($"get {thiskey} error", true);
                            opStatus.AddTrace(e, true);
                        }
                    }

                    //todo: last, RAW
                }

                opStatus.Data = metricList;
            }
            catch (Exception e)
            {
                //21'0104
                opStatus.Exception(e);
                opStatus.AddTrace("GetMetricData Exception", true);
            }

            return opStatus;
        }

        public static MetricValue ToMetricValue(this JToken j, string formula = null)
        {
            if (j.IsNull() || j.Type != JTokenType.Object) return null;

            /*{
                "startTime": 1600934103448,
                "endTime": 1601019604056,
                "periodStart": 1600934103448,
                "periodEnd": 1601019604056,
                "sampledPeriod": 85785000,
                "value": {
                    "count": 4275,
                    "sum": 13449.349999999999,
                    "min": 0.0,
                    "max": 51.99,
                    "avg": 3.1460467836257306,
                    "sumSquares": 117775.5965,
                    "stdDev": 4.201456505753822
                }
            }*/
            try
            {
                //20 10 04
                return new MetricValue
                {
                    StartTimeRaw = j.SelectToken("$.startTime").ToObject<double>(),
                    EndTimeRaw = j.SelectToken("$.endTime").ToObject<double>(),
                    PeriodStartRaw = j.SelectToken("$.periodStart").ToObject<double>(),
                    PeriodEndRaw = j.SelectToken("$.periodEnd").ToObject<double>(),
                    SampledPeriodRaw = j.SelectToken("$.sampledPeriod").ToObject<double>(),
                    Count = j.SelectToken("$.value.count").ToObject<double>(),
                    Formula = formula,
                    SumRaw = j.SelectToken("$.value.sum").ToObject<double>(),
                    MinRaw = j.SelectToken("$.value.min").ToObject<double>(),
                    MaxRaw = j.SelectToken("$.value.max").ToObject<double>(),
                    AvgRaw = j.SelectToken("$.value.avg").ToObject<double>(),
                    SumSquaresRaw = j.SelectToken("$.value.sumSquares").ToObject<double>(),
                    StdDevRaw = j.SelectToken("$.value.stdDev").ToObject<double>()
                };
            }
            catch
            {
                return new MetricValue();
            }
        }
    }
}