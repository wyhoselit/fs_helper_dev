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
        public override Groups GetAdditionalComputerDetails()
        {
            Groups groups = new Groups();
            Group windowsServerState = new Group("Windows Server Health");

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

        private List<MonitoringObject> GetWindowsComputerHealth()
        {
            List<MonitoringObject> monitoringObjects = new List<MonitoringObject>();
            SCOMManagementServer mmServer = new SCOMManagementServer
            {
                Server = "10.2.1.15"
            };
            ManagementGroup mg = new SCOMHelper(mmServer).GetManagementGroup();

            ManagementPackClass computerMonitoringClass = mg.EntityTypes.GetClass(SystemMonitoringClass.WindowsComputer);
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

            foreach (MonitoringObject monitoringObject in monitoringObjects
                                                                                                                .Where(s => (int)s.HealthState == healthState)
                                                                                                                .OrderByDescending(o => o.HealthState)
                                                                                                                .ThenByDescending(o => o.StateLastModified)
                                                                                                                .Take(top)
                                                                                                                )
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