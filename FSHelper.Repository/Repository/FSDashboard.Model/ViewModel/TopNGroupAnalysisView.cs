using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model
{
    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    public class TopNGroupAnalysisView
    {
        public TopNGroupAnalysisView()
        {
            AlertStateSummary = new AlertStateSummary();
            AlertState = AlertState.Unknown;
            TotalCount = 0;
            MaintenanceCount = 0;
            AnalysisValue = new AnalysisValue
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
                                    ThirdQuartile = 0,
                                };
        }

        public string Title { get; set; }

        public AlertState AlertState { get; set; }
        public string AlertStateColor { get; set; }

        public AnalysisValue AnalysisValue { get; set; }

        public int TotalCount;

        public int MaintenanceCount;

        public AlertStateSummary AlertStateSummary;

        public List<FsGroupByView> FsGroupByViews;

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}
