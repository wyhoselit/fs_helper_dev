using Foreshow.Helper;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.SDK;
using MM.Monitor.Client;
using System.Collections.Generic;

namespace Foreshow.Pulseway.Plugin.SCOM
{
    
    //public class SCOMHealth : ClientPlugin
    //{
    //    private List<string> _mpClassList = new List<string>()
    //        {
    //            SCOMMPClass.MicrosoftWindowsComputer,
    //         //   SCOMMPClass.MicrosoftSQLServerDBEngine,
    //          //  SCOMMPClass.SystemWebSite,
    //          //  SCOMMPClass.SystemDatabase
    //        };

    //    private SCOMManagementServer _scomServer = new SCOMManagementServer
    //    {
    //        Server = "10.2.1.15"
    //    };

    //    public override Groups GetAdditionalComputerDetails()
    //    {
    //        //var monitoringHelper = new MonitoringHelper(scomServer);

    //        var pulsewayGroups = new Groups();
    //        var pulsewayGroup = new Group("Test");
    //        pulsewayGroup.Items.Add(new PageItem(0,"Test Server","Test Server Subtitle"));
    //        pulsewayGroups.Add(pulsewayGroup);

            
    //        /*
    //        foreach (var mpClass in mpClassList)
    //        {
    //            //var healthStateList = monitoringHelper.GetHealthStateList(mpClass);
    //            //var pulsewayGroup = new Group(mpClass.Replace(".", " "));
    //            /*
    //             * pulsewayGroup.Items.Add(new PageItem(
    //                                                                                    mpClassList.IndexOf(mpClass),
    //                                                                                    "{0} Detail: Total: {0}"
    //                                                                                    .FormatString(
    //                                                                                           mpClass.Replace(".", " ")
    //                                                                                          //  , healthStateList.Total
    //                                                                                            )));
                
    //            SimpleItemStyle style = new SimpleItemStyle();
    //            var title = string.Empty;
    //            var message = string.Empty;
    //            var topHealthList = new List<HealthStateView>();
    //            foreach (var healthGroup in healthStateList.HealthStateGroups)
    //            {
    //                //Reset Data
    //                topHealthList = new List<HealthStateView>();
    //                message = string.Empty;
    //                switch (healthGroup.SCOMHealthState)
    //                {
    //                    case SCOMHealthState.Error:
    //                        style = SimpleItemStyle.ERROR;
    //                        topHealthList = healthStateList.HealthStateViewsTop(healthGroup.SCOMHealthState, 5);
    //                        break;

    //                    case SCOMHealthState.Warning:
    //                        style = SimpleItemStyle.WARNING;
    //                        topHealthList = healthStateList.HealthStateViewsTop(healthGroup.SCOMHealthState, 2);
    //                        break;

    //                    default:
    //                        style = SimpleItemStyle.INFORMATION;
    //                        break;
    //                }

    //                foreach (var health in topHealthList)
    //                {
    //                    message += "{0} {1} @ {2}\n".FormatString(
    //                                health.DisplayNameShortFormat,
    //                                (health.InMaintenanceMode) ? "[M]" : "",
    //                                health.StateLastModified.Value.ToLocalTime().ToRelativeDateString(true)
    //                                );
    //                }
    //                title = "{0} : {1}".FormatString(
    //                        healthGroup.SCOMHealthState.ToString()
    //                        , healthGroup.Count
    //                    );
    //                pulsewayGroup.Items.Add(
    //                new SimpleItem(title, message, style)
    //                );
    //            }
    //                   //

    //        }
    //        */
    //        return pulsewayGroups;
    //    }
    //    /*
    //    public override Groups GetPageDetails(int pageId)
    //    {
    //        MonitoringHelper monitoringHelper = new MonitoringHelper(scomServer);
    //        var healthStateList = monitoringHelper.GetHealthStateList(mpClassList[pageId]);

    //        Groups pulsewayGroups = new Groups();
    //        SimpleItemStyle style = new SimpleItemStyle();
    //        var title = string.Empty;
    //        var message = string.Empty;

    //        foreach (var healthGroup in healthStateList.HealthStateGroups)
    //        {
    //            var pulsewayGroup = new Group(
    //                "{0} State : {1}".FormatString(
    //                        healthGroup.SCOMHealthState,
    //                        healthGroup.Count
    //                    )
    //                );
    //            message = string.Empty;
    //            switch (healthGroup.SCOMHealthState)
    //            {
    //                case SCOMHealthState.Error:
    //                    style = SimpleItemStyle.ERROR;
    //                    break;

    //                case SCOMHealthState.Warning:
    //                    style = SimpleItemStyle.WARNING;
    //                    break;

    //                default:
    //                    style = SimpleItemStyle.INFORMATION;
    //                    break;
    //            }
    //            foreach (var monitorItem in healthStateList.HealthStateViewsTop(healthGroup.SCOMHealthState))
    //            {
    //                title = "{0}".FormatString(
    //                        monitorItem.DisplayNameLongFormat
    //                    );
    //                message = "{0}{1}{2}".FormatString(
    //                            monitorItem.InMaintenanceMode ? "[ Maintenance ] @{0}\n"
    //                                                                        .FormatString(monitorItem.MaintenanceModeLastModified.Value.ToLocalTime().ToRelativeDateString(true))
    //                                                                        : ""
    //                            , monitorItem.IsAvailable ? ""
    //                                                : "[Not Available] @ {0}\n"
    //                                                .FormatString(monitorItem.AvailabilityLastModified.Value.ToLocalTime().ToRelativeDateString(true))
    //                             , monitorItem.StateLastModified.Value.ToLocalTime().ToRelativeDateString(false)
    //                            );
    //                pulsewayGroup.Items.Add(
    //                    new SimpleItem(title, message, style)
    //                    );
    //            }

    //            pulsewayGroups.Add(pulsewayGroup);
    //        }

    //        return pulsewayGroups;
    //    }
    //    */
    //    public override string GetPluginName()
    //    {
    //        return "Foreshow SCOM Plugin";
    //    }

    //    public override string GetPluginDescription()
    //    {
    //        return "Foreshow Plugin for SCOM";
    //    }
    //}
}