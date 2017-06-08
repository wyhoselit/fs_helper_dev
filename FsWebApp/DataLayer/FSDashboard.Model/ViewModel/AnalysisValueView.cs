using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel
{
    [Serializable]
    public class AnalysisValueView : AnalysisValue
    {
        public string CompleteCaseColor = string.Empty;
        public string SampleCountColor = string.Empty;
        public string AvgColor { get; set; } = string.Empty;
        public string FirstQuartileColor { get; set; } = string.Empty;
        public string InterQuartileRangeColor { get; set; } = string.Empty;
        public string MaxColor { get; set; } = string.Empty;
        public string MeanColor { get; set; } = string.Empty;
        public string MedianColor { get; set; } = string.Empty;
        public string MinColor { get; set; } = string.Empty;
        public string RangeColor { get; set; } = string.Empty;
        public string StandardDeviationColor { get; set; } = string.Empty;
        public string SumColor { get; set; } = string.Empty;
        public string ThirdQuartileColor { get; set; } = string.Empty;
    }
}
