using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Status.Provider.DataItems
{
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsDashboard.Repository.Models.ViewModel;

    using FsWeb.Status.Provider.Helpers;

    using global::Status.DataConnector.Common;

    using log4net;

    public class FsDashboardItem : DataItem
    {/// <summary>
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
            DisplayName = id.Split('/')[1];
            Id = id;
            Quality = 0;
        }

        //async Task<bool>
        public bool UpdateData()
        {
            // todo: update from scriptions.
            try
            {
                if (!_webAppHelper.CanConnect) return false;
                
                var isModified = false;

                var opData = _webAppHelper.GetData(this.Id);

                if (!opData.Status)
                {
                    Logger.Warn("cannot get ".Add(
                        Id,
                        opData.ToJsonNullIgnore())
                        );
                    return isModified;
                }

                var dataItem = opData.Data.ToString().FromJson<StatusDataItem>();

                

                //// getdata;
                //var thisVal = this.dashboardRepo.GetDashboardDataItem(Id);
                //if (thisVal.IsNull() || thisVal.Value.IsNull())
                //{
                //    Logger.Warn("No Value return".Add(thisVal, this.Id));
                //    return isModified;
                //}
                ////todo: need onvalue change property

                if (!this.TimeStamp.IsEqual(dataItem.TimeStamp))
                {
                    isModified = true;
                }
                if (!this.Value.IsEqual(dataItem.Value))
                {
                    isModified = true;
                }
                this.Value = dataItem.Value;
                //this.DisplayName = dataItem.DisplayName;
                this.TimeStamp = dataItem.TimeStamp;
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
