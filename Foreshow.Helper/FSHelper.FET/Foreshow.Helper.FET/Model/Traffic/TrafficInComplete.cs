// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficInComplete.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic in complete.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;

namespace Foreshow.Helper.FET.Model
{
    #region

    

    #endregion

    /// <summary>
    ///     The traffic in complete.
    /// </summary>
    [Serializable]
    public class TrafficInComplete
    {
        // group,id,time,
        // "raw(AP~Generic~Interface~Inbound Broadcast (pps))","raw(AP~Generic~Interface~Outbound Broadcast (pps))",
        // "raw(AP~Generic~Universal~Errors~Inbound Errors (PDUs))","raw(AP~Generic~Universal~Errors~Outbound Errors (PDUs))",
        // "raw(AP~Generic~Universal~Throughput~Inbound Throughput (bps))",
        // "raw(AP~Generic~Universal~Throughput~Outbound Throughput (bps))",
        // resource[AP_ifSpeed],resource[AP_ifStatus],resource[AP_ifType],
        // resource[sysName],resource[AP.ifName],resourceName,resourceLabel

        /// <summary>
        ///     Gets or sets the group.
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        ///     Gets or sets the time.
        /// </summary>
        public string Time { get; set; }

        /// <summary>
        ///     Gets or sets the cpu loading.
        /// </summary>
        public string CpuLoading { get; set; }

        /// <summary>
        ///     Gets or sets the memory loading.
        /// </summary>
        public string MemoryLoading { get; set; }

        /// <summary>
        ///     Gets or sets the interface inbound pps.
        /// </summary>
        public string InterfaceInboundPPS { get; set; }

        /// <summary>
        ///     Gets or sets the interface outbound pps.
        /// </summary>
        public string InterfaceOutboundPPS { get; set; }

        /// <summary>
        ///     Gets or sets the universal inbound error pdu.
        /// </summary>
        public string UniversalInboundErrorPDU { get; set; }

        /// <summary>
        ///     Gets or sets the universal outbound error pdu.
        /// </summary>
        public string UniversalOutboundErrorPDU { get; set; }

        /// <summary>
        ///     Gets or sets the universal throughput inbound bps.
        /// </summary>
        public string UniversalThroughputInboundBPS { get; set; }

        /// <summary>
        ///     Gets or sets the universal throughput outbound bps.
        /// </summary>
        public string UniversalThroughputOutboundBPS { get; set; }

        /// <summary>
        ///     Gets or sets the juniper util avg cpu.
        /// </summary>
        public string JuniperUtilAvgCpu { get; set; }

        /// <summary>
        ///     Gets or sets the juniper util avg mem.
        /// </summary>
        public string JuniperUtilAvgMem { get; set; }

        /// <summary>
        ///     Gets or sets the juniper flows avg current.
        /// </summary>
        public string JuniperFlowsAvgCurrent { get; set; }

        /// <summary>
        ///     Gets or sets the generic uptime.
        /// </summary>
        public string GenericUptime { get; set; }

        /// <summary>
        ///     Gets or sets the generic admin status.
        /// </summary>
        public string GenericAdminStatus { get; set; }

        /// <summary>
        ///     Gets or sets the specific oper status.
        /// </summary>
        public string SpecificOperStatus { get; set; }

        /// <summary>
        ///     Gets or sets the specific juniper re role.
        /// </summary>
        public string SpecificJuniperReRole { get; set; }

        public string SpecificCiscoRedunMbrMode { get; set; }

        /// <summary>
        ///     Gets or sets the resource display speed.
        /// </summary>
        public string ResourceDisplaySpeed { get; set; }

        /// <summary>
        ///     Gets or sets the resource ap if status.
        /// </summary>
        public string ResourceAPIfStatus { get; set; }

        /// <summary>
        ///     Gets or sets the resource ap if type.
        /// </summary>
        public string ResourceAPIfType { get; set; }

        /// <summary>
        ///     Gets or sets the resource sys name.
        /// </summary>
        public string ResourceSysName { get; set; }

        /// <summary>
        ///     Gets or sets the resource ap if name.
        /// </summary>
        public string ResourceAPIfName { get; set; }

        /// <summary>
        ///     Gets or sets the resource name.
        /// </summary>
        public string ResourceName { get; set; }

        /// <summary>
        ///     Gets or sets the resource label.
        /// </summary>
        public string ResourceLabel { get; set; }

        /// <summary>
        ///     Gets or sets the node type.
        /// </summary>
        public string NodeType { get; set; }
    }
}