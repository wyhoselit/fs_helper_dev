using Foreshow.Helper;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.Helper;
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
            var mpClassList = new List<string>();
            mpClassList.Add("Microsoft.Windows.Computer");
            mpClassList.Add("Microsoft.SQLServer.DBEngine");
            mpClassList.Add("Microsoft.Windows.InternetInformationServices.WebSite");

            ManagementGroup mg = new SCOMHelper(mmServer).GetManagementGroup();
            
            var monitoringHelper = new MonitoringHelper(mg);
            mg.TraceLog("complete new monitoringHelper");
            //Microsoft.Windows.InternetInformationServices.2008.WebSite:FSHV02.foreshow.hsinchu;W3SVC/1
            


            foreach (var mpClass in mpClassList)
            {
                mpClass.PrintConsole(mpClassList.IndexOf(mpClass).ToString());

                var healthStateList = monitoringHelper.GetHealthStateList(mpClass);
                PrintHealthStateList(healthStateList);
            }

            foreach (var mClass in monitoringHelper.GetAllClasses().OrderBy(o=> o.Name) )
            {
                Console.WriteLine("{0}".FormatString(mClass.Name));
            }

            var sqlDBEngines = monitoringHelper.GetMonitoringObjects("Microsoft.Windows.InternetInformationServices.WebSite");

            PrintMonitoringObject(sqlDBEngines);

            var mpClasses = new MonitoringHelper(mg).GetAllClasses("SQLServer.DBEngine");
            foreach (var mpClass in mpClasses)
            {
                Console.WriteLine("{0} {1}"
                    , mpClass.DisplayName
                    , mpClass.Name
                    );
            }
            Console.ReadLine();

            ManagementPackClass computerMonitoringClass = mg.EntityTypes.GetClass(SystemMonitoringClass.WindowsComputer);
            EnterpriseManagementObjectCriteria criteria = new EnterpriseManagementObjectCriteria(""//string.Format("HealthState='{0}'", (int)HealthState.Error)
                                                                                                                            , computerMonitoringClass);
            List<MonitoringObject> monitoringObjects = new List<MonitoringObject>();

            IObjectReader<MonitoringObject> moReader = mg.EntityObjects.GetObjectReader<MonitoringObject>(criteria, ObjectQueryOptions.Default);
            monitoringObjects.AddRange(moReader);

            PrintMonitoringObject(monitoringObjects);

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

        private static void PrintHealthStateList(HealthStateList healthlist)
        {
            foreach (var healthGroup in healthlist.HealthStateGroups)
            {
                healthGroup.PrintConsole(healthGroup.SCOMHealthState.ToString("g"));
                            foreach(var healthStateView in healthlist.HealthStateViewsTop(healthGroup.SCOMHealthState,5))
                            {
                                healthStateView.PrintConsole(healthStateView.DisplayNameShortFormat);
                            }

            }

        }

        private static void PrintMonitoringObject(List<MonitoringObject> monitoringObjects)
        {
            foreach (MonitoringObject monitoringObject in monitoringObjects
                                                                                                                .OrderByDescending(o => o.HealthState)
                                                                                                                .ThenByDescending(o => o.StateLastModified)
                                                                                                                )
            {
                HealthStateView healthView = monitoringObject.ToHealthStateView();
                healthView.PrintConsole("Health StateView");
                Console.WriteLine("Object name:  {0} ({1}) \nPath:{3}  \nFull:{2}"
                    , (monitoringObject.Path.IsNotNull() ? monitoringObject.Path + ":" : "") + monitoringObject.DisplayName
                            , monitoringObject.HealthState
                            , monitoringObject.FullName
                            , monitoringObject.Path);
                Console.WriteLine("In {0} State since: {1} \n {2}"
                    , monitoringObject.HealthState
                    , monitoringObject.StateLastModified.Value.ToLocalTime()
                    , monitoringObject.StateLastModified.Value.ToLocalTime().ToRelativeDateString(true)
                    );
            }
            Console.ReadLine();
        }
    }
}