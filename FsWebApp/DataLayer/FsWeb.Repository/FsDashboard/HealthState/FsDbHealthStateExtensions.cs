using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Statistics;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using log4net;

namespace FsWeb.Repository.FsDashboard.HealthState
{

    #region

    #endregion

    public static class FsDbHealthStateExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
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
                healthStateViews.GroupBy(g => new {g.HostAlias})
                    .Select(
                        g =>
                            new FsGroupByView
                            {
                                GroupByName = g.Key.HostAlias,
                                AlertState = (int) g.Min(s => s.AlertState),
                                AlertStateColor = g.OrderBy(o => o.AlertState).First().AlertStateColor,
                                HealthState = (int) g.Min(s => s.HealthState),
                                HealthStateColor = g.OrderBy(o => o.HealthState).First().HealthStateColor,
                                ModificationTime = g.Max(m => m.ModificationTime),
                                TotalCount = g.Count(),
                                InMaintenance = g.Any(s => s.InMaintenance.Value),
                                MaintenanceCount = g.Count(s => s.InMaintenance.Value),
                                HealthStateView = g.OrderBy(o => o.MonitorName).ToList()
                            })
                    .ToList();
            return group;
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
        public static HealthStateSummary GetHealthStateSummary(this IEnumerable<AlertState?> healthState)
        {
            healthState = healthState.ToList();
            if (healthState.IsNull() || !healthState.Any()) return new HealthStateSummary();

            try
            {
                var summary = new HealthStateSummary
                {
                    TotalCount = healthState.Count(),
                    CriticalCount =
                    healthState.Count(s => s == AlertState.Critical),
                    WarningCount =
                    healthState.Count(s => s == AlertState.Warning),
                    InformationCount =
                    healthState.Count(s => s == AlertState.Information),
                    OffLineCount =
                    healthState.Count(s => s == AlertState.OffLine || s == AlertState.Critical),
                    OnLineCount =
                    healthState.Count(
                        s =>
                            s == AlertState.OnLine || s == AlertState.Information),
                    UnKnownCount =
                    healthState.Count(s => s==null || s == AlertState.Unknown)
                };
                return summary;
            }
            catch (Exception exp)
            {
                Logger.Error("GetHealthStateSummary: Error", exp);
                return new HealthStateSummary();
            }
            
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
        public static List<FsHealthStateView> ToFsHealthStateViews(this FsDbHealthStateList stateList)
        {
            try
            {
                if (stateList == null) return new List<FsHealthStateView>();

                return stateList.Select(s => s.ToFsHealthStateView()).ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("ToFsHealthStateViews Error", exp);
                return new List<FsHealthStateView>();
            }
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
        public static FsHealthStateView ToFsHealthStateView(this FsDbHealthState healthState)
        {
            try
            {
                if (healthState.IsNull()) return new FsHealthStateView();

                var config = FsDashboardRepository.FsDbConfig;

                var alertColor = config.ContainsKey(AlertState.Unknown + "Color")
                    ? config[AlertState.Unknown + "Color"]
                    : Color.Gray.HtmlColor();
                if (healthState.AlertState.HasValue)
                {
                    try
                    {
                        alertColor = config[healthState.AlertState.Value + "Color"];
                    }
                    catch (Exception)
                    {
                        Logger.Warn("ToFsHealthStateView: alertStateColor not set: " + healthState.AlertState.Value);
                    }
                }
                var healthColor = config.ContainsKey(AlertState.Unknown + "Color")
                    ? config[AlertState.Unknown + "Color"]
                    : Color.Gray.HtmlColor();
                if (healthState.HealthState.HasValue)
                {
                    try
                    {
                        healthColor = config[healthState.HealthState.Value + "Color"];
                    }
                    catch (Exception)
                    {
                        Logger.Warn("ToFsHealthStateView: healthStateColor not set: " + healthState.HealthState.Value);
                    }
                }
                return new FsHealthStateView
                {
                    Group = healthState.Group,
                    AlertState =
                        healthState.AlertState.HasValue
                            ? (int) healthState.AlertState.Value
                            : (int) AlertState.Unknown,
                    AlertStateDesc = healthState.AlertState?.ToString() ?? string.Empty,
                    AlertStateColor = alertColor,
                    HealthState =
                        healthState.AlertState.HasValue
                            ? (int) healthState.AlertState.Value
                            : (int) AlertState.Unknown,
                    HealthStateDesc = healthState.HealthState?.ToString() ?? string.Empty,
                    HealthStateColor = healthColor,
                    Value =
                        healthState.HealthState.HasValue
                            ? (int) healthState.HealthState.Value
                            : (int) AlertState.Unknown,
                    Description = healthState.Description,
                    DisplayName = healthState.DisplayName,
                    Host = healthState.Host,
                    FullName = healthState.FullName,
                    HostAlias = healthState.HostAlias,
                    HostPath = healthState.HostPath,
                    IsAvailable = healthState.IsAvailable,
                    IsAvailableColor =
                        healthState.IsAvailable.HasValue
                            ? (healthState.IsAvailable.Value
                                ? config[AlertState.OnLine + "Color"]
                                : config["notAvailableColor"]
                                )
                            : config[AlertState.Unknown + "Color"],
                    InMaintenance = healthState.InMaintenance,
                    InMaintenanceColor =
                        healthState.InMaintenance.HasValue
                            ? (healthState.InMaintenance.Value
                                ? config["MaintenanceColor"]
                                : config[AlertState.OnLine + "Color"]
                                )
                            : config[AlertState.Unknown + "Color"],
                    IsHidden = false,
                    ModificationTime = healthState.ModificationTime,
                    UpdateTime = healthState.UpdateTime,
                    RawData = healthState.RawData,
                    MonitorName = healthState.RuleName,
                    Url = healthState.Url,
                    SourceConnector = healthState.SourceConnector
                };
            }
            catch (Exception exp)
            {
                //Logger.Error("config: " + config.ToJson());
                Logger.Error("healthState: " + healthState.ToJson());
                Logger.Error("ToFsHealthStateView Error", exp);
                return new FsHealthStateView();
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
                if (filter.IsEmpty || filter.Equals(new FsDbHealthStateFilter()) || stateList.IsNull() ||
                    !stateList.Any())
                {
                    return stateList;
                }

                var filterState = stateList.ToList();
                if (!filter.Search.IsEmpty())
                {
                    //apply search;
                    filterState =
                        filterState.Where(
                            s =>
                                s.Group.StringFilter(filter.Search, filter.SplitBy)
                                || s.DisplayName.StringFilter(filter.Search, filter.SplitBy)
                                || s.HostAlias.StringFilter(filter.Search, filter.SplitBy)
                                || s.FullName.StringFilter(filter.Search, filter.SplitBy)
                                || s.Host.StringFilter(filter.Search, filter.SplitBy)
                                || s.HostPath.StringFilter(filter.Search, filter.SplitBy)
                                || s.MonitorName.StringFilter(filter.Search, filter.SplitBy)
                                || s.Description.StringFilter(filter.Search, filter.SplitBy)
                                || s.RawData.StringFilter(filter.Search, filter.SplitBy)
                                || s.Url.StringFilter(filter.Search, filter.SplitBy)
                                || s.AlertState.ToString().StringFilter(filter.Search, filter.SplitBy)
                                || s.SourceConnector.StringFilter(filter.Search, filter.SplitBy)).ToList();
                }

                filterState =
                    filterState.Where(
                        s =>
                            s.Group.StringFilter(filter.Group, filter.SplitBy)
                            && s.HostAlias.StringFilter(filter.HostAlias, filter.SplitBy)
                            && s.DisplayName.StringFilter(filter.DisplayName, filter.SplitBy)
                            && s.FullName.StringFilter(filter.FullName, filter.SplitBy)
                            && s.Host.StringFilter(filter.Host, filter.SplitBy)
                            && s.HostPath.StringFilter(filter.HostPath, filter.SplitBy)
                            && s.RuleName.StringFilter(filter.RuleName, filter.SplitBy)
                            && s.Description.StringFilter(filter.Description, filter.SplitBy)
                            && (filter.InMaintenance.IsNull() || s.InMaintenance == filter.InMaintenance)
                            && (filter.IsAvailable.IsNull() || s.IsAvailable == filter.IsAvailable)
                            &&
                            (!s.AlertState.HasValue ||
                             s.AlertState.Value.ToString().StringFilter(filter.AlertFilter, filter.SplitBy))
                            &&
                            (!s.HealthState.HasValue ||
                             s.HealthState.Value.ToString().StringFilter(filter.HealthStateFilter, filter.SplitBy))
                            && s.RawData.StringFilter(filter.RawData, filter.SplitBy)
                            && s.Url.StringFilter(filter.Url, filter.SplitBy)
                            && s.SourceConnector.StringFilter(filter.SourceConnector, filter.SplitBy)
                            && (filter.ModifiDateRange.IsNull() || filter.ModifiDateRange.Includes(s.ModificationTime))
                            && s.ModificationTime.AgeFilter(filter.AgeFilter)
                            && (filter.ValueRange.IsNull() || filter.ValueRange.Includes(s.Value))).ToList();

                return filterState.ToFsDbHealthStateList();
            }
            catch (Exception exp)
            {
                //System.ArgumentNullException: ­

                Logger.Error("FsDbHealthStateList Filter: Error ", exp);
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
        public static FsDbHealthStateList ToFsDbHealthStateList(this IList<FsDbHealthState> list)
        {
            return new FsDbHealthStateList(list);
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

            analysisView.AlertState = healthState
                .OrderBy(o => o!=null ? (int) o.AlertState : (int)AlertState.Unknown)
                .FirstOrDefault().AlertState 
                ?? AlertState.Unknown;
            analysisView.AlertStateColor = config[analysisView.AlertState + "Color"];

            analysisView.HealthState = healthState
                .OrderBy(o => o != null ? (int) o.HealthState: (int)AlertState.Unknown)
                .FirstOrDefault().HealthState
                 ?? AlertState.Unknown;
            analysisView.HealthStateColor = config[analysisView.HealthState + "Color"];

            analysisView.AnalysisValue = healthState.Select(s =>s != null ? (double) s.HealthState : double.NaN).GetAnalysisData();

            analysisView.AnalysisValue.TimeRange =
                DateRange.Range(
                    healthState.OrderBy(t => t.ModificationTime).First().ModificationTime,
                    healthState.OrderBy(t => t.ModificationTime).Last().ModificationTime);
            analysisView.HealthStateSummary = healthState.Select(s => s.HealthState).GetHealthStateSummary();
            analysisView.AlertSummary = healthState.Select(s => s.AlertState).GetHealthStateSummary();

            analysisView.TotalCount = healthState.Count;

            analysisView.FsGroupByViews = healthState.ToFsHealthStateViews().ToGroupByViews();

            analysisView.MaintenanceCount =
                analysisView.FsGroupByViews.Count(m => m.InMaintenance.HasValue && m.InMaintenance.Value);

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
        public static TopNHealthStateAnalysisView ToTopNStateAnalysisView(this FsDbHealthStateList healthState)
        {
            var analysisView = new TopNHealthStateAnalysisView();
            try
            {
                if (healthState.IsNull() || !healthState.Any())
                {
                    return analysisView;
                }
                var config = FsDashboardRepository.FsDbConfig;
                analysisView.HealthStateView = healthState.ToFsHealthStateViews();
                
                analysisView.LastUpdateTime = healthState.Max(t => t.UpdateTime);
                analysisView.LastModificationTime = healthState.Max(t => t.ModificationTime);

                var alertState =
                healthState.Where(a => a.AlertState.HasValue)
                    .OrderBy(o => o.AlertState != null ? (int)o.AlertState.Value : (int) AlertState.Unknown)
                    .FirstOrDefault()?
                    .AlertState  ?? AlertState.Unknown;

                analysisView.AlertState = (double)alertState;
                try
                {
                    analysisView.AlertStateColor = config[alertState + "Color"];
                }
                catch (Exception)
                {
                    Logger.WarnFormat("ToTopNPerfAnalysisView: Alert {0} Color Not Found:", alertState);
                    analysisView.AlertStateColor = config[AlertState.Unknown + "Color"];
                }


                //var alertState = healthState.OrderBy(o => (int)o.AlertState )?.FirstOrDefault()?.AlertState ??
                //                 AlertState.Unknown;
                //analysisView.AlertState = (double)alertState;

                //analysisView.AlertStateColor = config[AlertState.Unknown + "Color"];

                //try
                //{
                //    analysisView.AlertStateColor = config[alertState + "Color"];
                //}
                //catch (Exception)
                //{
                //    Logger.WarnFormat("ToTopNStateAnalysisView: Alert {0} Color Not Found:", alertState);
                //}

                var state = healthState
                            .Where(w => w.HealthState.HasValue)
                            .OrderBy(o => o.HealthState!= null ? (int)o.HealthState : (int)AlertState.Unknown ).FirstOrDefault()?.HealthState ?? AlertState.Unknown;
                analysisView.HealthState = (double)state;

                analysisView.HealthStateColor = config[AlertState.Unknown + "Color"];

                try
                {
                    analysisView.HealthStateColor = config[state + "Color"];
                }
                catch (Exception)
                {
                    Logger.WarnFormat("ToTopNStateAnalysisView: Alert {0} Color Not Found:", state);
                }
                if(healthState.Select(s => s.HealthState).Any())
                {
                    analysisView.AnalysisValue = healthState
                        //.Where(w => w.HealthState.HasValue)
                        .Select(s => (double)s.HealthState.Value)?.GetAnalysisData() ?? new AnalysisValue();
                }
                
                analysisView.TotalCount = healthState.Count;
                analysisView.AnalysisValue.TimeRange =
                    DateRange.Range(
                        healthState.OrderBy(t => t.ModificationTime).First().ModificationTime,
                        healthState.OrderBy(t => t.ModificationTime).Last().ModificationTime);

                analysisView.HealthStateSummary = healthState.Select(s => s.HealthState).GetHealthStateSummary();

                analysisView.AlertSummary = healthState.Select(s => s.AlertState).GetHealthStateSummary();

                analysisView.MaintenanceCount = healthState.Count(m => m.InMaintenance.HasValue && m.InMaintenance.Value);
                analysisView.NotAvailableCount = healthState.Count(a => a.IsAvailable.HasValue && !a.IsAvailable.Value);
                return analysisView;
            }
            catch (Exception exp)
            {

                Logger.Error("ToTopNStateAnalysisView: Error", exp);
                return analysisView;
            }
            
        }
    }
}