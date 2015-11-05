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
    /// group	id	time	
    /// avg(AP~Generic~Universal~FET~Generic~Common CPU Utilization Loading)	
    /// avg(AP~Generic~Universal~FET~Generic~Common MEMORY Utilization Loading)	
    /// avg(AP~Generic~Interface~Inbound Unicast (pps))	avg(AP~Generic~Interface~Outbound Unicast (pps))	
    /// avg(AP~Generic~Universal~Errors~Inbound Errors (PDUs))	avg(AP~Generic~Universal~Errors~Outbound Errors (PDUs))	
    /// avg(AP~Generic~Universal~Throughput~Inbound Throughput (bps))	
    /// avg(AP~Generic~Universal~Throughput~Outbound Throughput (bps))	
    /// avg(AP~Generic~Universal~FET~Specific~Juniper_UTIL_CPU)	avg(AP~Generic~Universal~FET~Specific~Juniper_UTIL_MEM)	
    /// avg(AP~Generic~Universal~FET~Specific~Juniper_FLOWS_CURRENT)	
    /// avg(AP~Generic~Universal~FET~Generic~Uptime)	avg(AP~Generic~Universal~FET~Generic~adminStatus)	
    /// avg(AP~Generic~Universal~FET~Specific~operStatus)	avg(AP~Generic~Universal~FET~Specific~Juniper_RE_Role)	
    /// resource[DisplaySpeed]	resource[AP_ifStatus]	resource[AP_ifType]	resource[sysName]	
    /// resource[AP_ifName]	resourceName	resourceLabel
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
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        ///     Gets or sets the cpu loading.
        /// </summary>
        public double? CpuLoading { get; set; }

        /// <summary>
        ///     Gets or sets the memory loading.
        /// </summary>
        public double? MemoryLoading { get; set; }

        /// <summary>
        ///     Gets or sets the interface inbound pps.
        /// </summary>
        public double? InterfaceInboundPPS { get; set; }

        /// <summary>
        ///     Gets or sets the interface outbound pps.
        /// </summary>
        public double? InterfaceOutboundPPS { get; set; }

        /// <summary>
        ///     Gets or sets the universal inbound error pdu.
        /// </summary>
        public double? UniversalInboundErrorPDU { get; set; }

        /// <summary>
        ///     Gets or sets the universal outbound error pdu.
        /// </summary>
        public double? UniversalOutboundErrorPDU { get; set; }

        /// <summary>
        ///     Gets or sets the universal throughput inbound bps.
        /// </summary>
        public double? UniversalThroughputInboundBPS { get; set; }

        /// <summary>
        ///     Gets or sets the universal throughput outbound bps.
        /// </summary>
        public double? UniversalThroughputOutboundBPS { get; set; }

        /// <summary>
        ///     Gets or sets the juniper util avg cpu.
        /// </summary>
        public double? JuniperUtilAvgCpu { get; set; }

        /// <summary>
        ///     Gets or sets the juniper util avg mem.
        /// </summary>
        public double? JuniperUtilAvgMem { get; set; }

        /// <summary>
        ///     Gets or sets the juniper flows avg current.
        /// </summary>
        public double? JuniperFlowsAvgCurrent { get; set; }

        /// avg(AP~Generic~Universal~FET~Generic~Uptime)	avg(AP~Generic~Universal~FET~Generic~adminStatus)	
        /// avg(AP~Generic~Universal~FET~Specific~operStatus)	avg(AP~Generic~Universal~FET~Specific~Juniper_RE_Role)	
        public string GenericUptime { get; set; }

        public string GenericAdminStatus { get; set; }
        public string SpecificOperStatus { get; set; }
        public string SpecificJuniperReRole { get; set; }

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
                    "\t Generic~Uptime: " +this.GenericUptime,
                    "\t Generic~adminStatus:  "+this.GenericAdminStatus,
                    "\t Specific~operStatus: " +this.SpecificOperStatus,
                    "\t Specific~Juniper_RE_Role: " +this.SpecificJuniperReRole,
                    " ===  ===  ===  ===  ===  ===  ===  === ");
                return info;
            }
        }
    }
}