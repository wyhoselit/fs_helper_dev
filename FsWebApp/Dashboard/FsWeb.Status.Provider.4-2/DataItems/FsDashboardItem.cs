namespace FsWeb.Status.Provider.DataItems
{
    #region

    using System;
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Model.ViewModel;

    using FsWeb.Status.Provider.Helpers;

    using global::Status.DataConnector.Common;

    using log4net;

    #endregion

    public class FsDashboardItem : DataItem
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private WebAppHelper _webAppHelper;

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

                var opData = _webAppHelper.GetData(this.Id);

                if (opData == null || !opData.Status)
                {
                    Logger.Warn("cannot get ".Add(Id, opData.ToJsonNullIgnore()));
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
                        Logger.Warn("No dataItem :".Add(opData.ToJsonNullIgnore()));
                        return isModified;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("Get Data Error".Add(opData.ToJsonNullIgnore()), exp);
                }

                //// getdata;
                //var thisVal = this.dashboardRepo.GetDashboardDataItem(Id);
                //if (thisVal.IsNull() || thisVal.Value.IsNull())
                //{
                //    Logger.Warn("No Value return".Add(thisVal, this.Id));
                //    return isModified;
                //}
                ////todo: need onvalue change property

                //demo

                //if (!this.TimeStamp.IsEqual(dataItem.TimeStamp))
                //{
                //    isModified = true;
                //}
                var dataItemJson = dataItem.Value.ToJsonNullIgnore();
                var currentJson = this.Value.ToJsonNullIgnore();
                if (currentJson.HashSha1() != dataItemJson.HashSha1())
                {
                    Console.WriteLine(currentJson.HashSha1() + " vs " + dataItemJson.HashSha1());
                    isModified = true;
                }

                if (isModified)
                {
                    Logger.Debug("Value Update for ".Add(Id, dataItemJson.TruncStringWithLast(500, 50)));
                }
                this.Value = dataItem.Value;
                //this.DisplayName = dataItem.DisplayName;
                //demo if same datetime not update value.
                this.TimeStamp = DateTime.Now; //dataItem.TimeStamp;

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