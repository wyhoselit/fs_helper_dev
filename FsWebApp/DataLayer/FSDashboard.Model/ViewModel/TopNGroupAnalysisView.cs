using System;
using System.Collections.Generic;
using System.Data;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel
{

    #region

    #endregion

    [Serializable]
    public class TopNGroupAnalysisView
    {
        private DataTable _topNDataTable = new DataTable();

        public HealthStateSummary AlertSummary = new HealthStateSummary();
        public List<FsGroupByView> FsGroupByViews = new List<FsGroupByView>();

        public dynamic TopNDataTable => _topNDataTable.ToDynamic();

        public List<object> TopNArray { get; set; } = new List<object>();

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


        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}