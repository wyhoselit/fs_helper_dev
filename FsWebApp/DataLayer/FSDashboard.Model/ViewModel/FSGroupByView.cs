namespace FsDashboard.Model.ViewModel
{
    #region

    using System;
    using System.Collections.Generic;

    using FsDashboard.Model.ViewModel;

    #endregion

    public class FsGroupByView
    {
        public FsGroupByView()
        {
            this.ModificationTime = DateTime.Now;
            this.TotalCount = 0;
            this.MaintenanceCount = 0;
            this.AlertState = 0;
            this.InMaintenance = false;
        }

        public string GroupByName { get; set; }

        public int? AlertState { get; set; }

        public string AlertStateColor { get; set; }

        public DateTime ModificationTime { get; set; }

        public int TotalCount { get; set; }

        public int MaintenanceCount { get; set; }

        public bool? InMaintenance { get; set; }

        public List<FsHealthStateView> HealthStateView { get; set; }

        public List<FsPerformanceView> PerformanceView { get; set; }

        public List<AlertAnalysisView> AlertAnalysisView { get; set; }
    }
}