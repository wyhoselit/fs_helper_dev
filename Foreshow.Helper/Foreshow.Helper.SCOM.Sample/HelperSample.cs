using System.Globalization;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.SDK;
using System;
using System.Collections.Generic;
using Microsoft.EnterpriseManagement.Configuration;

namespace Foreshow.Helper.SCOM.Sample
{
    internal class HelperSample
    {
        private static readonly List<string> MpClassList = new List<string>
        {
            SCOMMPClass.MicrosoftWindowsComputer,
            SCOMMPClass.MicrosoftSQLServerDBEngine,
            SCOMMPClass.SystemWebSite,
            SCOMMPClass.SystemDatabase
        };
        private static void Main(string[] args)
        {
            LoggingExtensions.Logging.Log.InitializeWith<LoggingExtensions.log4net.Log4NetLog>();
            var bar = "=".Repeat(100);

            DateTime startTime = DateTime.Now;
            "Starting @ {0}".FormatString(startTime.ToString()).Log().Info(() => "{0}\n".FormatString(bar));
            // Setting SCOM Manager Server connection Infomation

            SCOMManagementServer scomServer = new SCOMManagementServer
                                                                                                                        {
                                                                                                                            Server = "10.2.1.15",
                                                                                                                            Domain = "Foreshow",
                                                                                                                            Username = "slowhand_huang",
                                                                                                                            SecurePassword = "zj6vu.4".ToSecure()
                                                                                                                        };
            scomServer.Log().Info(() => "Connection to {0} @ {1}".FormatString(
                                                        scomServer.ToJson()
                                                        , startTime.ToRelativeDateString(false)
                                                        ));


            // Get Monitoring Helper
            "Main".Log().Info("Get Monitoring Helper @ {0}".FormatString(startTime.ToRelativeDateString(false)));
            MonitoringHelper monitoringHelper = new MonitoringHelper(scomServer);


            if (!monitoringHelper.ManagementGroupStatus.Status)
            {
                "Main".Log().Error("Connections Error: {0}\n Exception: {1}".FormatString(
                    monitoringHelper.ManagementGroupStatus.Message
                    ,monitoringHelper.ManagementGroupStatus.ExceptionMessage
                    ));

                return;
            }

            "Main".Log().Info("Set Monitoring Helper@ {0}".FormatString(startTime.ToRelativeDateString(false)));

            "Main".Log().Info("Set MP Class List@ {0}".FormatString(startTime.ToRelativeDateString(false)));

            foreach (var mpClass in MpClassList)
            {
                mpClass.Log().Info("Index {0} @ {1}".FormatString(
                    MpClassList.IndexOf(mpClass),
                    startTime.ToRelativeDateString(false)));
                var startGetSCOM = DateTime.Now;

                var healthStateList = monitoringHelper.GetHealthStateList(mpClass);
                "Get HealthState".Log().Info("{0} @ {1}".FormatString(
                    healthStateList.Name,
                    startGetSCOM.ToRelativeDateString(false)));
                PrintHealthStateList(healthStateList);
            }
            /*
            foreach (var mpClass in monitoringHelper.GetAllClasses() )
            {
                "All Class: ".Log().Debug(()=> "#{0}#".FormatString(
                            mpClass.Name
                            )
                            );
            }
            */

            "@Total Running {0}".FormatString(startTime.ToRelativeDateString(false)).Log().Info(() => "\n{0}".FormatString(bar));
        }

        private static void PrintHealthStateList(HealthStateList healthStateList)
        {
            "Print".Log().Info(() => "{0} Total: {1}".FormatString(healthStateList.Name, healthStateList.Total));
            foreach (var healthGroup in healthStateList.HealthStateGroups)
            {
                var @group = healthGroup;
                "HealthGroup".Log().Info(() => "{0} Detail: {1}".FormatString(
                    @group.SCOMHealthState.ToString("g"),
                    @group.ToJson())
                    );

                foreach (var healthStateView in healthStateList.HealthStateViewsTop(healthGroup.SCOMHealthState, 5))
                {
                    var view = healthStateView;
                    healthStateView.DisplayNameShortFormat.Log().Info(() => view.ToJson());
                }
            }
        }
    }
}