// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficGroupView.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic group view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    /// The traffic group view.
    /// </summary>
    public class TrafficGroupView
    {
        /// <summary>
        /// The _network note list.
        /// </summary>
        private List<string> _networkNoteList = new List<string>();

        /// <summary>
        /// Gets or sets the group.
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        /// Gets or sets the group id.
        /// </summary>
        public string GroupId { get; set; }

        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        public DateTime Time { get; set; }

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
        /// <summary>
        /// Gets or sets the summary analysis.
        /// </summary>
        public SummaryAnalysis SummaryAnalysis { get; set; }

        /// <summary>
        /// Gets or sets the network node list.
        /// </summary>
        public List<string> NetworkNodeList
        {
            get
            {
                return _networkNoteList;
            }

            set
            {
                _networkNoteList = value;
            }
        }

        /// <summary>
        ///     Returns a Traffic Group View String.
        /// </summary>
        /// <returns>
        ///     A <see cref="System.String" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var info = "TrafficGroupView Information:".Add(
                "Group: {0}".FormatString(Group), 
                "GroupId: {0}".FormatString(GroupId), 
                "Number of Nodes: {0}".FormatString(NetworkNodeList.Count), 
                "Time: {0}".FormatString(Time.ToString("yyyy-MM-dd HH:mm:ss")), 
                "CPU/Memory: {0}/{1}".FormatString(CpuLoading, MemoryLoading), 
                "InterfaceIn/OutboundPPS: {0}/{1}".FormatString(InterfaceInboundPPS, InterfaceOutboundPPS), 
                "UniversalIn/OutboundErrorPDU: {0}/{1}".FormatString(
                    UniversalInboundErrorPDU, 
                    UniversalOutboundErrorPDU), 
                "UniversalThroughputIn/OutboundBPS: {0}/{1}".FormatString(
                    UniversalThroughputInboundBPS, 
                    UniversalThroughputOutboundBPS), 
                "Juniper Util CPU/Memory: {0}/{1}".FormatString(JuniperUtilAvgCpu, JuniperUtilAvgMem), 
                "Juniper Flows Current Avg: " + JuniperFlowsAvgCurrent,
                "Generic~Uptime: " +this.GenericUptime,
                "Generic~adminStatus:  "+this.GenericAdminStatus,
                "Specific~operStatus: " +this.SpecificOperStatus,
                "Specific~Juniper_RE_Role: " +this.SpecificJuniperReRole,
                "Specific~Cisco_Redun_Mbr_Mode: " + this.SpecificCiscoRedunMbrMode
            );
            return info;
        }
    }
}