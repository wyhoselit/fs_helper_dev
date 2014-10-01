using System.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.SDK;
using MM.Monitor.Client;
using System.Collections.Generic;
using System.Diagnostics;
using DateTime = System.DateTime;
using Version = MM.Monitor.Client.Version;

namespace Foreshow.Pulseway.Plugin.SCOM
{
    public class ScomHealthStateView : ClientPlugin
    {
        private const int Major = 1;
        private const int Minor = 1;
        private const int Revision = 2014102324;

        private static readonly List<string> MpClassList = new List<string>
        {
            SCOMMPClass.MicrosoftWindowsComputer,
            SCOMMPClass.SystemWebSite,
            SCOMMPClass.MicrosoftSQLServerDBEngine,
            SCOMMPClass.SystemDatabase
        };

        private SCOMManagementServer _scomManagementServer = new SCOMManagementServer
        {
            Server = "10.2.1.15",
            Domain = "Foreshow",
            Username = "slowhand_huang",
            SecurePassword = "zj6vu.4".ToSecure()
        };


        public override Groups GetAdditionalComputerDetails()
        {

            System.DateTime startTime = DateTime.Now;
            MonitoringHelper _monitoringHelper = new MonitoringHelper(
            _scomManagementServer
            );
            var healthStateContainer = new Groups();
            //var serverDateTimeGroup = ServerDateTimeGroup();
            //healthStateContainer.Add(serverDateTimeGroup);

            if (_monitoringHelper.ManagementGroupStatus.Status)
            {
                foreach (var mpClass in MpClassList)
                {
                    var healthStateViewGroup = HealthStateViewGroup(mpClass, startTime,_monitoringHelper);
                    healthStateContainer.Add(healthStateViewGroup);
                }
            }
            else
            {
                healthStateContainer.Add(ScomError(_monitoringHelper));
            }

            return healthStateContainer;
        }

        public override Groups GetPageDetails(int pageId)
        {
            MonitoringHelper _monitoringHelper = new MonitoringHelper(
            _scomManagementServer
            );

            var startTime = DateTime.Now;
            var healthStateGroups = new Groups();
            if (!_monitoringHelper.ManagementGroupStatus.Status)
            {
                healthStateGroups.Add(ScomError(_monitoringHelper));
                return healthStateGroups;
            }

            int classId = pageId - 1;
            var healthStateList = _monitoringHelper.GetHealthStateList(MpClassList[classId]);

            foreach (var healthGroup in healthStateList.HealthStateGroups)
            {
                var pulsewayGroup = new Group(
                    "{0} State : {1}({2})".FormatString(
                            healthGroup.SCOMHealthState,
                            healthGroup.Count.Percent(healthStateList.Total).ToString("0.00%"),
                            healthGroup.Count
                        )
                    );
                string message;
                var style = new SimpleItemStyle();
                switch (healthGroup.SCOMHealthState)
                {
                    case SCOMHealthState.Error:
                        style = SimpleItemStyle.ERROR;
                        break;

                    case SCOMHealthState.Warning:
                        style = SimpleItemStyle.WARNING;
                        break;

                    default:
                        style = SimpleItemStyle.INFORMATION;
                        break;
                }
                foreach (var monitorItem in healthStateList.HealthStateViewsTop(healthGroup.SCOMHealthState))
                {
                    string title = "{0}".FormatString(
                        monitorItem.DisplayNameShortFormat
                        );
                    message = "{0}{1}".FormatString(
                                monitorItem.InMaintenanceMode ? "[ Maintenance ] @{0}\n"
                                                                                                .FormatString(
                                                                                                (monitorItem.MaintenanceModeLastModified.IsNotNull())? 
                                                                                                    monitorItem.MaintenanceModeLastModified.Value.ToLocalTime().ToRelativeDateString(true)
                                                                                                    : "")
                                                                  : ""
                                , "{0} Since: {1}".FormatString(
                                monitorItem.IsAvailable ? "[Available]" :"[Not Available]"
                                , (monitorItem.StateLastModified.IsNotNull())? 
                                    monitorItem.StateLastModified.Value.ToLocalTime().ToRelativeDateString(false) 
                                    :"NA"
                                )
                               
                                );
                    pulsewayGroup.Items.Add(
                        new SimpleItem(title, message, style)
                        );
                }

                healthStateGroups.Add(pulsewayGroup);
            }

            return healthStateGroups;
        }

        private Group HealthStateViewGroup(string className, DateTime startTime, MonitoringHelper _monitoringHelper)
        {
            var healthStateList = _monitoringHelper.GetHealthStateList(className);

            Group healthStateGroup = new Group(
                                "{0}\nTotal:{1}".FormatString(
                className.RegReplace(@".*\.(.*)", "$1"),
                healthStateList.Total)
                );

            // Add Page For Detail list

            #region PageDetailList

            //PageId Start From 1;
            int pageId = MpClassList.IndexOf(className) + 1;
            var classPageItem = new PageItem(
                pageId,
                "{0} Detail \n(Total: {1})".FormatString(
                className.RegReplace(@".*\.(.*)", "$1"),
                    healthStateList.Total
                    )
                );
            healthStateGroup.Items.Add(classPageItem);

            #endregion PageDetailList

            foreach (var simpleItem in ToSimpleItems(healthStateList))
            {
                healthStateGroup.Items.Add(simpleItem);
            }

            SimpleItem timeSpan = new SimpleItem("", "Total Span: {0}".FormatString(
                startTime.ToRelativeDateString(false)
                ));
            healthStateGroup.Items.Add(timeSpan);

            return healthStateGroup;
        }

        private List<SimpleItem> ToSimpleItems(HealthStateList healthStateList)
        {
            List<SimpleItem> healthGroupSimpleItem = new List<SimpleItem>();
            foreach (var healthGroup in healthStateList.HealthStateGroups)
            {
                //Reset Data
                List<HealthStateView> topHealthList = new List<HealthStateView>();
                string message = string.Empty;
                SimpleItemStyle style;
                switch (healthGroup.SCOMHealthState)
                {
                    case SCOMHealthState.Error:
                        style = SimpleItemStyle.ERROR;
                        topHealthList = healthStateList.HealthStateViewsTop(healthGroup.SCOMHealthState, 3);
                        break;

                    case SCOMHealthState.Warning:
                        style = SimpleItemStyle.WARNING;
                        //topHealthList = healthStateList.HealthStateViewsTop(healthGroup.SCOMHealthState, 2);
                        break;

                    default:
                        style = SimpleItemStyle.INFORMATION;
                        break;
                }

                foreach (var health in topHealthList)
                {
                    Debug.Assert(health.StateLastModified != null, "health.StateLastModified != null");
                    message += "{0} {1} Since: {2}\n".FormatString(
                        health.DisplayNameShortFormat,
                        (health.InMaintenanceMode) ? "[M]" : "",
                        health.StateLastModified.Value.ToLocalTime().ToRelativeDateString(true)
                        );
                }
                string title = "{0} : {1} ({2})".FormatString(
                    healthGroup.SCOMHealthState.ToString()
                    , healthGroup.Count.Percent(healthStateList.Total).ToString("0.00%")
                    , healthGroup.Count
                    );
                healthGroupSimpleItem.Add(
                    new SimpleItem(title, message, style)
                    );
            }

            return healthGroupSimpleItem;
        }

        private Group TimeSpanGroup(DateTime startTime)
        {
            Group serverDateTimeGroup = new Group("Server.Date.Time");
            SimpleItem date = new SimpleItem("Current Date: ", System.DateTime.Now.Date.ToShortDateString());
            SimpleItem time = new SimpleItem("Current Time: ", System.DateTime.Now.TimeOfDay.ToString());

            serverDateTimeGroup.Items.Add(date);
            serverDateTimeGroup.Items.Add(time);
            return serverDateTimeGroup;
        }


        private Group ScomError(MonitoringHelper _monitoringHelper)
        {
            Group scomErrorGroup = new Group("SCOM Connection Error");
            SimpleItem message = new SimpleItem("Message: ", _monitoringHelper.ManagementGroupStatus.Message,SimpleItemStyle.ERROR);
            SimpleItem exception = new SimpleItem("Exception: ", _monitoringHelper.ManagementGroupStatus.ExceptionMessage, SimpleItemStyle.ERROR);

            scomErrorGroup.Items.Add(message);
            scomErrorGroup.Items.Add(exception);
            return scomErrorGroup;
        }

        private static Group ServerDateTimeGroup()
        {
            Group serverDateTimeGroup = new Group("Server.Date.Time");
            SimpleItem date = new SimpleItem("Current Date: ", System.DateTime.Now.Date.ToShortDateString());
            SimpleItem time = new SimpleItem("Current Time: ", System.DateTime.Now.TimeOfDay.ToString());

            serverDateTimeGroup.Items.Add(date);
            serverDateTimeGroup.Items.Add(time);
            return serverDateTimeGroup;
        }

        public override string GetPluginName()
        {
            return "Foreshow SCOM HealthState Plugin";
        }

        public override string GetPluginDescription()
        {
            return "Foreshow Plugin for SCOM HealthState";
        }

        public override Version GetPluginVersion()
        {
            var v = new Version(
                major: Major
               , minor: Minor
               , revision: Revision
                );
            return v;
        }
    }
}