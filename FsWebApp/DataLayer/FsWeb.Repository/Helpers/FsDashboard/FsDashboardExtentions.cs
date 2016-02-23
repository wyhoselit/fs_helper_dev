// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardExtentions.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard extentions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Helpers.FsDashboard
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository;
    using Foreshow.Helper.Repository.Model;
    using Foreshow.Helper.Statistics;

    using global::FsDashboard.Model;
    using global::FsDashboard.Model.ViewModel;

    using log4net;

    using UnitConversionLib;

    #endregion

    /// <summary>
    ///     The fs dashboard extentions.
    /// </summary>
    public static class FsDashboardExtentions
    {
        public static string GetConfigId(this DbSetting config)
        {
            return "{0}.{1}.{2}".FormatString(
                config.DataSource, 
                config.Database, 
                config.IntegratedSecuity? "Integrated": config.UserName);
        }
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private static ICache _cacheData = new InMemoryCache();


        public static Theme GetTheme(this IWebAppRepository webAppRepo)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    var config = webAppRepo.GetFsDashboardConfig();

                    return new Theme
                    {
                        OnLine = config["OnLineColor"],
                        Critical = config["CriticalColor"],
                        Warning = config["WarningColor"],
                        Unknown = config["Unknown"],
                        Information = config["InformationColor"],
                        OffLine = config["OffLineColor"],
                        ItemForeground = config["ItemForeground"],
                        GagetBackground = config["GagetBackground"],
                        ItemBackground = config["ItemBackground"],
                        Background = config["Background"]
                    };
                },
                    "Theme",
                    TimeSpan.FromSeconds(1)
                );
        }

        public static DashboardConfiguration ToDashboardConfiguration(this IWebAppRepository webAppRepo)
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                                                var config = webAppRepo.GetFsDashboardConfig();

                        return new DashboardConfiguration
                                      {
                                          CacheRepoTime = TimeSpan.FromMinutes(config["RepoCacheMinute"].ToInteger()) ,
                                          CacheFolder = config["CachePath"],
                                          CacheFileName = config["CacheFileName"],
                                      };
                    },
                    "FsDashboardConfig",
                    TimeSpan.FromSeconds(1)
                );
        }


        public static Measurable GetMeasurable(this FsPerformanceView perfView)
        {
            try
            {
                if (!Unit.ArealyRegistered("b"))
                {
                    Unit bit = Unit.CreateNew("b");
                    Unit B = bit * 8;
                    Unit.Register(ref B, "B");
                    Unit Kb = bit * 1000;
                    Unit.Register(ref Kb, "Kb");
                    Unit KB = B * 1000;
                    Unit.Register(ref KB, "KB");

                    Unit Mb = Kb * 1000;
                    Unit.Register(ref Mb, "Mb");

                    Unit MB = KB * 1000;
                    Unit.Register(ref MB, "MB");

                    Unit Gb = Mb * 1000;
                    Unit.Register(ref Gb, "Gb");

                    Unit GB = MB * 1000;
                    Unit.Register(ref GB, "GB");
                }

                if (perfView.Unit.Any() && !Unit.ArealyRegistered(perfView.Unit))
                {
                    Unit.CreateNew(perfView.Unit);
                }

                return Measurable.Parse(perfView.Value + " " + perfView.Unit);
            }
            catch (Exception)
            {
                if (!Unit.ArealyRegistered("#"))
                {
                    Unit.CreateNew("#");
                }
                return Measurable.Parse(perfView.Value + " #");
            }
        }

        public static Measurable GetMeasurable(this FsDbPerformance perfData)
        {
            return (new FsPerformanceView { Unit = perfData.Unit, Value = perfData.Value }.GetMeasurable());
        }

        /// <summary>
        ///     The get alert state color.
        /// </summary>
        /// <param name="state">
        ///     The state.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetAlertStateColor(this AlertState state, DashboardConfiguration config)
        {
            if (state.IsNull())
            {
                return string.Empty;
            }

            switch (state)
            {
                case AlertState.Critical:
                    //return config.AlertStateColor.CriticalColor.HtmlColor();
                case AlertState.OnLine:
                    //return config.AlertStateColor.OnLineColor.HtmlColor();
                case AlertState.Information:
                    //return config.AlertStateColor.InformationColor.HtmlColor();
                case AlertState.OffLine:
                    //return config.AlertStateColor.OffLineColor.HtmlColor();
                case AlertState.Unknown:
                default:
                   return string.Empty;
                //return config.AlertStateColor.Unknown.HtmlColor();
            }
           
        }

        /// <summary>
        ///     The html color.
        /// </summary>
        /// <param name="color">
        ///     The color.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string HtmlColor(this Color color)
        {
            try
            {
                return ColorTranslator.ToHtml(color);
            }
            catch (Exception)
            {
                return color.ToString();
            }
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
        [Obsolete("Please use GetStatusDataItem")]
        public static object GetValue(this TopNHealthStateGroupAnalysisView stateView, FsDashboardQuery dashboardQuery)
        {
            // http://stackoverflow.com/questions/2841585/create-linq-to-entities-orderby-expression-on-the-fly
            try
            {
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
                            stateView.FsGroupByViews.OrderBy(o => (int)o.AlertState)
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
                    return thisVal;
                }

                if (property.Match("HealthStateView") || property.Match("StateSummary"))
                {
                    return stateView.AlertStateSummary.GetPropertyValue(attribute);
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
                return propVal;
            }
            catch (Exception exp)
            {
                Logger.Error(
                    "Get HealthState Analysis View Error. ".Add(
                        "Query: " + dashboardQuery.ToJsonNullIgnore(),
                        exp.Message),
                    exp);
            }

            return String.Empty;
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

        public static Measurable MeasureUnit(this FsPerformanceView perfData)
        {
            try
                {
                    if (!UnitConversionLib.Unit.ArealyRegistered("b"))
                    {
                        Unit bit = UnitConversionLib.Unit.CreateNew("b");
                        Unit B = bit * 8;
                        UnitConversionLib.Unit.Register(ref B, "B");
                        Unit Kb = bit * 1000;
                        UnitConversionLib.Unit.Register(ref Kb, "Kb");
                        Unit KB = B * 1000;
                        UnitConversionLib.Unit.Register(ref KB, "KB");

                        Unit Mb = Kb * 1000;
                        UnitConversionLib.Unit.Register(ref Mb, "Mb");

                        Unit MB = KB * 1000;
                        UnitConversionLib.Unit.Register(ref MB, "MB");

                        Unit Gb = Mb * 1000;
                        UnitConversionLib.Unit.Register(ref Gb, "Gb");

                        Unit GB = MB * 1000;
                        UnitConversionLib.Unit.Register(ref GB, "GB");
                    }

                    if (perfData.Unit.IsNotNull() && !UnitConversionLib.Unit.ArealyRegistered(perfData.Unit))
                    {
                        UnitConversionLib.Unit.CreateNew(perfData.Unit);
                    }
                    if (!double.IsNaN(perfData.Value))
                    {
                        return Measurable.Parse(perfData.Value + " " + perfData.Unit);
                    }
                    return Measurable.Parse(0 +" "+ perfData.Unit);
                }
                catch (Exception exp)
                {
                    //Todo:
                    //                 System.InvalidOperationException: Unit 'Gb' is not convertible to 'MB'
                    //at UnitConversionLib.Measurable.ConvertTo(Unit unt)
                    //at FsDashboard.Repository.Helper.FsDashboardExtentions.<GetTStartTelDataItem>b__13(Measurable m)
                    //at System.Linq.Enumerable.<>c__DisplayClass12`3.<CombineSelectors>b__11(TSource x)
                    //at System.Linq.Enumerable.WhereSelectListIterator`2.MoveNext()
                    //at System.Linq.Enumerable.Sum(IEnumerable`1 source)
                    //at System.Linq.Enumerable.Sum[TSource](IEnumerable`1 source, Func`2 selector)
                    //at FsDashboard.Repository.Helper.FsDashboardExtentions.GetTStartTelDataItem(List`1 perfViews, FsDashboardQuery dashboardQuery)

                    Logger.Error("UnitConversion Error: ".Add(perfData.Value + perfData.Unit, exp.Message), exp);

                    if (!UnitConversionLib.Unit.ArealyRegistered("#"))
                    {
                        UnitConversionLib.Unit.CreateNew("#");
                    }
                     if (!double.IsNaN(perfData.Value))
                    {
                        return Measurable.Parse(perfData.Value + " " + perfData.Unit);
                    }
                    return Measurable.Parse(0 + " #");
                }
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
                            stateView.FsGroupByViews.OrderBy(o => (int)o.AlertState)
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
                    statusItem.Value = stateView.AlertStateSummary.GetPropertyValue(attribute);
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
                    statusDataItem.Value = stateView.HealthStateSummary.GetPropertyValue(attribute);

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
        ///     The get value.
        /// </summary>
        /// <param name="stateView">
        ///     The state view.
        /// </param>
        /// <param name="dashboardQuery">
        ///     The dashboard Query.
        /// </param>
        /// <returns>
        ///     The <see cref="object" />.
        /// </returns>
        [Obsolete("Please use GetStatusDataItem")]
        public static object GetValue(this TopNHealthStateAnalysisView stateView, FsDashboardQuery dashboardQuery)
        {
            // http://stackoverflow.com/questions/2841585/create-linq-to-entities-orderby-expression-on-the-fly
            try
            {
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
                    //var thisType = healthStateView.GetPropertyType(attribute);
                    if (thisVal.IsNotNull() && thisVal is string)
                    {
                        thisVal = thisVal.ReplaceString(dashboardQuery);
                    }

                    return thisVal;
                }

                if (property.Match("HealthStateView") || property.Match("StateSummary"))
                {
                    return stateView.HealthStateSummary.GetPropertyValue(attribute);
                }
                //Other value in first level.
                var propVal = stateView.GetPropertyValue(property);
                if (propVal.IsNotNull() && propVal is string)
                {
                    propVal = propVal.ReplaceString(dashboardQuery);
                }
                return propVal;
            }
            catch (Exception exp)
            {
                Logger.Error(
                    "Get HealthState Analysis View Error. ".Add(
                        "Query: " + dashboardQuery.ToJsonNullIgnore(),
                        exp.Message),
                    exp);
            }

            return String.Empty;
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

        public static FsDbPerformanceList Except(this FsDbPerformanceList perfList, FsDbPerformanceFilter filter)
        {
            //http://stackoverflow.com/questions/853526/using-linq-to-remove-elements-from-a-listt
            return perfList.Except(perfList.Filter(filter)).ToList().ToFsDbPerformanceList();
        }

        /// <summary>
        ///     The filter.
        /// </summary>
        /// <param name="perfList">
        ///     The perf List.
        /// </param>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbPerformanceList Filter(this FsDbPerformanceList perfList, FsDbPerformanceFilter filter)
        {
            try
            {
                if (filter.IsEmpty)
                {
                    return perfList;
                }

                var filterPerf =
                    perfList.Where(
                        s =>
                        (filter.Group.IsNull() || !filter.Group.Any()
                         || filter.Group.Trim().Split(filter.SplitBy).Any(f => s.Group.Match(f)))
                        && (filter.HostAlias.IsNull() || !filter.HostAlias.Any()
                            || filter.HostAlias.Trim().Split(filter.SplitBy).Any(f => s.HostAlias.Match(f)))
                        && (filter.DisplayName.IsNull() || !filter.DisplayName.Any()
                            || filter.DisplayName.Trim().Split(filter.SplitBy).Any(f => s.DisplayName.Match(f)))
                        && (filter.FullName.IsNull() || !filter.FullName.Any()
                            || filter.FullName.Trim().Split(filter.SplitBy).Any(f => s.FullName.Match(f)))
                        && (filter.Host.IsNull() || !filter.Host.Any()
                            || filter.Host.Trim().Split(filter.SplitBy).Any(f => s.Host.Match(f)))
                        && (filter.HostPath.IsNull() || !filter.HostPath.Any()
                            || filter.HostPath.Trim().Split(filter.SplitBy).Any(f => s.HostPath.Match(f)))
                        && (filter.RuleName.IsNull() || !filter.RuleName.Any()
                            || filter.RuleName.Trim().Split(filter.SplitBy).Any(f => s.RuleName.Match(f)))
                        && (filter.Description.IsNull() || !filter.Description.Any()
                            || filter.Description.Trim().Split(filter.SplitBy).Any(f => s.Description.Match(f)))
                        && (filter.InMaintenance.IsNull() || s.InMaintenance == filter.InMaintenance)
                        && (filter.IsAvailable.IsNull() || s.IsAvailable == filter.IsAvailable)
                        && (filter.ObjectName.IsNull() || !filter.ObjectName.Any()
                            || filter.ObjectName.Trim().Split(filter.SplitBy).Any(f => s.ObjectName.Match(f)))
                        // && ( //todo: problem
                        // filter.AlertState.IsNull()
                        // || s.AlertState == filter.AlertState
                        // )
                        && (filter.AlertStateFilter.IsNull() || !filter.AlertStateFilter.Any()
                            || filter.AlertStateFilter.Trim()
                                   .Split(filter.SplitBy)
                                   .Any(f => s.AlertState.ToString().Match(f)))
                        && (filter.RawData.IsNull() || !filter.RawData.Any()
                            || filter.RawData.Trim().Split(filter.SplitBy).Any(f => s.RawData.Match(f)))
                        && (filter.Url.IsNull() || !filter.Url.Any()
                            || filter.Url.Trim().Split(filter.SplitBy).Any(f => s.Url.Match(f)))
                        && (filter.SourceConnector.IsNull() || !filter.SourceConnector.Any()
                            || filter.SourceConnector.Trim().Split(filter.SplitBy).Any(f => s.SourceConnector.Match(f)))
                        && (filter.ModifiDateRange.IsNull() || filter.ModifiDateRange.Includes(s.ModificationTime))
                        && (filter.ValueRange.IsNull() || filter.ValueRange.Includes(s.Value)));
                return filterPerf.ToList().ToFsDbPerformanceList();
            }
            catch (Exception exp)
            {
                Logger.Error("Filter: Error" + exp.Message, exp);
                return new FsDbPerformanceList();
            }
        }

        public static FsDbHealthStateList Except(this FsDbHealthStateList stateList, FsDbHealthStateFilter filter)
        {
            return stateList.Except(stateList.Filter(filter)).ToList().ToFsDbHealthStateList();
        }

        /// <summary>
        ///     The filter.
        /// </summary>
        /// <param name="stateList">
        ///     The state list.
        /// </param>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbHealthStateList Filter(this FsDbHealthStateList stateList, FsDbHealthStateFilter filter)
        {
            try
            {
                //http://stackoverflow.com/questions/853526/using-linq-to-remove-elements-from-a-listt
                if (filter.IsEmpty)
                {
                    return stateList;
                }

                var filterState =
                    stateList.Where(
                        s =>
                        (filter.Group.IsNull() || !filter.Group.Any()
                         || filter.Group.Trim().Split(filter.SplitBy).Any(f => s.Group.Match(f)))
                        && (filter.HostAlias.IsNull() || !filter.HostAlias.Any()
                            || filter.HostAlias.Trim().Split(filter.SplitBy).Any(f => s.HostAlias.Match(f)))
                        && (filter.DisplayName.IsNull() || !filter.DisplayName.Any()
                            || filter.DisplayName.Trim().Split(filter.SplitBy).Any(f => s.DisplayName.Match(f)))
                        && (filter.FullName.IsNull() || !filter.FullName.Any()
                            || filter.FullName.Trim().Split(filter.SplitBy).Any(f => s.FullName.Match(f)))
                        && (filter.Host.IsNull() || !filter.Host.Any()
                            || filter.Host.Trim().Split(filter.SplitBy).Any(f => s.Host.Match(f)))
                        && (filter.HostPath.IsNull() || !filter.HostPath.Any()
                            || filter.HostPath.Trim().Split(filter.SplitBy).Any(f => s.HostPath.Match(f)))
                        && (filter.RuleName.IsNull() || !filter.RuleName.Any()
                            || filter.RuleName.Trim().Split(filter.SplitBy).Any(f => s.RuleName.Match(f)))
                        && (filter.Description.IsNull() || !filter.Description.Any()
                            || filter.Description.Trim().Split(filter.SplitBy).Any(f => s.Description.Match(f)))
                        && (filter.InMaintenance.IsNull() || s.InMaintenance == filter.InMaintenance)
                        && (filter.IsAvailable.IsNull() || s.IsAvailable == filter.IsAvailable)

                        // && ( //todo: problem
                        // filter.AlertState.IsNull()
                        // || s.AlertState == filter.AlertState
                        // )
                        && (filter.AlertStateFilter.IsNull() || !filter.AlertStateFilter.Any()
                            || filter.AlertStateFilter.Trim()
                                   .Split(filter.SplitBy)
                                   .Any(f => s.AlertState.ToString().Match(f)))
                        && (filter.RawData.IsNull() || !filter.RawData.Any()
                            || filter.RawData.Trim().Split(filter.SplitBy).Any(f => s.RawData.Match(f)))
                        && (filter.Url.IsNull() || !filter.Url.Any()
                            || filter.Url.Trim().Split(filter.SplitBy).Any(f => s.Url.Match(f)))
                        && (filter.SourceConnector.IsNull() || !filter.SourceConnector.Any()
                            || filter.SourceConnector.Trim().Split(filter.SplitBy).Any(f => s.SourceConnector.Match(f)))
                        && (filter.ModifiDateRange.IsNull() || filter.ModifiDateRange.Includes(s.ModificationTime))
                        && (filter.ValueRange.IsNull() || filter.ValueRange.Includes(s.Value)));
                return filterState.ToList().ToFsDbHealthStateList();
            }
            catch (Exception exp)
            {
                Logger.Error("Filter: Error" + exp.Message, exp);
                return new FsDbHealthStateList();
            }
        }

        /// <summary>
        ///     The to fs db health state list.
        /// </summary>
        /// <param name="list">
        ///     The list.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbPerformanceList ToFsDbPerformanceList(this IList<FsDbPerformance> list)
        {
            return new FsDbPerformanceList(list);
        }

        /// <summary>
        ///     The to fs db health state list.
        /// </summary>
        /// <param name="list">
        ///     The list.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbHealthStateList ToFsDbHealthStateList(this IList<FsDbHealthState> list)
        {
            return new FsDbHealthStateList(list);
        }

        /// <summary>
        ///     The to top n perf analysis view.
        /// </summary>
        /// <param name="dbPerformance">
        ///     The health state.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="TopNPerfAnalysisView" />.
        /// </returns>
        public static TopNPerfAnalysisView ToTopNPerfAnalysisView(
            this FsDbPerformanceList dbPerformance)
        {
            var config = FsDashboardRepository.FsDbConfig;
            var analysisView = new TopNPerfAnalysisView();
            if (dbPerformance.IsNull() || !dbPerformance.Any())
            {
                return analysisView;
            }
            analysisView.LastUpdateTime = dbPerformance.Max(t => t.ModificationTime);
            analysisView.PerformanceView = dbPerformance.ToFsPerformanceViews();
            var alertState = dbPerformance
                                .Where(a => a.AlertState.HasValue)
                                .OrderBy(o => (int)o.AlertState.Value)
                                .DefaultIfEmpty(new FsDbPerformance(){AlertState = new AlertState()})
                                .First()
                                .AlertState
                ;

            analysisView.AlertState = (double) alertState.Value;
            try
            {
                analysisView.AlertStateColor = config[alertState + "Color"];

            }
            catch (Exception)
            {
                analysisView.AlertStateColor = config[AlertState.Unknown + "Color"];
            }
            

            analysisView.AnalysisValue = dbPerformance.Select(s => s.Value).GetAnalysisData();

            analysisView.TotalCount = dbPerformance.Count;
            analysisView.AnalysisValue.TimeRange = DateRange.Range(
                dbPerformance.OrderBy(t => t.ModificationTime).First().ModificationTime,
                dbPerformance.OrderBy(t => t.ModificationTime).Last().ModificationTime
                );
            //analysisView.HealthStateSummary
            analysisView.MaintenanceCount = dbPerformance
                .Count(m => m.InMaintenance.HasValue && m.InMaintenance.Value );
            return analysisView;
            
        }

        /// <summary>
        ///     The to group by views.
        /// </summary>
        /// <param name="healthStateViews">
        ///     The health state views.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<FsGroupByView> ToGroupByViews(this List<FsHealthStateView> healthStateViews)
        {
            var group =
                healthStateViews.GroupBy(g => new { g.HostAlias })
                    .Select(
                        g =>
                        new FsGroupByView
                            {
                                GroupByName = g.Key.HostAlias,
                                AlertState = (int)g.Min(s => s.AlertState),
                                AlertStateColor = g.OrderBy(o => o.AlertState).First().AlertStateColor,
                                ModificationTime = g.Max(m => m.ModificationTime),
                                TotalCount = g.Count(),
                                InMaintenance = g.Any(s => s.InMaintenance == true),
                                MaintenanceCount = g.Count(s => s.InMaintenance == true),
                                HealthStateView = g.OrderBy(o => o.MonitorName).ToList()
                            })
                    .ToList();
            return group;
        }

        /// <summary>
        ///     The to top n health state group analysis view.
        /// </summary>
        /// <param name="healthState">
        ///     The health state.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="TopNHealthStateGroupAnalysisView" />.
        /// </returns>
        public static TopNHealthStateGroupAnalysisView ToTopNHealthStateGroupAnalysisView(
            this FsDbHealthStateList healthState)
        {
            var analysisView = new TopNHealthStateGroupAnalysisView();
            if (healthState.IsNull() || !healthState.Any())
            {
                return analysisView;
            }
            var config = FsDashboardRepository.FsDbConfig;
            analysisView.LastUpdateTime = healthState.Max(t => t.ModificationTime);

            analysisView.AlertState = healthState.OrderBy(o => (int)o.AlertState).FirstOrDefault().AlertState
                                      ?? AlertState.Unknown;
            analysisView.AlertStateColor = config[analysisView.AlertState+"Color"];
            analysisView.AnalysisValue = healthState.Select(s => (double)s.AlertState).GetAnalysisData();
            analysisView.AnalysisValue.TimeRange =
                DateRange.Range(
                    healthState.OrderBy(t => t.ModificationTime).First().ModificationTime,
                    healthState.OrderBy(t => t.ModificationTime).Last().ModificationTime);
            analysisView.AlertStateSummary = healthState.GetHealthStateSummary();
            analysisView.TotalCount = healthState.Count;

            analysisView.FsGroupByViews = healthState.ToFsHealthStateViews().ToGroupByViews();

            analysisView.MaintenanceCount = analysisView.FsGroupByViews
                .Count(m => m.InMaintenance.HasValue && m.InMaintenance.Value);

            return analysisView;
        }

        /// <summary>
        ///     The to top n state analysis view.
        /// </summary>
        /// <param name="healthState">
        ///     The health state.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="TopNHealthStateAnalysisView" />.
        /// </returns>
        public static TopNHealthStateAnalysisView ToTopNStateAnalysisView(
            this FsDbHealthStateList healthState)
        {
            var analysisView = new TopNHealthStateAnalysisView();
            if (healthState.IsNull() || !healthState.Any())
            {
                return analysisView;
            }
            var config = FsDashboardRepository.FsDbConfig;
            analysisView.HealthStateView = healthState.ToFsHealthStateViews();
            analysisView.LastUpdateTime = healthState.Max(t => t.ModificationTime);

            var alertState = healthState.OrderBy(o => (int)o.AlertState).FirstOrDefault().AlertState;
            analysisView.AlertState = (double)alertState.Value;

            analysisView.AlertStateColor = config[AlertState.Unknown+"Color"];
            
            try
            {
                analysisView.AlertStateColor = config[alertState + "Color"];
            }
            catch (Exception)
            {
            }

            analysisView.AnalysisValue = healthState.Select(s => (double)s.AlertState).GetAnalysisData();
            analysisView.TotalCount = healthState.Count;
            analysisView.AnalysisValue.TimeRange =
                DateRange.Range(
                    healthState.OrderBy(t => t.ModificationTime).First().ModificationTime,
                    healthState.OrderBy(t => t.ModificationTime).Last().ModificationTime);
            analysisView.HealthStateSummary = healthState.GetHealthStateSummary();

            analysisView.MaintenanceCount = healthState.Count(
                m => m.InMaintenance.HasValue && m.InMaintenance.Value);

            return analysisView;
        }

        /// <summary>
        ///     The get health state summary.
        /// </summary>
        /// <param name="healthState">
        ///     The health state.
        /// </param>
        /// <returns>
        ///     The <see cref="HealthStateSummary" />.
        /// </returns>
        public static HealthStateSummary GetHealthStateSummary(this FsDbHealthStateList healthState)
        {
            var summary = new HealthStateSummary
                              {
                                  TotalCount = healthState.Count,
                                  CriticalCount =
                                      healthState.Count(s => s.AlertState == AlertState.Critical),
                                  WarningCount =
                                      healthState.Count(s => s.AlertState == AlertState.Warning),
                                  InformationCount =
                                      healthState.Count(s => s.AlertState == AlertState.Information),
                                  OffLineCount =
                                      healthState.Count(s => s.AlertState == AlertState.OffLine),
                                  OnLineCount =
                                      healthState.Count(s => s.AlertState == AlertState.OnLine),
                                  UnKnownCount =
                                      healthState.Count(s => s.AlertState == AlertState.Unknown)
                              };
            return summary;
        }

        /// <summary>
        ///     The to fs performance views.
        /// </summary>
        /// <param name="perfList">
        ///     The perf list.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<FsPerformanceView> ToFsPerformanceViews(
            this FsDbPerformanceList perfList)
        {
            return perfList.Select(s => s.ToFsPerformanceView()).ToList();
        }

        /// <summary>
        ///     The to fs performance view.
        /// </summary>
        /// <param name="perfData">
        ///     The perf data.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="FsPerformanceView" />.
        /// </returns>
        public static FsPerformanceView ToFsPerformanceView(
            this FsDbPerformance perfData)
        {
            if (perfData.IsNull())
            {
                return new FsPerformanceView();
            }
            try
            {
                var config = FsDashboardRepository.FsDbConfig;
                var alertStateColor = config[AlertState.Unknown + "Color"];
                if (perfData.AlertState.HasValue)
                {
                    try
                    {
                        alertStateColor = config[perfData.AlertState.Value + "Color"];
                    }
                    catch (Exception)
                    {
                    }
                }
                
                return new FsPerformanceView
                           {
                               Group = perfData.Group,
                               AlertState = perfData.AlertState.HasValue ? 
                                                            (int)perfData.AlertState.Value : (int) AlertState.Unknown,
                               AlertStateColor = alertStateColor,
                               Description = perfData.Description,
                               DisplayName = perfData.DisplayName,
                               Host = perfData.Host,
                               FullName = perfData.FullName,
                               HostAlias = perfData.HostAlias,
                               HostPath = perfData.HostPath,
                               IsAvailable = perfData.IsAvailable,
                               InMaintenance = perfData.InMaintenance,
                               ModificationTime = perfData.ModificationTime,
                               RawData = perfData.RawData,
                               MonitorName = perfData.RuleName,
                               IsHidden = false,
                               Url = perfData.Url,
                               Value = perfData.Value,
                               ObjectName = perfData.ObjectName,
                               Unit = perfData.Unit,
                               SourceConnector = perfData.SourceConnector
                           };
            }
            catch (Exception exp)
            {
                Logger.Error("ToFsPerformanceView Error".Add("", perfData.ToJsonNullIgnore(), exp.Message), exp);
            }
            return new FsPerformanceView();
        }

        /// <summary>
        ///     The to fs health state views.
        /// </summary>
        /// <param name="stateList">
        ///     The state list.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<FsHealthStateView> ToFsHealthStateViews(
            this FsDbHealthStateList stateList)
        {
            return stateList.Select(s => s.ToFsHealthStateView()).ToList();
        }

        /// <summary>
        ///     The to fs health state view.
        /// </summary>
        /// <param name="healthState">
        ///     The health state.
        /// </param>
        /// <param name="repo"></param>
        /// <returns>
        ///     The <see cref="FsHealthStateView" />.
        /// </returns>
        public static FsHealthStateView ToFsHealthStateView(
            this FsDbHealthState healthState)
        {
           
            var config = FsDashboardRepository.FsDbConfig;

            var alertStateColor = config[AlertState.Unknown + "Color"];
            if (healthState.AlertState.HasValue)
            {
                try
                {
                    alertStateColor = config[healthState.AlertState.Value + "Color"];
                }
                catch (Exception)
                {
                }
            }
            
             return new FsHealthStateView
                       {
                           Group = healthState.Group,
                           AlertState = healthState.AlertState.HasValue ? (int)healthState.AlertState.Value : (int) AlertState.Unknown,
                           AlertStateColor = alertStateColor,
                           Value = healthState.AlertState.HasValue? (int)healthState.AlertState.Value : (int) AlertState.Unknown,
                           Description = healthState.Description,
                           DisplayName = healthState.DisplayName,
                           Host = healthState.Host,
                           FullName = healthState.FullName,
                           HostAlias = healthState.HostAlias,
                           HostPath = healthState.HostPath,
                           IsAvailable = healthState.IsAvailable,
                           InMaintenance = healthState.InMaintenance,
                           IsHidden = false,
                           ModificationTime = healthState.ModificationTime,
                           RawData = healthState.RawData,
                           MonitorName = healthState.RuleName,
                           Url = healthState.Url,
                           SourceConnector = healthState.SourceConnector
                       };
        }
    }
}