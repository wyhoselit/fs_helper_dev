using System;
using System.Collections.Generic;

namespace FsDashboard.Model.ViewModel
{

    #region

    #endregion

    [Serializable]
    public class FsGroupByView
    {
        public int Row { get; set; }
        public string GroupByName { get; set; } = string.Empty;
        public int? AlertState { get; set; } = 0;
        public string AlertStateColor { get; set; } = string.Empty;
        public int? HealthState { get; set; } = 0;
        public string HealthStateColor { get; set; } = string.Empty;
        public DateTime ModificationTime { get; set; } = DateTime.Now;
        public int TotalCount { get; set; } = 0;
        public int MaintenanceCount { get; set; } = 0;
        public bool? InMaintenance { get; set; } = false;
        public List<FsHealthStateView> HealthStateView { get; set; } = new List<FsHealthStateView>();
        public List<FsPerformanceView> PerformanceView { get; set; } = new List<FsPerformanceView>();
        public List<AlertAnalysisView> AlertAnalysisView { get; set; } = new List<AlertAnalysisView>();
    }
}