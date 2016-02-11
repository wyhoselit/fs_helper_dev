namespace FsDashboard.Model.ViewModel
{
    #region

    using System;
    using System.Collections.Generic;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    #endregion

    public class TopNGroupAnalysisView
    {
        public TopNGroupAnalysisView()
        {
            this.AlertStateSummary = new HealthStateSummary();
            this.AlertState = AlertState.Unknown;
            this.TotalCount = 0;
            this.MaintenanceCount = 0;
            this.AnalysisValue = new AnalysisValue
                                {
                                    Avg = 0,
                                    CompleteCase = 0,
                                    FirstQuartile = 0,
                                    Max = 0,
                                    Mean = 0,
                                    Median = 0,
                                    Min = 0,
                                    SampleCount = 0,
                                    StandardDeviation = 0,
                                    Sum = 0,
                                    TimeRange = new DateRange(DateTime.Now, DateTime.Now),
                                    ThirdQuartile = 0
                                };
        }

        public string Title { get; set; }

        public AlertState AlertState { get; set; }

        public string AlertStateColor { get; set; }

        public AnalysisValue AnalysisValue { get; set; }

        public int TotalCount;

        public int MaintenanceCount;

        public HealthStateSummary AlertStateSummary;

        public List<FsGroupByView> FsGroupByViews;

        public DateTime LastUpdateTime { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}