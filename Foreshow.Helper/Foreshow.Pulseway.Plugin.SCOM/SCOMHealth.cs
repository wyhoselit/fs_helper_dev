using Foreshow.Helper;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.SDK;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;
using MM.Monitor.Client;
using System.Collections.Generic;
using System.Linq;

namespace Foreshow.Pulseway.Plugin.SCOM
{
    public class SCOMHealth : ClientPlugin
    {
        private const int WINDOWS_HEALTH_LIST = 1;

        public override Groups GetAdditionalComputerDetails()
        {
            Groups groups = new Groups();
            Group windowsServerState = new Group("Windows Server Health");

            windowsServerState.Items.Add(new PageItem(WINDOWS_HEALTH_LIST, "Windows Server Health Detail"));
            var windowsComputersHealth = GetWindowsComputerHealth();
            var windowsComputersHealthGroup = HealthStateGroup(windowsComputersHealth);

            SimpleItemStyle style = new SimpleItemStyle();
            var title = string.Empty;
            var message = string.Empty;

            foreach (var healthList in windowsComputersHealthGroup)
            {
                switch (healthList.intHealthState)
                {
                    case 3:
                        style = SimpleItemStyle.ERROR;
                        message = string.Join("\n", GetTopList(windowsComputersHealth, healthList.intHealthState, 5));
                        break;

                    case 2:
                        style = SimpleItemStyle.WARNING;
                        message = string.Join("\n", GetTopList(windowsComputersHealth, healthList.intHealthState, 1));
                        break;

                    case 1:
                    default:
                        style = SimpleItemStyle.INFORMATION;
                        message = string.Empty;
                        break;
                }
                title = "{0}".FormatString(healthList.Count);

                windowsServerState.Items.Add(
                    new SimpleItem(title, message, style)
                    );
            }

            groups.Add(windowsServerState);

            return groups;
        }

        public override Groups GetPageDetails(int pageId)
        {
            Groups groups = new Groups();

            switch (pageId)
            {
                case WINDOWS_HEALTH_LIST:
                    var windowsComputersHealth = GetWindowsComputerHealth();
                    var windowsComputersHealthGroup = HealthStateGroup(windowsComputersHealth);
                    SimpleItemStyle style = new SimpleItemStyle();
                    var title = string.Empty;
                    var message = string.Empty;

                    foreach (var healthList in windowsComputersHealthGroup)
                    {
                        var group = new Group("{0} Server : {1}".FormatString(
                                    healthList.HealthState
                                    , healthList.Count
                            ));

                        switch (healthList.intHealthState)
                        {
                            case 3:
                                style = SimpleItemStyle.ERROR;
                                break;

                            case 2:
                                style = SimpleItemStyle.WARNING;
                                break;

                            case 1:
                            default:
                                style = SimpleItemStyle.INFORMATION;
                                break;
                        }
                        var windowComputers = windowsComputersHealth
                                .Where(s => (int)s.HealthState == healthList.intHealthState)
                                .OrderByDescending(o => o.StateLastModified);

                        foreach (var windowComputer in windowComputers)
                        {
                            title = "{0}".FormatString(
                                windowComputer.DisplayName
                               
                                                    );

                            message = "{0}{1}{2}".FormatString(
                                windowComputer.InMaintenanceMode ? "[ Maintenance ] @{0}\n"
                                                                            .FormatString(windowComputer.MaintenanceModeLastModified.Value.ToLocalTime().ToRelativeDateString(true))
                                                                            : ""
                                , windowComputer.IsAvailable ? ""
                                                    : "[Not Available] @ {0}\n"
                                                    .FormatString(windowComputer.AvailabilityLastModified.Value.ToLocalTime().ToRelativeDateString(true))
                                 , windowComputer.StateLastModified.Value.ToLocalTime().ToRelativeDateString(false)
                                );
                            group.Items.Add(
                                new SimpleItem(title, message, style)
                                );
                        }

                        groups.Add(group);
                    }

                    break;

                default:
                    break;
            }

            return groups;
        }

        public override string GetPluginName()
        {
            return "Foreshow SCOM Plugin";
        }

        public override string GetPluginDescription()
        {
            return "Foreshow Plugin for SCOM";
        }

        private List<MonitoringObject> GetWindowsComputerHealth()
        {
            List<MonitoringObject> monitoringObjects = new List<MonitoringObject>();
            SCOMManagementServer mmServer = new SCOMManagementServer
            {
                Server = "10.2.1.15"
            };
            ManagementGroup mg = new SCOMHelper(mmServer).GetManagementGroup();
            
            ManagementPackClass computerMonitoringClass = mg.EntityTypes.GetClass( SystemMonitoringClass.WindowsComputer);
            EnterpriseManagementObjectCriteria criteria = new EnterpriseManagementObjectCriteria(""//string.Format("HealthState='{0}'", (int)HealthState.Error)
                                                                                                                            , computerMonitoringClass);
            IObjectReader<MonitoringObject> moReader = mg.EntityObjects.GetObjectReader<MonitoringObject>(criteria, ObjectQueryOptions.Default);
            monitoringObjects.AddRange(moReader);

            return monitoringObjects;
        }

        private List<HealthStateGroup> HealthStateGroup(List<MonitoringObject> monitoringObjects)
        {
            List<HealthStateGroup> healthGroups = monitoringObjects
                                                                                .GroupBy(m => m.HealthState)
                                                                                .Select(hg => new HealthStateGroup
                                                                                {
                                                                                    intHealthState = (int)hg.First().HealthState,
                                                                                    HealthState = hg.First().HealthState.ToString(),
                                                                                    Count = hg.Count()
                                                                                }
                                                                                )
                                                                                .OrderByDescending(o => o.intHealthState)
                                                                                .ToList();
            return healthGroups;
        }

        private List<string> GetTopList(List<MonitoringObject> monitoringObjects, int healthState, int top)
        {
            List<string> topList = new List<string>();

            var thisList = monitoringObjects
                                            .Where(s => (int)s.HealthState == healthState)
                                            .OrderByDescending(o => o.HealthState)
                                            .ThenByDescending(o => o.StateLastModified);
            if (top > 0)
            {
                thisList.Take(top);
            };

            foreach (MonitoringObject monitoringObject in thisList)
            {
                topList.Add("{0} @ {1} ".FormatString(
                    monitoringObject.DisplayName
                    , monitoringObject.StateLastModified.Value.ToLocalTime().ToRelativeDateString(true)
                    ));
            }
            return topList;
        }
    }
}