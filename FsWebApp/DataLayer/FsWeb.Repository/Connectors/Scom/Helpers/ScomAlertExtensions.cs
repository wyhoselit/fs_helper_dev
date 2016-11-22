using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FSHelper.Scom.Model;
using log4net;

namespace FsWeb.Repository.Connectors.Scom.Helpers
{
    public static class ScomAlertExtensions
    { 

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static FsDbAlertList ToFsDbAlertList(this ScomAlertDataViews scomViews, ScomConfiguration config)
        {
            if (scomViews.IsNull())
            {
                return null;
            }
            var dataList = new FsDbAlertList();
            if (scomViews.Any())
            {


                dataList.AddRange(scomViews.Select(s => s.ToFsDbAlert(config)));
            }
            return dataList;
        }

        public static FsDbAlert ToFsDbAlert(this ScomAlertDataView scomView, ScomConfiguration config)
        {
            try
            {
                var mViewUrl = "";
                if (!config.ScomWebUrl.IsEmpty())
                    mViewUrl = config.ScomWebUrl + "?DisplayMode=Pivot&ViewType=HealthExplorer&targetId=" +
                               scomView.MonitoringObjectId;
                return new FsDbAlert
                {
                    Guid = scomView.Id,
                    IsAvailable = scomView.EntityIsAvailable,
                    InMaintenance = scomView.MonitoringObjectInMaintenanceMode,
                    Group = scomView.GroupDisplayNames,
                    DisplayName = scomView.MonitoringObjectDisplayName,
                    HealthState = scomView.MonitoringObjectHealthState.ToHealthState(),
                    FullName = scomView.MonitoringObjectFullName,
                    
                };
            }
            catch (Exception exp)
            {
                Logger.Error("ToFsDbAlert: Error", exp);
                return new FsDbAlert(); 
            }
        }
}
}
