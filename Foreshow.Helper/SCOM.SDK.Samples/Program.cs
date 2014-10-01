using Foreshow.Helper;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.SDK;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
namespace SCOM.SDK.Samples
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //http://msdn.microsoft.com/en-us/library/hh327670.aspx
            SCOMManagementServer mmServer = new SCOMManagementServer
                                                                                                        {
                                                                                                            Server = "10.2.1.15"
                                                                                                        };
            ManagementGroup mg = new SCOMHelper(mmServer).GetManagementGroup();

            ManagementPackClass computerMonitoringClass = mg.EntityTypes.GetClass(SystemMonitoringClass.WindowsComputer);
            EnterpriseManagementObjectCriteria criteria = new EnterpriseManagementObjectCriteria(""//string.Format("HealthState='{0}'", (int)HealthState.Error)
                                                                                                                            , computerMonitoringClass);
            List<MonitoringObject> monitoringObjects = new List<MonitoringObject>();

            IObjectReader<MonitoringObject> moReader = mg.EntityObjects.GetObjectReader<MonitoringObject>(criteria, ObjectQueryOptions.Default);
            monitoringObjects.AddRange(moReader);

            List<HealthStateGroup> healthGroups = monitoringObjects
                                                                                .GroupBy(m => m.HealthState)
                                                                                .Select(hg => new HealthStateGroup
                                                                                {
                                                                                    intHealthState = (int)hg.First().HealthState,
                                                                                    HealthState = hg.First().HealthState.ToString(),
                                                                                    Count = hg.Count()
                                                                                }
                                                                                ).ToList();
            foreach (var hg in healthGroups)
            {
                Console.WriteLine("{0} : {1}", hg.HealthState, hg.Count.ToString());
            }

            Console.ReadLine();
            foreach (MonitoringObject monitoringObject in monitoringObjects
                                                                                                                            .OrderByDescending(o => o.HealthState)
                                                                                                                            .ThenByDescending(o => o.StateLastModified)
                                                                                                                            )
            {
                Console.WriteLine("Object name:  {0} ({1})"
                            , monitoringObject.DisplayName
                            , monitoringObject.HealthState);
                Console.WriteLine("In {0} State since: {1} \n {2}"
                    , monitoringObject.HealthState
                    , monitoringObject.StateLastModified.Value.ToLocalTime()
                    ,monitoringObject.StateLastModified.Value.ToLocalTime().ToRelativeDateString(true)
                    );
            }
            Console.ReadLine();

            // http://msdn.microsoft.com/en-us/library/hh327706.aspx
            IObjectReader<PartialMonitoringObject> pmoReader = mg.EntityObjects.GetObjectReader<PartialMonitoringObject>(computerMonitoringClass, ObjectQueryOptions.Default);
            List<PartialMonitoringObject> windowsComputerObjects = new List<PartialMonitoringObject>();
            windowsComputerObjects.AddRange(pmoReader);

            foreach (PartialMonitoringObject windowsComputerObject in windowsComputerObjects
                                                                                                                            .OrderByDescending(o => o.HealthState)
                                                                                                                            .ThenByDescending(o => o.StateLastModified))
            {
                ReadOnlyCollection<MonitoringAlert> alerts;
                alerts = windowsComputerObject.GetMonitoringAlerts();
                Console.WriteLine("{0} - State: {1} - {2}- Number of alerts: {3} ",
                        windowsComputerObject.DisplayName,
                     windowsComputerObject.HealthState.ToString(),
                     windowsComputerObject.StateLastModified.Value.ToLocalTime().ToRelativeDateString(true),
                    alerts.Count);
                foreach (MonitoringAlert alert in alerts)
                {
                    Console.WriteLine("{0} \n \t {1} ",
                                alert.Name
                                , alert.Description);
                }
            }
            Console.ReadLine();
        }
    }
}