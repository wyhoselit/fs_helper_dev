using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using FsDashboard.Model.ViewModel;
using log4net;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace FsWeb.Status.Engine
{

    #region

    #endregion

    public partial class WebAppHelper
    {
        private static ICache _cacheData;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly int _maxParallel = Convert.ToInt32(Math.Ceiling((Environment.ProcessorCount*0.75)*1.0));
        private string _baseUrl;
        private TimeSpan _cacheTime;

        public WebAppHelper(string baseUrl)
            : this(baseUrl, 60)
        {
        }

        public WebAppHelper(string baseUrl, int cacheInSec)
            : this(
                baseUrl, cacheInSec,
                new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache"))
        {
        }

        public WebAppHelper(string baseUrl, int cacheInSec, ICache memCache)
        {
            _baseUrl = baseUrl;
            _cacheTime = TimeSpan.FromSeconds(cacheInSec);
            _cacheData = memCache;
        }

        public bool IsUseCachedData { get; set; } = false;
        //[JsonIgnore]
        //public ConcurrentDictionary<string, OperationStatus> FsWebCacheData { get; set; }

        [JsonIgnore]
        public bool CanConnect
        {
            get
            {
                try
                {
                    if (_baseUrl.IsEmpty() || _baseUrl == "http://" || _baseUrl == "https://")
                    {
                        return false;
                    }
                    Logger.Debug($"CanConnect: {_baseUrl}");
                    return _baseUrl.GetAsyncOperationStatus().Result.Status;
                }
                catch (Exception exp)
                {
                    Logger.Error("CanConnect Error", exp);
                    return false;
                }
            }
        }

        public bool ForceUpdate { get; set; } = false;

        public TimeSpan CacheTime
        {
            get { return _cacheTime; }
            set { SetPropertyField("CacheTime", ref _cacheTime, value); }
        }

        public string BaseUrl
        {
            get { return _baseUrl; }
            set { SetPropertyField("BaseUrl", ref _baseUrl, value); }
        }

        public OperationStatus GetServerData(string id)
        {
            var statusUrl = new StatusUrlFormat(_baseUrl, id.Trim());

            //return
            //    _cacheData.GetOrSet(
            //        () =>
            //        {
            Logger.DebugFormat("GetServerData {0} Memory Cache Until: {1} ",
                statusUrl.GetRequestId(),
                DateTime.Now.Add(_cacheTime)
                );
            return statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()).Result;
            //},
            //            "GetServerData:" + statusUrl.GetRequestId(),
            //            _cacheTime);
        }

        public OperationStatus GetJsonData(string id)
        {
            if (id.IsEmpty())
            {
                Logger.Warn("GetData: id is not define. ");
                return new OperationStatus {Status = false, Data = null};
            }
            var statusUrl = new StatusUrlFormat(_baseUrl, id.Trim());

            try
            {
                var updateTimer = DateRange.StartFrom(DateTime.Now);
                var result = new OperationStatus();
                if (IsUseCachedData)
                {
                    result = _cacheData
                        .GetRuntimeData<OperationStatus>(statusUrl.GetRequestId());
                }
                else
                {
                    result =
                        _cacheData.GetOrUpdateRuntimeData(
                            () => { return statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()).Result; },
                            statusUrl.GetRequestId());
                }
                //var result = _cacheData.GetCacheData(
                //   () => statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()).Result,
                //   statusUrl.GetRequestId(),
                //   traceLog: true
                //   );
                //var result = _cacheData.GetCacheDataAsync(
                //    () => { return Task.Run(() => new OperationStatus() ); },
                //    statusUrl.GetRequestId(),
                //    traceLog:true
                //    );
                //AsyncHelper.RunSync(() => statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()));
                updateTimer.End = DateTime.Now;
                if (result == null)
                {
                    result = new OperationStatus {Status = false, Message = "Memory Runtime Data return null."};
                }
                if (result.Status)
                {
                    Logger.Debug(
                        $"GetData: {statusUrl.GetRequestId()} Complete (result? {result.Status}) @ {updateTimer}");
                }
                else
                {
                    Logger.Info(
                        $"GetData: {statusUrl.GetRequestId()} Complete Status false.( {result.Message}) @ {updateTimer}");
                }

                //var result = statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()).Result;
                //Logger.Error($"GetData: result: {result.ToJson()}");
                //no value.
                if (result == null || !result.Status || result.Data.IsNull())
                    // || result.Data.ToString().IsEmpty())
                {
                    if (result.IsNotNull()) result.Status = false;
                    Logger.WarnFormat("GetData: id {0} result: no data return {1}",
                        id,
                        result.ToJsonNullIgnore());
                    return OperationStatus.CreateFromException($"No Data Return: {result.ToJsonNullIgnore()}",
                        new NullReferenceException());
                }
                var urlData = result.Data
                    .ToString();

                var getValue = new OperationStatus {Status = true};
                var returnData = new StatusDataItem {TimeStamp = DateTime.Now};

                var allValue = new List<string>();
                object[,] resultArray = null;
                //object[] result1DArray = null;
                if (statusUrl.GetProperty().Any())
                {
                    var resultDic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                    if (urlData.StartsWith("["))
                    {
                        urlData = "{'$': " + urlData + "}";
                    }
                    var dataObject = urlData.FromJson<object>();
                    resultDic = dataObject.ParseObjectProperties();

                    foreach (var valueKey in statusUrl.GetProperty().Split(","))
                    {
                        //Logger.Error($"GetData: statusUrl.GetProperty(): <{valueKey}>");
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
                                //thisVal = $"[{thisVal}]";
                                //resultArray = thisVal.FromJson<List<object>>()
                                //    .To2DArray(statusUrl.GetFields());
                                //;
                                allValue.Add(thisVal);
                            }
                            //allValue.Add(thisVal);
                        }
                        else
                        {
                            //getValue.Status = false;
                            //fill empty array;
                            resultArray = new object[0, 0];
                            Logger.WarnFormat("GetData: result.Data: {0}", result.Data);
                            Logger.WarnFormat("GetData: {0}: key:{1} not Found\n{2}",
                                statusUrl.GetRequestId(),
                                valueKey,
                                result.Data);
                        }
                    }
                }
                else
                {
                    if (urlData.StartsWith("["))
                    {
                        resultArray = urlData.FromJson<List<object>>()
                            .To2DArray(statusUrl.GetFields());
                    }
                    if (urlData.StartsWith("{"))
                    {
                        //allValue.Add(urlData);
                        resultArray = $"[{urlData}]".FromJson<List<object>>()
                            .To2DArray(statusUrl.GetFields());
                    }
                }


                returnData.Value = allValue.JoinFormat(" ", "");
                if (resultArray.IsNotNull()) returnData.Value = resultArray;
                //if (result1DArray.IsNotNull()) returnData.Value = result1DArray;


                getValue.Data = returnData;
                updateTimer.End = DateTime.Now;
                Logger.Debug($"GetData: {id} Completed - {updateTimer}");
                return getValue;
            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("Request: Url:{0}(id: {1})", statusUrl.ToJson(), id);
                Logger.Error("GetData Error.", exp);
                return OperationStatus.CreateFromException("GetData Error.", exp);
                ;
                //return new OperationStatus {Status = false, Data = null};
            }
        }

        public OperationStatus GetStatusData(string id)
        {
            if (id.IsEmpty())
            {
                Logger.Warn("GetData: id is not define. ");
                return new OperationStatus {Status = false, Data = null};
            }
            var statusUrl = new StatusUrlFormat(_baseUrl, id.Trim());

            try
            {
                var updateTimer = DateRange.StartFrom(DateTime.Now);
                var result = new OperationStatus();
                if (IsUseCachedData)
                {
                    result = _cacheData
                        .GetRuntimeData<OperationStatus>(statusUrl.GetRequestId());
                }
                else
                {
                    result =
                        _cacheData.GetOrUpdateRuntimeData(
                            () => { return statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()).Result; },
                            statusUrl.GetRequestId());
                }
                //var result = _cacheData.GetCacheData(
                //   () => statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()).Result,
                //   statusUrl.GetRequestId(),
                //   traceLog: true
                //   );
                //var result = _cacheData.GetCacheDataAsync(
                //    () => { return Task.Run(() => new OperationStatus() ); },
                //    statusUrl.GetRequestId(),
                //    traceLog:true
                //    );
                //AsyncHelper.RunSync(() => statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()));
                updateTimer.End = DateTime.Now;
                if (result == null)
                {
                    result = new OperationStatus {Status = false, Message = "Memory Runtime Data return null."};
                }
                if (result.Status)
                {
                    Logger.Debug(
                        $"GetData: {statusUrl.GetRequestId()} Complete (result? {result.Status}) @ {updateTimer}");
                }
                else
                {
                    Logger.Info(
                        $"GetData: {statusUrl.GetRequestId()} Complete Status false.( {result.Message}) @ {updateTimer}");
                }

                //var result = statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()).Result;
                //Logger.Error($"GetData: result: {result.ToJson()}");
                //no value.
                if (result == null || !result.Status || result.Data.IsNull())
                    // || result.Data.ToString().IsEmpty())
                {
                    if (result.IsNotNull()) result.Status = false;
                    Logger.WarnFormat("GetData: id {0} result: no data return {1}",
                        id,
                        result.ToJsonNullIgnore());
                    return OperationStatus.CreateFromException($"No Data Return: {result.ToJsonNullIgnore()}",
                        new NullReferenceException());
                }
                var dataItem = result.Data
                    .ToString()
                    //.ToUtf8()
                    //.ToDefaultToUtf8()
                    //.ToUtf8ToDefault()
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

                var allValue = new List<string>();
                object[,] resultArray = null;
                object[] result1DArray = null;
                if (statusUrl.GetProperty().Any())
                {
                    foreach (var valueKey in statusUrl.GetProperty().Split(","))
                    {
                        var resultDic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                        if (dataItem.Value.ToJson().StartsWith("["))
                        {
                            var dataObject = "{'$': " + dataItem.Value.ToJson() + "}".FromJson<object>();
                            resultDic = dataObject.ParseObjectProperties();
                        }
                        else
                        {
                            resultDic = dataItem.Value.ParseObjectProperties();
                        }


                        //Logger.Error($"GetData: statusUrl.GetProperty(): <{valueKey}>");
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
                                    .To2DArray(statusUrl.GetFields());
                                ;
                            }
                            allValue.Add(thisVal);
                        }
                        else
                        {
                            //getValue.Status = false;
                            //fill empty array;
                            resultArray = new object[0, 0];
                            Logger.WarnFormat("GetData: result.Data: {0}", result.Data);
                            Logger.WarnFormat("GetData: {0}: key:{1} not Found\n{2}",
                                statusUrl.GetRequestId(),
                                valueKey,
                                result.Data);
                        }
                    }
                }
                else
                {
                    if (dataItem.Value.ToJson().StartsWith("["))
                    {
                        resultArray = dataItem.Value.ToJson().FromJson<List<object>>()
                            .To2DArray(statusUrl.GetFields());
                    }
                    if (dataItem.Value.ToJson().StartsWith("{"))
                    {
                        //allValue.Add(dataItem.Value.ToJson());
                        resultArray = $"[{dataItem.Value.ToJson()}]".FromJson<List<object>>()
                            .To2DArray(statusUrl.GetFields());
                    }
                }
                var returnData = new StatusDataItem {TimeStamp = dataItem.TimeStamp};
                returnData.Value = allValue.JoinFormat(" ", "");
                if (resultArray.IsNotNull()) returnData.Value = resultArray;
                //if (result1DArray.IsNotNull()) returnData.Value = result1DArray;


                getValue.Data = returnData;
                updateTimer.End = DateTime.Now;
                Logger.Debug($"GetData: {id} Completed - {updateTimer}");
                return getValue;
            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("Request: Url:{0}(id: {1})", statusUrl.ToJson(), id);
                Logger.Error("GetData Error.", exp);
                return OperationStatus.CreateFromException("GetData Error.", exp);
                ;
                //return new OperationStatus {Status = false, Data = null};
            }
        }

        public OperationStatus GetDataMemoryCache(string id)
        {
            if (id.IsEmpty())
            {
                Logger.Warn("GetData: id is not define. ");
                return new OperationStatus {Status = false, Data = null};
            }
            var statusUrl = new StatusUrlFormat(_baseUrl, id.Trim());

            var data = _cacheData.GetOrSet(
                () =>
                {
                    try
                    {
                        var result = GetServerData(id);
                        //var result = statusUrl.GetUrl().GetAsyncOperationStatus(statusUrl.GetQuery()).Result;
                        //Logger.Error($"GetData: result: {result.ToJson()}");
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
                        var dataItem = result.Data.ToString().FromJson<StatusDataItem>();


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
                            //Logger.Error($"GetData: statusUrl.GetProperty(): <{valueKey}>");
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
                                    result1DArray = thisVal.To1DArray();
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
                "status.data:" + id,
                _cacheTime);

            if (data.IsNull())
            {
                return OperationStatus.CreateFromException("No Data Return.", new NullReferenceException());
            }
            return data;
        }

        public static string GetWebUrlFromRegistry()
        {
            try
            {
                var regHelper = new RegistryHelper();
                var configFile = string.Empty;
                var configFolder = string.Empty;
                var webapiurl = "http://localhost:55555";

                var regStatus = regHelper.RegistryRead(Registry.LocalMachine, @"SOFTWARE\FsWebApp", "ConfigFile");
                if (regStatus.Status)
                {
                    configFile = regStatus.OperationID as string;
                }

                regStatus = regHelper.RegistryRead(Registry.LocalMachine, @"SOFTWARE\FsWebApp", "ConfigFolder");
                if (regStatus.Status)
                {
                    configFolder = regStatus.OperationID as string;
                }
                if (configFile.IsEmpty() || configFolder.IsEmpty())
                {
                    return webapiurl;
                }

                var configPath = Path.Combine(configFolder, configFile);
                if (!File.Exists(configPath))
                {
                    return webapiurl;
                }

                var config = configPath.ReadJsonFile<WebAppConfig>();
                if (config.IsNotNull())
                {
                    return "http://{0}:{1}".FormatString(config.Host, config.Port);
                }

                return webapiurl;
            }
            catch (Exception exp)
            {
                Logger.Error("Read Registry Error", exp);
                return "";
            }
        }

        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (field == null || !field.Equals(newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}