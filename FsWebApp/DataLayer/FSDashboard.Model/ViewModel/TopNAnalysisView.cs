// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TopNAnalysisView.cs" company="">
//   
// </copyright>
// <summary>
//   The top n analysis view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel
{

    #region

    #endregion

    /// <summary>
    ///     The top n analysis view.
    /// </summary>
    [Serializable]
    public class TopNAnalysisView
    {
        private DataTable _topNDataTable = new DataTable();

        /// <summary>
        ///     The health state summary.
        /// </summary>
        public HealthStateSummary AlertSummary = new HealthStateSummary();

        public HealthStateSummary HealthStateSummary = new HealthStateSummary();

        /// <summary>
        ///     Initializes a new instance of the <see cref="TopNAnalysisView" /> class.
        /// </summary>
        /// <summary>
        ///     Gets or sets the title.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the alert state.
        /// </summary>
        public double? AlertState { get; set; } = 100;

        /// <summary>
        ///     Gets or sets the alert state color.
        /// </summary>
        public string AlertStateColor { get; set; } = string.Empty;

        public virtual string AlertStateTextColor
        {
            get
            {
                if (AlertStateColor.IsEmpty()) return string.Empty;
                return AlertStateColor.ToInvertColor();
            }
        }

        public double? HealthState { get; set; } = 100;
        public string HealthStateColor { get; set; } = string.Empty;

        public virtual string HealthStateTextColor
        {
            get
            {
                if (HealthStateColor.IsEmpty()) return string.Empty;
                return HealthStateColor.ToInvertColor();
            }
        }

        /// <summary>
        ///     Gets or sets the maintenance count.
        /// </summary>
        public int MaintenanceCount { get; set; } = 0;

        public int NotAvailableCount { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the total count.
        /// </summary>
        public int TotalCount { get; set; } = 0;

        /// <summary>
        ///     Gets or sets the analysis value.
        /// </summary>
        public AnalysisValue AnalysisValue { get; set; } = new AnalysisValue();

        public AnalysisValueView AnalysisValueView { get; set; } = new AnalysisValueView();

        /// <summary>
        ///     Gets or sets the health state view.
        /// </summary>
        public List<FsHealthStateView> HealthStateView { get; set; } = new List<FsHealthStateView>();

        /// <summary>
        ///     Gets or sets the performance view.
        /// </summary>
        public List<FsPerformanceView> PerformanceView { get; set; } = new List<FsPerformanceView>();

        public List<object> TopNArray { get; set; } = new List<object>();
        //public List<object> TopNDataTable
        //{
        //    get
        //    {
        //        return _topNDataTable.ToDynamic();
        //    }
        //    set
        //    {

        //    }
        //}
        public dynamic TopNDataTable => _topNDataTable.ToDynamic();

        /// <summary>
        ///     Gets or sets the alert analysis view.
        /// </summary>
        public List<AlertAnalysisView> AlertAnalysisView { get; set; } = new List<AlertAnalysisView>();

        public DateTime LastModificationTime { get; set; }

        public string LastModificationTimeDisplay
            => $"{LastModificationTime.ToString("HH:mm")} ({LastModificationTime.ToRelativeShortString()})";

        public DateTime LastUpdateTime { get; set; } = DateTime.Now;

        public string LastUpdateTimeDisplay
            => $"{LastUpdateTime.ToString("HH:mm")} ({LastUpdateTime.ToRelativeShortString()})";

        public ApiRequestConfig ApiRequestConfig { get; set; } = new ApiRequestConfig();

        public virtual DataTable SetTopNDataTable(DataTable dt)
        {
            if (dt != null)
                _topNDataTable = dt;
            return _topNDataTable;
        }

        public virtual DataTable MergeTopNDataTable(DataTable dt)
        {
            if (dt != null)
                _topNDataTable.Merge(dt);
            return _topNDataTable;
        }

        public virtual DataTable GetTopNDataTable()
        {
            return _topNDataTable;
        }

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