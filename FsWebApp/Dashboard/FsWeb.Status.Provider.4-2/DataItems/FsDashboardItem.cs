using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Status.Engine;
using log4net;
using Status.DataConnector.Common;

namespace FsWeb.Status.Provider.DataItems
{

    #region

    #endregion

    public class FsDashboardItem : DataItem
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly WebAppHelper _webAppHelper;

        /// <summary>
        ///     The last time the value was changed
        /// </summary>
        private DateTime _lastWriteTime = DateTime.MinValue;

        public FsDashboardItem(ref WebAppHelper webAppHelper, string displayName, string id)
            : base(displayName, id)
        {
            _webAppHelper = webAppHelper;
            Quality = 0;
        }

        public FsDashboardItem(ref WebAppHelper webAppHelper, string id)
        {
            _webAppHelper = webAppHelper;
            DisplayName = id.Split("?")[0].GetFileName(); // id.Split('/')[1];
            Id = id;
            Quality = 0;
        }
        
        /// <summary>
        ///     The desired update rate for this item
        /// </summary>
        internal int UpdateRate { get; set; }

        internal bool IsUpdating { get; private set; }

        internal bool TimeElapsed
        {
            get
            {
                var now = DateTime.Now;
                var updateTimeSpan = TimeSpan.FromMilliseconds(UpdateRate); // new TimeSpan(0, 0, 0, 0, UpdateRate);
                var deltaT = now - _lastWriteTime;

                if (deltaT > updateTimeSpan)
                {
                    _lastWriteTime = now;
                    return true;
                }
                return false;
            }
        }

        //async Task<bool>
        public bool UpdateData()
        {
            // todo: update from scriptions.
            if (IsUpdating)
            {
                Logger.Debug($"UpdateData: {Id} is alreadly updating. passed.");
                return false;
            }
            try
            {
                IsUpdating = true;
                //if (!_webAppHelper.CanConnect)
                //{
                //    return false;
                //}
                var isModified = false;

                var callUpdateTime = DateTime.Now;

                //Logger.Debug($"UpdateData: {Id} call _webAppHelper.GetData: Start");
                var updateTimer = DateRange.StartFrom(callUpdateTime);
                var opData = _webAppHelper.GetData(Id);
                updateTimer.End = DateTime.Now;

                Logger.Debug($"UpdateData: {Id} call _webAppHelper.GetData: Return @ {updateTimer}");

                if (opData == null || !opData.Status)
                {
                    Logger.Warn($"UpdateData: cannot get [{Id}] : return {opData.ToJsonNullIgnore()}");
                    return isModified;
                }
                //Logger.Debug("check this:" + this.ToJson());
                //:{"displayName":"sdata","value":"327 D+","id":"/sdata/performance/topNPerfAnalysisView/PerformanceView_8.ModificationTimeDisplay?title=CPU Usage&serviceName=CpuLoaded&unit=%&replace=:PROCESSOR.*","quality":0,"timeStamp":"2015-04-14T07:38:51Z","hasInitialValue":false,"guaranteedDelivery":false,"itemType":null,"hasInitialSubscriptionChange":false,"status":0,"mappingId":101}
                var dataItem = new StatusDataItem();
                try
                {
                    dataItem = opData.Data as StatusDataItem;
                    if (dataItem.IsNull())
                    {
                        Logger.Warn($"UpdateData: [{Id}] - No dataItem :{opData.ToJsonNullIgnore()}");
                        return isModified;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error($"UpdateData: [{Id}] - Get Data Error: {opData.ToJsonNullIgnore()}", exp);
                }

                if (_webAppHelper.ForceUpdate)
                {
                    Value = dataItem?.Value;
                    TimeStamp = callUpdateTime;
                    Logger.Debug(
                        $"UpdateData: Value Always Update for [{Id}]: ({Value.ToJsonNullIgnore().TruncStringWithLast(50, 10)})"
                        );

                    return true;
                }

                var dataItemJson = dataItem?.Value.ToJsonNullIgnore();
                //var currentJson = Value.ToJsonNullIgnore();
                //currentJson.HashSha1() != dataItemJson.HashSha1()
                if (TimeStamp != dataItem?.TimeStamp || !Value.ToJsonNullIgnore().FastCompare(dataItemJson, true))
                {
                    //Logger.Debug(currentJson.HashSha1() + " vs " + dataItemJson.HashSha1());
                    isModified = true;
                }

                if (isModified)
                {
                    Logger.Debug(
                        $"UpdateData: Value Update for [{Id}]:{dataItem?.TimeStamp.ToString("dd-HH:mm")}({dataItemJson.TruncStringWithLast(50, 10)})");
                }


                Value = dataItem?.Value;
                TimeStamp = dataItem?.TimeStamp ?? callUpdateTime;

                return isModified;
            }
            catch (Exception exp)
            {
                Logger.Error($"UpdateData: [{Id}] Error FsWebProvider : {_webAppHelper.ToJson()}", exp);
            }
            finally
            {
                IsUpdating = false;
                //Logger.Debug($"UpdateData: [{Id}]: reset update:{IsUpdating}");
            }
            return false;
        }

        //async Task<bool>
        public async Task<bool> UpdateDataAsync()
        {
            try
            {
                //if (!_webAppHelper.CanConnect)
                //{
                //    return false;
                //}

                var isModified = false;
                var opData = new OperationStatus {Status = false};
                //LoaderExceptions error???
                //opData = await _webAppHelper.GetDataAsync(Id,new CancellationToken());
                //opData = await _webAppHelper.GetDataAsync(Id, ct);
                // opData = await Task.Run(() =>
                //{
                //    return _webAppHelper.GetData(Id);
                //});
                if (opData == null || !opData.Status)
                {
                    Logger.WarnFormat("UpdateDataAsync: cannot get {0}: return {1}",
                        Id,
                        opData.ToJsonNullIgnore());
                    return isModified;
                }
                //Logger.Debug("check this:" + this.ToJson());
                //:{"displayName":"sdata","value":"327 D+","id":"/sdata/performance/topNPerfAnalysisView/PerformanceView_8.ModificationTimeDisplay?title=CPU Usage&serviceName=CpuLoaded&unit=%&replace=:PROCESSOR.*","quality":0,"timeStamp":"2015-04-14T07:38:51Z","hasInitialValue":false,"guaranteedDelivery":false,"itemType":null,"hasInitialSubscriptionChange":false,"status":0,"mappingId":101}
                var dataItem = new StatusDataItem();
                try
                {
                    dataItem = opData.Data as StatusDataItem;
                    if (dataItem.IsNull())
                    {
                        Logger.WarnFormat("UpdateDataAsync: No dataItem :{0}", opData.ToJsonNullIgnore());
                        return isModified;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("UpdateDataAsync: Get Data Error".Add(opData.ToJsonNullIgnore()), exp);
                }

                if (_webAppHelper.ForceUpdate)
                {
                    Value = dataItem?.Value;
                    TimeStamp = DateTime.Now;
                    Logger.DebugFormat("UpdateDataAsync: Value Always Update: {0}({1})", Id,
                        Value.ToJsonNullIgnore().TruncStringWithLast(100, 30));

                    return true;
                }

                var dataItemJson = dataItem?.Value.ToJsonNullIgnore();
                //var currentJson = Value.ToJsonNullIgnore();
                //currentJson.HashSha1() != dataItemJson.HashSha1()
                if (TimeStamp != dataItem?.TimeStamp || !Value.ToJsonNullIgnore().FastCompare(dataItemJson, true))
                {
                    //Logger.Debug(currentJson.HashSha1() + " vs " + dataItemJson.HashSha1());
                    isModified = true;
                }

                if (isModified)
                {
                    //Logger.Debug($"Alway Update: {_webAppHelper.ForceUpdate}");
                    Logger.DebugFormat("UpdateDataAsync: Value Update for {0}:{1}({2})",
                        Id,
                        dataItem?.TimeStamp.ToString("dd HH:mm"),
                        dataItemJson.TruncStringWithLast(100, 30));
                }


                Value = dataItem?.Value;
                TimeStamp = dataItem?.TimeStamp ?? DateTime.Now;

                return isModified;
            }
            catch (Exception exp)
            {
                Logger.Error($"UpdateDataAsync: FsWebProvider : {_webAppHelper.ToJson()}");

                // this.Value = typeObject;
                Logger.Error(
                    $"UpdateDataAsync: Error(Id: {Id})  ",
                    exp);
            }

            return false;
        }
    }
}