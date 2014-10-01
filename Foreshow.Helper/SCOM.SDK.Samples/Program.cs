using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;
using System;
using System.Collections.Generic;

namespace SCOM.SDK.Samples
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //http://msdn.microsoft.com/en-us/library/hh327670.aspx

            ManagementGroup mg = new ManagementGroup("localhost");
            ManagementPackClass computerMonitoringClass = mg.EntityTypes.GetClass(SystemMonitoringClass.WindowsComputer);
            EnterpriseManagementObjectCriteria criteria = new EnterpriseManagementObjectCriteria(string.Format("HealthState='{0}'", (int)HealthState.Error)
                                                                                                                            , computerMonitoringClass);
            List<MonitoringObject> monitoringObjects = new List<MonitoringObject>();

            IObjectReader<MonitoringObject> moReader = mg.EntityObjects.GetObjectReader<MonitoringObject>(criteria, ObjectQueryOptions.Default);
            monitoringObjects.AddRange(moReader);

            foreach (MonitoringObject monitoringObject in monitoringObjects)
            {
                
                Console.WriteLine("Object name:  {0}", monitoringObject.DisplayName);
                Console.WriteLine("In Error State since: {0}", monitoringObject.StateLastModified.Value.ToLocalTime());
            }


            // http://msdn.microsoft.com/en-us/library/hh327706.aspx
            IObjectReader<PartialMonitoringObject> pmoReader = mg.EntityObjects.GetObjectReader<PartialMonitoringObject>(computerMonitoringClass, ObjectQueryOptions.Default);
            List<PartialMonitoringObject> windowsComputerObjects = new List<PartialMonitoringObject>();
            windowsComputerObjects.AddRange(pmoReader);

            foreach (PartialMonitoringObject windowsComputerObject in windowsComputerObjects)
            {
                IReadOnlyCollection<MonitoringAlert> alerts;
                alerts = windowsComputerObject.GetMonitoringAlerts();
                Console.WriteLine("{0} - State: {1} - Number of alerts: {2} ",
                        windowsComputerObject.DisplayName,
                     windowsComputerObject.HealthState.ToString(),
                    alerts.Count);
                foreach (MonitoringAlert alert in alerts)
                {
                    Console.WriteLine("{0} \n \t {1} ", 
                                alert.Name
                                , alert.Description);
                }
            }

        }
    }
}