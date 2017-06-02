using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Statistics;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Repository.FsDashboard.HealthState
{
    public static class FsDbhealthStateGroupExtensions
    {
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