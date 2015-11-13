// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SummaryAnalysis.cs" company="">
//   
// </copyright>
// <summary>
//   The summary analysis.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using Foreshow.Helper.Model;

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
        public AnalysisValue TrafficNodeAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the cpu loading analysis.
        /// </summary>
        public AnalysisValue CpuLoadingAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the memory loading analysis.
        /// </summary>
        public AnalysisValue MemoryLoadingAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the interface inbound pps analysis.
        /// </summary>
        public AnalysisValue InterfaceInboundPPSAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the interface outbound pps analysis.
        /// </summary>
        public AnalysisValue InterfaceOutboundPPSAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the universal inbound error pdu analysis.
        /// </summary>
        public AnalysisValue UniversalInboundErrorPDUAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the universal outbound error pdu analysis.
        /// </summary>
        public AnalysisValue UniversalOutboundErrorPDUAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput inbound bps analysis.
        /// </summary>
        public AnalysisValue UniversalThroughputInboundBPSAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput outbound bps analysis.
        /// </summary>
        public AnalysisValue UniversalThroughputOutboundBPSAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the juniper util cpu analysis.
        /// </summary>
        public AnalysisValue JuniperUtilCpuAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the juniper util mem analysis.
        /// </summary>
        public AnalysisValue JuniperUtilMemAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the juniper flows current analysis.
        /// </summary>
        public AnalysisValue JuniperFlowsCurrentAnalysis { get; set; }
    }
}