using System;

namespace FsDashboard.Model.ViewModel
{
    [Serializable]
    public class AlertAnalysisView
    {
        
        public double AlertTotal { get; set; } = 0;

        public double AlertCritialTotal { get; set; } = 0;

        public double AlertWarningTotal { get; set; } = 0;

        public double AlertInformationTotal { get; set; } = 0;

        public double AlertGoodTotal { get; set; } = 0;

        public double AlertUnknownTotal { get; set; } = 0;
    }
}