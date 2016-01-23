namespace FsDashboard.Repository.Models.ViewModel
{
    public class AlertAnalysisView
    {
        public double AlertTotal { get; set; }

        public double AlertCritialTotal { get; set; }

        public double AlertWarningTotal { get; set; }

        public double AlertInformationTotal { get; set; }

        public double AlertGoodTotal { get; set; }

        public double AlertUnknownTotal { get; set; }
    }
}