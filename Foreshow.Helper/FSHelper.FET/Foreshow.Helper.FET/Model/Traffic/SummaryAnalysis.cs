// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SummaryAnalysis.cs" company="">
//   
// </copyright>
// <summary>
//   The summary analysis.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    /// <summary>
    /// The summary analysis.
    /// </summary>
    public class SummaryAnalysis
    {
        /// <summary>
        /// Gets or sets the traffic node analysis.
        /// </summary>
        public Analysis TrafficNodeAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the cpu loading analysis.
        /// </summary>
        public Analysis CpuLoadingAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the memory loading analysis.
        /// </summary>
        public Analysis MemoryLoadingAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the interface inbound pps analysis.
        /// </summary>
        public Analysis InterfaceInboundPPSAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the interface outbound pps analysis.
        /// </summary>
        public Analysis InterfaceOutboundPPSAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the universal inbound error pdu analysis.
        /// </summary>
        public Analysis UniversalInboundErrorPDUAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the universal outbound error pdu analysis.
        /// </summary>
        public Analysis UniversalOutboundErrorPDUAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput inbound bps analysis.
        /// </summary>
        public Analysis UniversalThroughputInboundBPSAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput outbound bps analysis.
        /// </summary>
        public Analysis UniversalThroughputOutboundBPSAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the juniper util cpu analysis.
        /// </summary>
        public Analysis JuniperUtilCpuAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the juniper util mem analysis.
        /// </summary>
        public Analysis JuniperUtilMemAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the juniper flows current analysis.
        /// </summary>
        public Analysis JuniperFlowsCurrentAnalysis { get; set; }
    }
}