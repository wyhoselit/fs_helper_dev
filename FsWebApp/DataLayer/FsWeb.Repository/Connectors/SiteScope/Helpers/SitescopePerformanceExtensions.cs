using System;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.SiteScope.Model;
using FsWeb.Models;

namespace FsWeb.Repository.SiteScope.Helpers
{
    public static class SitescopePerformanceExtensions
    {
        public static FsDbPerformanceList ToFsDbPerformanceList(
            this SiteScopePerformanceDataViews perfViews,
            SitescopeConnectorConfiguration config)
        {
            if (perfViews.IsNull())
            {
                return null;
            }
            var perfList = new FsDbPerformanceList();
            if (perfViews.Any())
            {
                perfList.AddRange(perfViews.Select(s => s.ToFsDbPerformance(config)));
            }
            return perfList;
        }

        public static FsDbPerformance ToFsDbPerformance(
            this SiteScopePerformanceDataView perfDataView,
            SitescopeConnectorConfiguration config)
        {
            if (perfDataView == null) return new FsDbPerformance();

            var valueObject = string.Empty;
            var value = perfDataView.Value.TryGetDouble();
            if (value.Equals(double.MinValue))
            {
                valueObject = ";" + perfDataView.Value;
                value = -9999;
            }
            //update performanceView.html
            return new FsDbPerformance
            {
                //Guid = perfDataView.ManagedEntityId,
                //IsAvailable = perfDataView.EntityIsAvailable,
                //InMaintenance = perfDataView.EntityInMaintenanceMode,
                Group = perfDataView.GroupName,
                DisplayName = perfDataView.MonitorName + ";" + perfDataView.MonitorTargetName,
                //AlertState = perfDataView.EntityHealthState.ToAlertState(),
                HostAlias = perfDataView.MonitorTargetName, //.RegReplace(@"\..*", ""),
                FullName = perfDataView.MonitorTargetName
                           + ";" + perfDataView.MonitorTargetIp
                           + ";" + perfDataView.MonitorName,
                MonitorName = perfDataView.MonitorName + ";" + perfDataView.MonitorType,
                //Description = perfDataView.EntityFullName + " " + perfDataView.RuleDescription,
                Host = perfDataView.MonitorTargetName,
                HostPath = perfDataView.MonitorName + @";" + perfDataView.MonitorTargetName,
                Value = value,
                ObjectName =
                    perfDataView.CounterName + valueObject,
                ModificationTime = perfDataView.UpdateTime,
                UpdateTime = DateTime.Now,
                SourceConnector = "SitescopeRepo." + config.ConfigId()
            };
        }
    }
}