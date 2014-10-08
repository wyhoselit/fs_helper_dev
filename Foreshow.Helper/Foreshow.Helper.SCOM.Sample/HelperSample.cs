using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.SDK;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.EnterpriseManagement.Administration;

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

        private static Stopwatch runningTime = new Stopwatch();
        private static Stopwatch functionTime = new Stopwatch();

        private static void Main(string[] args)
        {
            LoggingExtensions.Logging.Log.InitializeWith<LoggingExtensions.log4net.Log4NetLog>();
            var bar = "=".Repeat(100);

            runningTime.Start();
            "Starting @ {0}".FormatString(runningTime.ToString()).Log().Info(() => "{0}\n".FormatString(bar));
            // Setting SCOM Manager Server connection Infomation
            functionTime.Start();
            SCOMManagementServer scomServer = new SCOMManagementServer
                                                                                                                        {
                                                                                                                            Server = "10.2.1.15",
                                                                                                                            Domain = "Foreshow",
                                                                                                                            Username = "slowhand_huang",
                                                                                                                            SecurePassword = "zj6vu.4".ToSecure()
                                                                                                                        };
            functionTime.Stop();
            scomServer.Log().Info(() => "Connection to {0} @ {1} ms".FormatString(
                                                        scomServer.ToJson()
                                                        , functionTime.ElapsedMilliseconds
                                                        ));
            functionTime.Reset();
            functionTime.Start();
            NotificationHelper notificationHelper = new NotificationHelper(scomServer);

            var notificationList = notificationHelper.GetAllNotificationSubscription();
            functionTime.Stop();
            //notificationList.Log().Info(()=> "This is notification List @ {0}ms \n {1} "
            //                                            .FormatString(
            //                                            functionTime.ElapsedMilliseconds,
            //                                            notificationList.ToJson()
            //                                            )
            //    );
            foreach (var notificationSubscription in notificationList)
            {
                var summary = notificationHelper.NotificationSubscriptionSummary(notificationSubscription);
                "Print".Log().Info("Summary: {0} \n{1}".FormatString(
                    notificationSubscription.DisplayName,
                        summary
                    ));

                var swNotification = notificationHelper.SwitchNotificationSubscription(notificationSubscription);

                NotificationSubscription subscription = notificationSubscription;
                notificationSubscription.Log().Info(() => "{0}: \nRaw:{1}".FormatString(
                    subscription.DisplayName,
                        subscription.ToJson()
                    ));
                var thisNotificationSubscription =
                                       notificationHelper.GetNotificationSubscription(notificationSubscription.Name);
                swNotification.Log().Info(() => "Notification Switch: {0} status{1}\n {1}".FormatString(
                    thisNotificationSubscription.Name,
                    thisNotificationSubscription.Enabled,
                       thisNotificationSubscription.ToJson()
                    ));
            }

            // Get Monitoring Helper
            functionTime.Reset();
            functionTime.Start();
            MonitoringHelper monitoringHelper = new MonitoringHelper(scomServer);
            functionTime.Stop();
            "Main".Log().Info("Get Monitoring Helper @ {0} ms".FormatString(functionTime.ElapsedMilliseconds));

            if (!monitoringHelper.ManagementGroupStatus.Status)
            {
                runningTime.Stop();
                "Main".Log().Error("Connections Error: {0}\n Exception: {1}\n {2} ms".FormatString(
                    monitoringHelper.ManagementGroupStatus.Message
                    , monitoringHelper.ManagementGroupStatus.ExceptionMessage
                    , runningTime.ElapsedMilliseconds
                    ));

                return;
            }

            foreach (var mpClass in MpClassList)
            {
                functionTime.Reset();
                functionTime.Start();

                mpClass.Log().Info("Index {0} ".FormatString(
                    MpClassList.IndexOf(mpClass)
                    ));

                var healthStateList = monitoringHelper.GetHealthStateList(mpClass);
                functionTime.Stop();
                "Get HealthState".Log().Info("{0} @ {1}ms".FormatString(
                    healthStateList.Name,
                    functionTime.ElapsedMilliseconds
                    ));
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
            runningTime.Stop();
            "@Total Running {0}".FormatString(runningTime.Elapsed.ToElapsedTime()).Log().Info(() => "\n{0}".FormatString(bar));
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
                    var monitorItem = healthStateView;
                    var message = "{0}".FormatString(
                                 "{0} State Since: {1}".FormatString(
                                     monitorItem.SCOMHealthState
                                     , monitorItem.StateLastModified.Value.ToLocalTime().ToRelativeDateString(false)
                                 )
                                 );
                    message = message.Add(
                        "\n{0} Since: {1}".FormatString(
                                monitorItem.IsAvailable ? "[Available]" : "[Not Available]"
                                , (monitorItem.StateLastModified.IsNotNull()) ?
                                    monitorItem.StateLastModified.Value.ToLocalTime().ToRelativeDateString(false)
                                    : "NA"
                                )
                        );
                    if (monitorItem.InMaintenanceMode)
                    {
                        message = message.Add(
                              "\n[Maintenance] @ {0}".FormatString(
                                  monitorItem.MaintenanceModeLastModified.Value.ToLocalTime().ToRelativeDateString(false)
                                  )
                              );
                    }
                    "Message".Log().Info(() => message);
                    healthStateView.DisplayNameShortFormat.Log().Info(() => monitorItem.ToJson());
                }
            }
        }
    }
}