using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model.ViewModel
{
    public class AnalysisValueColor
    {
        public string Avg { get; set; } = string.Empty;
        public string FirstQuartile { get; set; } = string.Empty;
        public string InterQuartileRange { get; set; } = string.Empty;
        public string Max { get; set; } = string.Empty;
        public string Mean { get; set; } = string.Empty;
        public string Median { get; set; } = string.Empty;
        public string Min { get; set; } = string.Empty;
        public string Range { get; set; } = string.Empty;
        public string StandardDeviation { get; set; } = string.Empty;
        public string Sum { get; set; } = string.Empty;
        public string ThirdQuartile { get; set; } = string.Empty;

        public string CompleteCase = string.Empty;
        public string SampleCount = string.Empty;
    }
}
