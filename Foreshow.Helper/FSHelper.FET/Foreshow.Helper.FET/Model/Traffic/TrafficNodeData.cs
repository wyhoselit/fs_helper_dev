// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficNodeData.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic node data.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;

    #endregion

    /// <summary>
    /// The traffic node data.
    /// </summary>
    public class TrafficNodeData
    {
        /// <summary>
        /// Gets or sets the network node id.
        /// </summary>
        [Key]
        public string NetworkNodeId { get; set; }

        /// <summary>
        /// Gets or sets the group id.
        /// </summary>
        public string GroupId { get; set; }

        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// Gets or sets the resource ap if status.
        /// </summary>
        public string ResourceAPIfStatus { get; set; }

        /// <summary>
        /// Gets or sets the cpu loading.
        /// </summary>
        public double CpuLoading { get; set; }

        /// <summary>
        /// Gets or sets the memory loading.
        /// </summary>
        public double MemoryLoading { get; set; }

        /// <summary>
        /// Gets or sets the interface inbound pps.
        /// </summary>
        public double InterfaceInboundPPS { get; set; }

        /// <summary>
        /// Gets or sets the interface outbound pps.
        /// </summary>
        public double InterfaceOutboundPPS { get; set; }

        /// <summary>
        /// Gets or sets the universal inbound error pdu.
        /// </summary>
        public double UniversalInboundErrorPDU { get; set; }

        /// <summary>
        /// Gets or sets the universal outbound error pdu.
        /// </summary>
        public double UniversalOutboundErrorPDU { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput inbound bps.
        /// </summary>
        public double UniversalThroughputInboundBPS { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput outbound bps.
        /// </summary>
        public double UniversalThroughputOutboundBPS { get; set; }

        /// <summary>
        /// Gets or sets the juniper util avg cpu.
        /// </summary>
        public double JuniperUtilAvgCpu { get; set; }

        /// <summary>
        /// Gets or sets the juniper util avg mem.
        /// </summary>
        public double JuniperUtilAvgMem { get; set; }

        /// <summary>
        /// Gets or sets the juniper flows avg current.
        /// </summary>
        public double JuniperFlowsAvgCurrent { get; set; }
        public string GenericUptime { get; set; }

        public string GenericAdminStatus { get; set; }
        public string SpecificOperStatus { get; set; }
        public string SpecificJuniperReRole { get; set; }
        public string SpecificCiscoRedunMbrMode { get; set; }
    }
}