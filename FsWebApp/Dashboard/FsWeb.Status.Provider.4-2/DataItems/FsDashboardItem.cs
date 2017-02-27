using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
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
        /// The last time the value was changed
        /// </summary>
        DateTime _lastWriteTime = DateTime.MinValue;

        /// <summary>
        /// The desired update rate for this item
        /// </summary>
        internal int UpdateRate { get; set; }

        internal bool TimeElapsed
        {
            get
            {
                DateTime now = DateTime.Now;
                TimeSpan updateTimeSpan = TimeSpan.FromMilliseconds(UpdateRate); // new TimeSpan(0, 0, 0, 0, UpdateRate);
                TimeSpan deltaT = now - _lastWriteTime;

                if (deltaT > updateTimeSpan)
                {
                    _lastWriteTime = now;
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }


        //async Task<bool>
        public bool UpdateData()
        {
            // todo: update from scriptions.
            try
            {
                //if (!_webAppHelper.CanConnect)
                //{
                //    return false;
                //}

                var isModified = false;

                var opData = _webAppHelper.GetData(Id);

                if (opData == null || !opData.Status)
                {
                    Logger.WarnFormat("UpdateData: cannot get {0}: return {1}",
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
                        Logger.WarnFormat("UpdateData: No dataItem :{0}", opData.ToJsonNullIgnore());
                        return isModified;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("UpdateData: Get Data Error".Add(opData.ToJsonNullIgnore()), exp);
                }

                if (_webAppHelper.ForceUpdate)
                {
                    Value = dataItem?.Value;
                    TimeStamp = DateTime.Now;
                    Logger.DebugFormat("UpdateData: Value Always Update: {0}({1})", Id,
                        Value.ToJsonNullIgnore().TruncStringWithLast(100, 30));

                    return true;
                }

                var dataItemJson = dataItem?.Value.ToJsonNullIgnore();
                //var currentJson = Value.ToJsonNullIgnore();
                //currentJson.HashSha1() != dataItemJson.HashSha1()
                if (TimeStamp != dataItem?.TimeStamp || !Value.ToJsonNullIgnore().FastCompare(dataItemJson, true) )
                {
                    //Logger.Debug(currentJson.HashSha1() + " vs " + dataItemJson.HashSha1());
                    isModified = true;
                }

                if (isModified)
                {
                    //Logger.Debug($"Alway Update: {_webAppHelper.ForceUpdate}");
                    Logger.DebugFormat("Value Update for {0}:{1}({2})",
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
                Logger.Error($"FsWebProvider : {_webAppHelper.ToJson()}");

                // this.Value = typeObject;
                Logger.Error(
                    $"UpdateData: Error(Id: {Id})  ",
                    exp);
            }

            return false;
        }

        //async Task<bool>
        public async Task<bool> UpdateDataAsync(CancellationToken ct)
        {

            try
            {
                //if (!_webAppHelper.CanConnect)
                //{
                //    return false;
                //}

                var isModified = false;

                var opData = await _webAppHelper.GetDataAsync(Id, ct);

                //    if (opData == null || !opData.Status)
                //    {
                //        Logger.WarnFormat("UpdateDataAsync: cannot get {0}: return {1}",
                //            Id,
                //            opData.ToJsonNullIgnore());
                //        return isModified;
                //    }
                //    //Logger.Debug("check this:" + this.ToJson());
                //    //:{"displayName":"sdata","value":"327 D+","id":"/sdata/performance/topNPerfAnalysisView/PerformanceView_8.ModificationTimeDisplay?title=CPU Usage&serviceName=CpuLoaded&unit=%&replace=:PROCESSOR.*","quality":0,"timeStamp":"2015-04-14T07:38:51Z","hasInitialValue":false,"guaranteedDelivery":false,"itemType":null,"hasInitialSubscriptionChange":false,"status":0,"mappingId":101}
                //    var dataItem = new StatusDataItem();
                //    try
                //    {
                //        dataItem = opData.Data as StatusDataItem;
                //        if (dataItem.IsNull())
                //        {
                //            Logger.WarnFormat("UpdateDataAsync: No dataItem :{0}", opData.ToJsonNullIgnore());
                //            return isModified;
                //        }
                //    }
                //    catch (Exception exp)
                //    {
                //        Logger.Error("UpdateDataAsync: Get Data Error".Add(opData.ToJsonNullIgnore()), exp);
                //    }

                //    if (_webAppHelper.ForceUpdate)
                //    {
                //        Value = dataItem?.Value;
                //        TimeStamp = DateTime.Now;
                //        Logger.DebugFormat("UpdateDataAsync: Value Always Update: {0}({1})", Id,
                //            Value.ToJsonNullIgnore().TruncStringWithLast(100, 30));

                //        return true;
                //    }

                //    var dataItemJson = dataItem?.Value.ToJsonNullIgnore();
                //    //var currentJson = Value.ToJsonNullIgnore();
                //    //currentJson.HashSha1() != dataItemJson.HashSha1()
                //    if (TimeStamp != dataItem?.TimeStamp || !Value.ToJsonNullIgnore().FastCompare(dataItemJson, true))
                //    {
                //        //Logger.Debug(currentJson.HashSha1() + " vs " + dataItemJson.HashSha1());
                //        isModified = true;
                //    }

                //    if (isModified)
                //    {
                //        //Logger.Debug($"Alway Update: {_webAppHelper.ForceUpdate}");
                //        Logger.DebugFormat("UpdateDataAsync: Value Update for {0}:{1}({2})",
                //            Id,
                //            dataItem?.TimeStamp.ToString("dd HH:mm"),
                //            dataItemJson.TruncStringWithLast(100, 30));
                //    }


                //    Value = dataItem?.Value;
                //    TimeStamp = dataItem?.TimeStamp ?? DateTime.Now;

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