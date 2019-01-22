using System;
using System.Reflection;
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

                var opData = _webAppHelper.GetStatusData(Id);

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
                        Logger.Warn("UpdateData: No dataItem :".Add(opData.ToJsonNullIgnore()));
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
                if (TimeStamp != dataItem?.TimeStamp || !Value.ToJsonNullIgnore().FastCompare(dataItemJson, true))
                {
                    //Logger.Debug(currentJson.HashSha1() + " vs " + dataItemJson.HashSha1());
                    isModified = true;
                }

                if (isModified)
                {
                    Logger.DebugFormat("Value Update for {0}:{1}({2})",
                        Id,
                        dataItem?.TimeStamp.ToString("dd HH:mm"),
                        dataItemJson.TruncStringWithLast(200, 50));
                }
                Value = dataItem.Value;
                TimeStamp = dataItem.TimeStamp;

                return isModified;
            }
            catch (Exception exp)
            {
                // this.Value = typeObject;
                Logger.Error(
                    "Get value Error:".Add(
                        exp.Message,
                        //dashboardRepo.Configuration.ToJsonNullIgnore(JsonFormatting.Indented),
                        "Id: " + Id),
                    exp);
            }

            return false;
        }
    }
}