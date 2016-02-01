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

                var opData = _webAppHelper.GetData(this);

                if (!opData.Status)
                {
                    Logger.Warn("cannot get ".Add(
                        Id,
                        opData.ToJsonNullIgnore())
                        );
                    return isModified;
                }
                
                //// getdata;
                //var thisVal = this.dashboardRepo.GetDashboardDataItem(Id);
                //if (thisVal.IsNull() || thisVal.Value.IsNull())
                //{
                //    Logger.Warn("No Value return".Add(thisVal, this.Id));
                //    return isModified;
                //}
                ////todo: need onvalue change property

                //if (!this.TimeStamp.IsEqual(thisVal.TimeStamp))
                //{
                //    //Logger.Debug("TimeStampChange: " + this.TimeStamp +" thisVal: "+ thisVal.TimeStamp);
                //    isModified = true;
                //}
                //if (!this.Value.IsEqual(thisVal.Value))
                //{
                //    //Logger.Debug("Value Change: " + this.Value + " thisVal: " + thisVal.Value);
                //    isModified = true;
                //}

                //this.Value = thisVal.Value; // Convert.ChangeType(thisVal, thisType);
                //this.TimeStamp = thisVal.TimeStamp;
                return isModified;
            }
            catch (Exception exp)
            {
                // this.Value = typeObject;
                //Logger.Error(
                //    "Get value Error:".Add(
                //        exp.Message,
                //        //dashboardRepo.Configuration.ToJsonNullIgnore(JsonFormatting.Indented),
                //        "Id: " + Id),
                //    exp);
            }

            return false;
        }
    }
}
