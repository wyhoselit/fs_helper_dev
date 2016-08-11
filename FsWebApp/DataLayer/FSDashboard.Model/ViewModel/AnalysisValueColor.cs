using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model.ViewModel
{
    public class AnalysisValueColor
    {
        public string Avg { get; set; }
        public string FirstQuartile { get; set; }
        public string InterQuartileRange { get; set; }
        public string Max { get; set; }
        public string Mean { get; set; }
        public string Median { get; set; }
        public string Min { get; set; }
        public string Range { get; set; }
        public string StandardDeviation { get; set; }
        public string Sum { get; set; }
        public string ThirdQuartile { get; set; }
            
        public string CompleteCase;
        public string SampleCount;
    }
}
