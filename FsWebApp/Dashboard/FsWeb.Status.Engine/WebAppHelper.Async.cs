using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Status.Engine
{
    public partial class WebAppHelper
    {
        public async Task<OperationStatus> GetServerDataAsync(string id, CancellationToken ct)
        {
            var statusUrl = new StatusUrlFormat(_baseUrl, id.Trim());
            //try
            //{
            //    Logger.DebugFormat("GetServerDataAsync {0} Memory Cache Until: {1} ",
            //        statusUrl.GetRequestId(),
            //        DateTime.Now.Add(_cacheTime)
            //        );
            //    var result = await statusUrl.GetUrl().GetAsyncOperationStatus(ct, statusUrl.GetQuery());
            //    ct.ThrowIfCancellationRequested();
            //    return result;
            //}
            //catch (Exception ex)
            //{
            //    Logger.Error("GetServerDataAsync: Error", ex);
            //    return null;
            //}
            return await
                _cacheData.GetAsync(
                    async () =>
                    {
                        try
                        {
                            Logger.DebugFormat("GetServerDataAsync {0} Memory Cache Until: {1} ",
                                statusUrl.GetRequestId(),
                                DateTime.Now.Add(_cacheTime)
                                );
                            var result =
                                await
                                    statusUrl.GetUrl().GetAsyncOperationStatus(ct, statusUrl.GetQuery(), timeoutSec: 60);
                            //ct.ThrowIfCancellationRequested();
                            return result;
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("GetServerDataAsync: Error", ex);
                            return null;
                        }
                    },
                    "GetServerData" + statusUrl.GetRequestId(),
                    _cacheTime
                    , ct
                    //,traceLog: true
                    );
        }

        public async Task<OperationStatus> GetDataAsync(string id, CancellationToken ct)
        {
            if (id.IsEmpty())
            {
                Logger.Warn("GetData: id is not define. ");
                return new OperationStatus {Status = false, Data = null};
            }
            var statusUrl = new StatusUrlFormat(_baseUrl, id.Trim());

            var data = await _cacheData.GetAsync(
                async () =>
                {
                    try
                    {
                        var result = await GetServerDataAsync(id, ct);
                        //ct.ThrowIfCancellationRequested();
                        //no value.
                        if (result == null || !result.Status || result.Data.IsNull())
                            // || result.Data.ToString().IsEmpty())
                        {
                            if (result.IsNotNull()) result.Status = false;
                            Logger.WarnFormat("GetData: id {0} result: no data return {1}",
                                id,
                                result.ToJsonNullIgnore());
                            return result;
                        }
                        var dataItem = result.Data
                                        .ToString()
                                        //.ToUtf8()
                                        //.ToDefaultToUtf8()
                                        .FromJson<StatusDataItem>();


                        //get RequestValue
                        if (dataItem.IsNull() || dataItem.Value.IsNull() || dataItem.Value.ToString().IsEmpty())
                        {
                            Logger.WarnFormat("GetData: id:{0} result.Data: {1}\n dataItem.Value:{2}",
                                id,
                                result.Data,
                                dataItem.ToJson());
                            result.Status = false;
                            return result;
                        }

                        var getValue = new OperationStatus {Status = true};

                        if (statusUrl.GetProperty().IsEmpty())
                        {
                            //need to convert to array??
                            //if (thisVal.StartsWith("["))
                            //{
                            //    resultArray = thisVal.FromJson<List<object>>()
                            //        .To2DArray(statusUrl.GetFields());
                            //}
                            //if (thisVal.StartsWith("{"))
                            //{
                            //    result1DArray = thisVal.To1DArray();
                            //}

                            getValue.Data = dataItem;
                            return getValue;
                        }


                        var resultDic = dataItem.Value.ParseObjectProperties();
                        var allValue = new List<string>();
                        object[,] resultArray = null;
                        object[] result1DArray = null;


                        foreach (var valueKey in statusUrl.GetProperty().Split(","))
                        {
                            if (resultDic.ContainsKey(valueKey))
                            {
                                //getValue.Status = true;
                                var thisVal = resultDic[valueKey];
                                if (thisVal.StartsWith("["))
                                {
                                    resultArray = thisVal.FromJson<List<object>>()
                                        .To2DArray(statusUrl.GetFields());
                                }
                                if (thisVal.StartsWith("{"))
                                {
                                    thisVal = $"[{thisVal}]";
                                    resultArray = thisVal.FromJson<List<object>>()
                                        .To2DArray(statusUrl.GetFields()); ;
                                }
                                allValue.Add(thisVal);
                            }
                            else
                            {
                                getValue.Status = false;
                                Logger.WarnFormat("GetData: result.Data: {0}", result.Data);

                                Logger.WarnFormat("GetData: {0}: key:{1} not Found\n{2}",
                                    statusUrl.GetRequestId(),
                                    valueKey,
                                    result.Data);
                            }
                        }
                        var returnData = new StatusDataItem {TimeStamp = dataItem.TimeStamp};
                        returnData.Value = allValue.JoinFormat(" ", "");
                        if (resultArray.IsNotNull()) returnData.Value = resultArray;
                        if (result1DArray.IsNotNull()) returnData.Value = result1DArray;


                        getValue.Data = returnData;

                        return getValue;
                    }
                    catch (Exception exp)
                    {
                        Logger.ErrorFormat("Request: Url:{0}(id: {1})", statusUrl.ToJson(), id);
                        Logger.Error("GetData Error.", exp);

                        return new OperationStatus {Status = false, Data = null};
                    }
                },
                "status.data:" + statusUrl.GetUriId(),
                _cacheTime,
                ct
                //,traceLog:true
                );
            //ct.ThrowIfCancellationRequested();
            if (data.IsNull())
            {
                return OperationStatus.CreateFromException("No Data Return.", new NullReferenceException());
            }
            return data;
            //return OperationStatus.CreateFromException("No Data Return.", new NullReferenceException());
        }
    }
}