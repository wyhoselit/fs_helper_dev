using System;
using System.Collections.Generic;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel
{

    #region

    #endregion

    [Serializable]
    public class TopNGroupAnalysisView
    {
        public HealthStateSummary AlertSummary = new HealthStateSummary();
        public List<FsGroupByView> FsGroupByViews = new List<FsGroupByView>();
        public HealthStateSummary HealthStateSummary = new HealthStateSummary();
        public int MaintenanceCount = 0;
        public int TotalCount = 0;
        public string Title { get; set; } = string.Empty;
        public AlertState AlertState { get; set; } = AlertState.Unknown;
        public string AlertStateColor { get; set; } = string.Empty;
        public AlertState HealthState { get; set; } = AlertState.Unknown;
        public string HealthStateColor { get; set; } = string.Empty;
        public AnalysisValue AnalysisValue { get; set; } = new AnalysisValue();
        public DateTime LastUpdateTime { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}