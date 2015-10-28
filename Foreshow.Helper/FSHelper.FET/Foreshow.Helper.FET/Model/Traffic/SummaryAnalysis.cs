namespace Foreshow.Helper.FET.Model
{
    public class SummaryAnalysis
    {
        public Analysis TrafficNodeAnalysis { get; set; }
        public Analysis CpuLoadingAnalysis { get; set; }
        public Analysis MemoryLoadingAnalysis { get; set; }
        public Analysis InterfaceInboundPPSAnalysis { get; set; }
        public Analysis InterfaceOutboundPPSAnalysis { get; set; }
        public Analysis UniversalInboundErrorPDUAnalysis { get; set; }
        public Analysis UniversalOutboundErrorPDUAnalysis { get; set; }
        public Analysis UniversalThroughputInboundBPSAnalysis { get; set; }
        public Analysis UniversalThroughputOutboundBPSAnalysis { get; set; }

        public Analysis JuniperUtilCpuAnalysis { get; set; }
        public Analysis JuniperUtilMemAnalysis { get; set; }
        public Analysis JuniperFlowsCurrentAnalysis { get; set; }
    }
}