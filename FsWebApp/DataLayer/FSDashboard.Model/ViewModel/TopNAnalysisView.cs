// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TopNAnalysisView.cs" company="">
//   
// </copyright>
// <summary>
//   The top n analysis view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Model.ViewModel
{
    #region

    using System;
    using System.Collections.Generic;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsDashboard.Model.ViewModel;

    #endregion

    /// <summary>
    ///     The top n analysis view.
    /// </summary>
    public class TopNAnalysisView
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="TopNAnalysisView" /> class.
        /// </summary>
        public TopNAnalysisView()
        {
            this.AlertSummary = new HealthStateSummary();
            this.HealthStateView = new List<FsHealthStateView>();
            this.PerformanceView = new List<FsPerformanceView>();
            this.AlertAnalysisView = new List<AlertAnalysisView>();
            //Fill Default value, else status have problem with double,int,...
            this.AlertState = -1;
            this.MaintenanceCount = 0;
            this.TotalCount = 0;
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
            AnalysisValueColor = new AnalysisValueColor();
            ApiRequestConfig = new ApiRequestConfig();
        }

        /// <summary>
        ///     Gets or sets the title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        ///     Gets or sets the alert state.
        /// </summary>
        public double? AlertState { get; set; }

        /// <summary>
        ///     Gets or sets the alert state color.
        /// </summary>
        public string AlertStateColor { get; set; }

        /// <summary>
        ///     Gets or sets the maintenance count.
        /// </summary>
        public int MaintenanceCount { get; set; }

        /// <summary>
        ///     Gets or sets the total count.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        ///     The health state summary.
        /// </summary>
        public HealthStateSummary AlertSummary;

        /// <summary>
        ///     Gets or sets the analysis value.
        /// </summary>
        public AnalysisValue AnalysisValue { get; set; }

        public AnalysisValueColor AnalysisValueColor { get; set; }
        /// <summary>
        ///     Gets or sets the health state view.
        /// </summary>
        public List<FsHealthStateView> HealthStateView { get; set; }

        /// <summary>
        ///     Gets or sets the performance view.
        /// </summary>
        public List<FsPerformanceView> PerformanceView { get; set; }


        public List<object> TopNArray { get; set; } 
        /// <summary>
        ///     Gets or sets the alert analysis view.
        /// </summary>
        public List<AlertAnalysisView> AlertAnalysisView { get; set; }

        public DateTime LastModificationTime { get; set; }

        public DateTime LastUpdateTime { get; set; }

        public ApiRequestConfig ApiRequestConfig { get; set; }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}