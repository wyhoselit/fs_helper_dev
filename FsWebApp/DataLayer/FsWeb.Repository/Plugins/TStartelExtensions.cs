namespace FsWeb.Repository.Plugins
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FsWeb.Repository.FsDashboard.Performance;
    using FsWeb.Repository.Helpers.FsDashboard;

    using global::FsDashboard.Model;
    using global::FsDashboard.Model.ViewModel;

    using log4net;

    #endregion

    public static class TStartelExtensions
    {

        public static FsDbHealthStateFilter GetFsDbHealthStateFilter(this FsDashboardQuery dashboardQuery)
        {
            //http://stackoverflow.com/questions/824802/c-how-to-get-all-public-both-get-and-set-string-properties-of-a-type
            var filter = new FsDbHealthStateFilter();
            filter.MonitorName = dashboardQuery.GetQueryValue("servicename|rulename:");
            filter.HostAlias = dashboardQuery.GetQueryValue("alias|a");

            PropertyInfo[] properties =
                typeof(FsDbHealthStateFilter).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo p in properties)
            {
                // Only work with strings
                if (p.PropertyType != typeof(string))
                {
                    continue;
                }

                // If not writable then cannot null it; if not readable then cannot check it's value
                if (!p.CanWrite || !p.CanRead)
                {
                    continue;
                }

                MethodInfo mget = p.GetGetMethod(false);
                MethodInfo mset = p.GetSetMethod(false);

                // Get and set methods have to be public
                if (mget == null)
                {
                    continue;
                }
                if (mset == null)
                {
                    continue;
                }
                var queryValue = dashboardQuery.GetQueryValue(p.Name);
                if (queryValue.IsEmpty())
                {
                    continue;
                }
                p.SetValue(filter, queryValue);
            }

            return filter;
        }

        public static FsDbPerformanceFilter GetFsDbPerformanceFilter(this FsDashboardQuery dashboardQuery)
        {
            //http://stackoverflow.com/questions/824802/c-how-to-get-all-public-both-get-and-set-string-properties-of-a-type
            var filter = new FsDbPerformanceFilter();
            filter.MonitorName = dashboardQuery.GetQueryValue("servicename|rulename:");
            filter.HostAlias = dashboardQuery.GetQueryValue("alias|a");

            PropertyInfo[] properties =
                typeof(FsDbPerformanceFilter).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo p in properties)
            {
                // Only work with strings
                if (p.PropertyType != typeof(string))
                {
                    continue;
                }

                // If not writable then cannot null it; if not readable then cannot check it's value
                if (!p.CanWrite || !p.CanRead)
                {
                    continue;
                }

                MethodInfo mget = p.GetGetMethod(false);
                MethodInfo mset = p.GetSetMethod(false);

                // Get and set methods have to be public
                if (mget == null)
                {
                    continue;
                }
                if (mset == null)
                {
                    continue;
                }
                var queryValue = dashboardQuery.GetQueryValue(p.Name);
                if (queryValue.IsEmpty())
                {
                    continue;
                }
                p.SetValue(filter, queryValue);
            }

            return filter;
        }

        public static object ReplaceString(this object obj, FsDashboardQuery dashboardQuery)
        {
            try
            {
                if (obj.IsNull())
                {
                    return null;
                }
                if (dashboardQuery.ReplaceDictionary.IsNull())
                {
                    return obj;
                }
                if (obj is string)
                {
                    return obj.ToString().MultipleReplace(dashboardQuery.ReplaceDictionary);
                }
                return obj;
            }
            catch (Exception exp)
            {
                Logger.Warn("Replace Error".Add(obj.ToString(), exp.Message));
                return obj;
            }
        }

        /// <summary>
        ///     The fs dashboard filter.
        /// </summary>
        /// <param name="query">
        ///     The query.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        public static T FsDashboardFilter<T>(this FsDashboardQuery dashBoardQuery) where T : class
        {
            var thisT = (T)Activator.CreateInstance(typeof(T), null);
            var query = dashBoardQuery.Query;
            // Logger.Debug("FsDashboardFilter Query String:" + query);
            if (query.IsEmpty())
            {
                return thisT;
            }

            if (!query.Contains("?"))
            {
                return thisT;
            }

            if (query.GetController() == DashboardController.HealthState)
            {
                return dashBoardQuery.GetFsDbHealthStateFilter() as T;
            }

            if (query.GetController() == DashboardController.Performance)
            {
                return dashBoardQuery.GetFsDbPerformanceFilter() as T;
            }
            return thisT;
        }

        public static StatusDataItem GetTStartTelDataItem(
            this List<FsPerformanceView> perfViews,
            FsDashboardQuery dashboardQuery)
        {
            var statusItem = new StatusDataItem { Value = -1 };
            // http://stackoverflow.com/questions/2841585/create-linq-to-entities-orderby-expression-on-the-fly
            try
            {
                if (perfViews.IsNull() || !perfViews.Any())
                {
                    return statusItem;
                }
                statusItem.TimeStamp = perfViews.Max(s => s.ModificationTime);

                var queryValue = dashboardQuery.Query.GetFsDbProperty();
                var property = queryValue.GetFileNameWithoutExtension();
                var attribute = queryValue.Extension().TrimStart('.');

                //Todo: cannot get these value?
                switch (property)
                {
                    case "TotalAvgCpu":
                        var totalAvg =
                            perfViews.Where(i => i.ObjectName.Contains("idle")).Select(s => 100 - s.Value).ToList();
                        totalAvg.AddRange(
                            perfViews.Where(w => w.ObjectName.Contains("5_min_avg_Load#0")).Select(s => s.Value));
                        if (totalAvg.Any())
                        {
                            statusItem.Value = totalAvg.Average();
                        }

                        break;
                    case "TotalAvgMemory":
                        double totalPercent =
                            perfViews.Where(w => w.ObjectName.Contains("#0"))
                                .Sum(s => s.Value)
                                .Percent(perfViews.Where(w => w.ObjectName.Contains("#4")).Sum(a => a.Value));
                        if (totalPercent.IsNotNull() || !double.IsNaN(totalPercent))
                        {
                            statusItem.Value = totalPercent;
                        }

                        break;
                    case "TotalAvgDisk":
                        try
                        {
                            var diskTotal =
                                perfViews.Where(w => w.ObjectName.Contains("#4") && w.Unit.Contains("Gb"))
                                    .Select(s => s.Value * 125)
                                    .ToList();
                            diskTotal.AddRange(
                                perfViews.Where(w => w.ObjectName.Contains("#4") && w.Unit.Contains("MB"))
                                    .Select(s => s.Value));
                            var diskUsage =
                                perfViews.Where(w => w.ObjectName.Contains("#0") && w.Unit.Contains("Gb"))
                                    .Select(s => s.Value * 125)
                                    .ToList();
                            diskUsage.AddRange(
                                perfViews.Where(w => w.ObjectName.Contains("#0") && w.Unit.Contains("MB"))
                                    .Select(s => s.Value));
                            if (diskTotal.Any())
                            {
                                var usagePercent = diskUsage.Sum(m => m).Percent(diskTotal.Sum(m => m));
                                if (attribute.Equals("DisplayName"))
                                {
                                    statusItem.Value = usagePercent.ToString("##") + "%";
                                }
                                else
                                {
                                    statusItem.Value = usagePercent;
                                }
                            }
                        }
                        catch (Exception exp)
                        {
                            Logger.Error(
                                "Disk convert error: ".Add(
                                    perfViews.Where(w => w.ObjectName.Contains("#4") || w.ObjectName.Contains("#1"))
                                        .Select(s => new { s.ObjectName, MeasureUnit = s.MeasureUnit(), s.Description })
                                        .Take(10)
                                        .ToJsonNullIgnore()),
                                exp);
                        }

                        break;
                }
                //Logger.Debug(dashboardQuery.Query.Add(
                //    " = "+ statusItem.Value
                //    ));
                return statusItem;
            }
            catch (Exception exp)
            {
                Logger.Error(
                    "GetTStartTelDataItem Error. ".Add("Query: " + dashboardQuery.ToJsonNullIgnore(), exp.Message),
                    exp);
            }

            return statusItem;
        }

        /// <summary>
        ///     The get value.
        /// </summary>
        /// <param name="stateView">
        ///     The state view.
        /// </param>
        /// <param name="dashboardQuery">
        ///     The dashboard query.
        /// </param>
        /// <returns>
        ///     The <see cref="object" />.
        /// </returns>
        public static StatusDataItem GetStatusDataItem(
            this TopNHealthStateGroupAnalysisView stateView,
            FsDashboardQuery dashboardQuery)
        {
            var statusItem = new StatusDataItem { Value = -1 };
            // http://stackoverflow.com/questions/2841585/create-linq-to-entities-orderby-expression-on-the-fly
            try
            {
                statusItem.TimeStamp = stateView.FsGroupByViews.Max(f => f.HealthStateView.Max(s => s.ModificationTime));

                var queryValue = dashboardQuery.Query.GetFsDbProperty();
                var property = queryValue.GetFileNameWithoutExtension();
                var attribute = queryValue.Extension().TrimStart('.');

                if (property.Match(@"Top\[\d+\]"))
                {
                    var healthStateView = new FsHealthStateView();
                    var id = (int)property.RegReplace(@"Top\[(\d+)\]\[(\d+)\]", "$1").ToInt32();

                    var subId = (int)property.RegReplace(@"Top\[(\d+)\]\[(\d+)\]", "$2").ToInt32();
                    try
                    {
                        healthStateView =
                            stateView.FsGroupByViews.OrderBy(o => (int)o.HealthState)
                                .ThenByDescending(t => t.ModificationTime)
                                .ElementAt(id)
                                .HealthStateView.ElementAt(subId) ?? new FsHealthStateView();
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    var thisVal = healthStateView.GetPropertyValue(attribute);
                    thisVal = thisVal.ReplaceString(dashboardQuery);
                    statusItem.Value = thisVal;
                    statusItem.TimeStamp = healthStateView.ModificationTime;
                    return statusItem;
                }

                if (property.Match("HealthStateView") || property.Match("StateSummary"))
                {
                    statusItem.Value = stateView.HealthStateSummary.GetPropertyValue(attribute);
                    return statusItem;
                }

                //Other value in first level.
                var propVal = stateView.GetPropertyValue(property);
                propVal = propVal.ReplaceString(dashboardQuery);
                //Todo: cannot get these value?
                switch (property)
                {
                    case "MaintenanceCount":
                        propVal = stateView.MaintenanceCount;
                        break;
                    case "TotalCount":
                        propVal = stateView.TotalCount;
                        break;
                }
                statusItem.Value = propVal;
                return statusItem;
            }
            catch (Exception exp)
            {
                Logger.Error(
                    "Get HealthState Analysis View Error. ".Add(
                        "Query: " + dashboardQuery.ToJsonNullIgnore(),
                        exp.Message),
                    exp);
            }

            return statusItem;
        }

        public static StatusDataItem GetStatusDataItem(
            this TopNHealthStateAnalysisView stateView,
            FsDashboardQuery dashboardQuery)
        {
            // http://stackoverflow.com/questions/2841585/create-linq-to-entities-orderby-expression-on-the-fly
            var statusDataItem = new StatusDataItem { Value = -1 };

            try
            {
                if (stateView.HealthStateView.IsNull() || !stateView.HealthStateView.Any())
                {
                    return statusDataItem;
                }

                statusDataItem.TimeStamp = stateView.HealthStateView.Max(s => s.ModificationTime);

                var queryValue = dashboardQuery.Query.GetFsDbProperty();
                var property = queryValue.GetFileNameWithoutExtension();
                var attribute = queryValue.Extension().TrimStart('.');

                if (property.Match(@"Top\[\d+\]"))
                {
                    var healthStateView = new FsHealthStateView();
                    try
                    {
                        var id = (int)property.RegReplace(@".*\[(\d+)\]", "$1").ToInt32();

                        healthStateView =
                            stateView.HealthStateView.OrderBy(o => (int)o.AlertState)
                                .ThenByDescending(t => t.ModificationTime)
                                .ElementAt(id) ?? new FsHealthStateView();
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    var thisVal = healthStateView.GetPropertyValue(attribute);
                    thisVal = thisVal.ReplaceString(dashboardQuery);
                    statusDataItem.Value = thisVal;
                    //statusDataItem.ItemType = healthStateView.GetPropertyType(attribute);
                    statusDataItem.TimeStamp = healthStateView.ModificationTime;

                    return statusDataItem;
                }

                if (property.Match("HealthStateView") || property.Match("StateSummary"))
                {
                    statusDataItem.Value = stateView.AlertSummary.GetPropertyValue(attribute);

                    return statusDataItem;
                }
                //Other value in first level.
                var propVal = stateView.GetPropertyValue(property);
                if (propVal.IsNotNull() && propVal is string)
                {
                    propVal = propVal.ReplaceString(dashboardQuery);
                }
                statusDataItem.Value = propVal;
                return statusDataItem;
            }
            catch (Exception exp)
            {
                Logger.Error(
                    "Get HealthState Analysis View Error. ".Add(
                        "Query: " + dashboardQuery.ToJsonNullIgnore(),
                        exp.Message),
                    exp);
            }

            return statusDataItem;
        }

        /// <summary>
        ///     The get controller.
        /// </summary>
        /// <param name="query">
        ///     The query.
        /// </param>
        /// <returns>
        ///     The <see cref="DashboardController" />.
        /// </returns>
        public static DashboardController GetController(this string query)
        {
            string path = query;
            if (path.Contains("?"))
            {
                path = query.Substring(0, query.IndexOf("?"));
            }

            var s = string.Empty;
            if (path.StartsWith("/"))
            {
                s = path.Split("/")[1];
            }
            else
            {
                s = path.Split("/")[0];
            }

            try
            {
                DashboardController controller = (DashboardController)Enum.Parse(typeof(DashboardController), s);
                return controller;
            }
            catch (Exception)
            {
                return DashboardController.Unknown;
            }
        }

        /// <summary>
        ///     The get fs db property.
        /// </summary>
        /// <param name="query">
        ///     The query.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetFsDbProperty(this string query)
        {
            string path = query;
            if (path.Contains("?"))
            {
                path = query.Substring(0, query.IndexOf("?"));
            }

            return path.GetFileName(@"/");
        }

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
    }
}