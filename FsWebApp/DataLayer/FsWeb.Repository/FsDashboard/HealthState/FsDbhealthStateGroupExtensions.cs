using System;
using System.Collections.Generic;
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
    public static class FsDbhealthStateGroupExtensions
    {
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
        ///     The <see cref="List{T}" />.
        /// </returns>
        public static List<FsGroupByView> ToGroupByViews(this List<FsHealthStateView> healthStateViews)
        {
            try
            {
                var group =
                    healthStateViews.GroupBy(g => new {g.HostAlias})
                        .Select(
                            g =>
                                new FsGroupByView
                                {
                                    GroupByName = g.Key.HostAlias,
                                    AlertState = (int?) g.Min(s => s.AlertState),
                                    AlertStateColor = g.OrderBy(o => o.AlertState).First().AlertStateColor,
                                    HealthState = (int?) g.Min(s => s.HealthState),
                                    HealthStateColor = g.OrderBy(o => o.HealthState).First().HealthStateColor,
                                    ModificationTime = g.Max(m => m.ModificationTime),
                                    TotalCount = g.Count(),
                                    InMaintenance = g.Any(s => s.InMaintenance != null && s.InMaintenance.Value),
                                    MaintenanceCount = g.Count(s => s.InMaintenance != null && s.InMaintenance.Value),
                                    HealthStateView = g.OrderBy(o => o.MonitorName).ToList()
                                })
                        .ToList();
                return group;
            }
            catch (Exception exp)
            {
                Logger.Error($"ToGroupByViews: Error\n{healthStateViews.ToJson()}", exp);
            }
            return new List<FsGroupByView>();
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
                .OrderBy(o => o != null ? (int) o.AlertState : (int) AlertState.Unknown)
                .FirstOrDefault().AlertState
                                      ?? AlertState.Unknown;
            analysisView.AlertStateColor = config[analysisView.AlertState + "Color"];

            analysisView.HealthState = healthState
                .OrderBy(o => o != null ? (int) o.HealthState : (int) AlertState.Unknown)
                .FirstOrDefault().HealthState
                                       ?? AlertState.Unknown;
            analysisView.HealthStateColor = config[analysisView.HealthState + "Color"];

            analysisView.AnalysisValue =
                healthState.Select(s => s != null ? (double) s.HealthState : double.NaN).GetAnalysisData();

            analysisView.AnalysisValue.TimeRange =
                DateRange.Range(
                    healthState.OrderBy(t => t.ModificationTime).First().ModificationTime,
                    healthState.OrderBy(t => t.ModificationTime).Last().ModificationTime);
            analysisView.HealthStateSummary = healthState.Select(s => s.HealthState).GetHealthStateSummary();
            analysisView.AlertSummary = healthState.Select(s => s.AlertState).GetHealthStateSummary();


            analysisView.FsGroupByViews = healthState.ToFsHealthStateViews().ToGroupByViews();

            analysisView.TotalCount = analysisView.FsGroupByViews.Count;
            analysisView.MaintenanceCount =
                analysisView.FsGroupByViews.Count(m => m.InMaintenance.HasValue && m.InMaintenance.Value);

            return analysisView;
        }
    }
}