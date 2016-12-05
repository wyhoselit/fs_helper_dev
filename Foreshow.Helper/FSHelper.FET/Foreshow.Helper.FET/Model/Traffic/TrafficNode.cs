// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficNode.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic node.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Foreshow.Helper.FET.Model
{
    #region

    using System;

    #endregion

    /// <summary>
    ///     The traffic node.
    /// </summary>
    [Serializable]
    public class TrafficNode : TrafficNodeInfo
    {
        /// <summary>
        ///     The _retrieval date time.
        /// </summary>
        private DateTime _retrievalDateTime = DateTime.Now;

        /// <summary>
        ///     Gets or sets the time.
        ///     time,
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        ///     Gets or sets the cpu loading.
        ///     "avg(AP~Generic~Universal~FET~Generic~Common CPU Utilization Loading)",
        /// </summary>
        public double? CpuLoading { get; set; }

        /// <summary>
        ///     Gets or sets the memory loading.
        ///     "avg(AP~Generic~Universal~FET~Generic~Common MEMORY Utilization Loading)",
        /// </summary>
        public double? MemoryLoading { get; set; }

        /// <summary>
        ///     Gets or sets the interface inbound pps.
        ///     "avg(AP~Generic~Interface~Inbound Unicast (pps))",
        /// </summary>
        public double? InterfaceInboundPPS { get; set; }

        /// <summary>
        ///     Gets or sets the interface outbound pps.
        ///     "avg(AP~Generic~Interface~Outbound Unicast (pps))",
        /// </summary>
        public double? InterfaceOutboundPPS { get; set; }

        /// <summary>
        ///     Gets or sets the universal inbound error pdu.
        ///     "avg(AP~Generic~Universal~Errors~Inbound Errors (PDUs))",
        /// </summary>
        public double? UniversalInboundErrorPDU { get; set; }

        /// <summary>
        ///     Gets or sets the universal outbound error pdu.
        ///     "avg(AP~Generic~Universal~Errors~Outbound Errors (PDUs))",
        /// </summary>
        public double? UniversalOutboundErrorPDU { get; set; }

        /// <summary>
        ///     Gets or sets the universal throughput inbound bps.
        ///     "avg(AP~Generic~Universal~Throughput~Inbound Throughput (bps))",
        /// </summary>
        public double? UniversalThroughputInboundBPS { get; set; }

        /// <summary>
        ///     Gets or sets the universal throughput outbound bps.
        ///     "avg(AP~Generic~Universal~Throughput~Outbound Throughput (bps))",
        /// </summary>
        public double? UniversalThroughputOutboundBPS { get; set; }

        /// <summary>
        ///     Gets or sets the juniper util avg cpu.
        ///     avg(AP~Generic~Universal~FET~Specific~Juniper_UTIL_CPU),
        /// </summary>
        public double? JuniperUtilAvgCpu { get; set; }

        /// <summary>
        ///     Gets or sets the juniper util avg mem.
        ///     avg(AP~Generic~Universal~FET~Specific~Juniper_UTIL_MEM),
        /// </summary>
        public double? JuniperUtilAvgMem { get; set; }

        /// <summary>
        ///     avg(AP~Generic~Universal~FET~Specific~Juniper_FLOWS_CURRENT),
        ///     Gets or sets the juniper flows avg current.
        /// </summary>
        public double? JuniperFlowsAvgCurrent { get; set; }

        /// <summary>
        /// The generic uptime.
        /// """avg(AP~Generic~Universal~FET~Generic~Uptime)""",
        /// </summary>
        public string GenericUptime { get; set; }

        /// <summary>
        /// Gets or sets the generic admin status.
        /// """avg(AP~Generic~Universal~FET~Generic~adminStatus)""",
        /// </summary>
        public string GenericAdminStatus { get; set; }

        /// <summary>
        /// Gets or sets the specific oper status.
        /// """avg(AP~Generic~Universal~FET~Specific~operStatus)""",
        /// </summary>
        public string SpecificOperStatus { get; set; }


        /// <summary>
        /// Gets or sets the specific juniper re role.
        /// """avg(AP~Generic~Universal~FET~Specific~Juniper_RE_Role)""",
        /// </summary>
        public string SpecificJuniperReRole { get; set; }
        

        public string SpecificCiscoRedunMbrMode { get; set; }

        /// <summary>
        ///     Gets or sets the retrieval date time.
        /// </summary>
        public DateTime RetrievalDateTime
        {
            get
            {
                return this._retrievalDateTime;
            }

            set
            {
                this._retrievalDateTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether ready to delete.
        /// </summary>
        public bool ReadyToDelete { get; set; }

        // public virtual List<TrafficNodeData> TrafficNodeDatas { get; set; }

        /// <summary>
        ///     Gets the information.
        /// </summary>
        public virtual string Information
        {
            get
            {
                var info = this.NodeInfo.Add(
                    "\tTime: {0}".FormatString(this.Time.ToString("yyy-MM-dd HH:mm:ss")), 
                    "\t CPU/MEM: {0}/{1}".FormatString(this.CpuLoading, this.MemoryLoading), 
                    "\tResource AP If Status: {0}".FormatString(this.ResourceAPIfStatus), 
                    "\tInterfaceIn/OutPPS: {0}/{1}".FormatString(this.InterfaceInboundPPS, this.InterfaceOutboundPPS), 
                    "\tUniversalIn/OutboundErrorPDU: {0}/{1}".FormatString(
                        this.UniversalInboundErrorPDU, 
                        this.UniversalOutboundErrorPDU), 
                    "\tUniversalThroughputIn/OutboundBPS: {0}/{1}".FormatString(
                        this.UniversalThroughputInboundBPS, 
                        this.UniversalThroughputOutboundBPS), 
                    "\t Juniper Util Avg Cpu/MEM: {0}/{1}".FormatString(this.JuniperUtilAvgCpu, this.JuniperUtilAvgMem), 
                    "\t Juniper Flow Current Avg: {0}".FormatString(this.JuniperFlowsAvgCurrent), 
                    "\t Generic~Uptime: " + this.GenericUptime, 
                    "\t Generic~adminStatus:  " + this.GenericAdminStatus, 
                    "\t Specific~operStatus: " + this.SpecificOperStatus, 
                    "\t Specific~Juniper_RE_Role: " + this.SpecificJuniperReRole, 
                    "\t Specific~Cisco_Redun_Mbr_Mode: " + SpecificCiscoRedunMbrMode,
                    " ===  ===  ===  ===  ===  ===  ===  === ");
                return info;
            }
        }
    }
}