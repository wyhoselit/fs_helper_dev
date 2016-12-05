// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficCsvMapping.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic raw data map.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using System;

    using CsvHelper.Configuration;
    using CsvHelper.TypeConversion;

    using Foreshow.Helper.FET.Model;

    #endregion

    /// <summary>
    ///     The traffic raw data map.
    /// </summary>
    [Obsolete("Please use TrafficNodeDataMap")]
    public sealed class TrafficRawDataMap : CsvClassMap<TrafficLogRawFormat>
    {
        // http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
        /// <summary>
        ///     Initializes a new instance of the <see cref="TrafficRawDataMap" /> class.
        /// </summary>
        public TrafficRawDataMap()
        {
            this.Map(m => m.Group).Index(0);
            this.Map(m => m.Id).Index(1);
            this.Map(m => m.Time).Index(2);
            this.Map(m => m.CpuLoading).Index(3);
            this.Map(m => m.MemoryLoading).Index(4);
            this.Map(m => m.InterfaceInboundPPS).Index(5);
            this.Map(m => m.InterfaceOutboundPPS).Index(6);
            this.Map(m => m.UniversalInboundErrorPDU).Index(7);
            this.Map(m => m.UniversalOutboundErrorPDU).Index(8);
            this.Map(m => m.UniversalThroughputInboundBPS).Index(9);
            this.Map(m => m.UniversalThroughputOutboundBPS).Index(10);
            this.Map(m => m.ResourceDisplaySpeed).Index(11);
            this.Map(m => m.ResourceAPIfStatus).Index(12);
            this.Map(m => m.ResourceAPIfType).Index(13);
            this.Map(m => m.ResourceSysName).Index(14);
            this.Map(m => m.ResourceAPIfName).Index(15);
            this.Map(m => m.ResourceName).Index(16);
            this.Map(m => m.ResourceLabel).Index(17);
        }
    }

    /// <summary>
    ///     The traffic node data map.
    /// </summary>
    public sealed class TrafficNodeDataMap : CsvClassMap<TrafficNode>
    {
        // http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
        /// <summary>
        ///     Initializes a new instance of the <see cref="TrafficNodeDataMap" /> class.
        /// </summary>
        public TrafficNodeDataMap()
        {
            var i = 0;
            // groupthis.Map(m => m.Group).Index(i);
            this.Map(m => m.GroupId).Index(i).TypeConverter<GroupIdConverter>();


            // id
            i++;
            this.Map(m => m.NetworkNodeId).Index(i);
            // time
            i++;
            this.Map(m => m.Time).Index(i).TypeConverter<DateTimeConverter>();
            // "avg(AP~Generic~Universal~FET~Generic~Common CPU Utilization Loading)"
            i++;
            this.Map(m => m.CpuLoading).Index(i).TypeConverter<MyDoubleConverter>();
            // "avg(AP~Generic~Universal~FET~Generic~Common MEMORY Utilization Loading)"
            i++;
            this.Map(m => m.MemoryLoading).Index(i).TypeConverter<MyDoubleConverter>();
            // "avg(AP~Generic~Interface~Inbound Unicast (pps))"
            i++;
            this.Map(m => m.InterfaceInboundPPS).Index(i).TypeConverter<MyDoubleConverter>();
            // "avg(AP~Generic~Interface~Outbound Unicast (pps))"
            i++;
            this.Map(m => m.InterfaceOutboundPPS).Index(i).TypeConverter<MyDoubleConverter>();
            // "avg(AP~Generic~Universal~Errors~Inbound Errors (PDUs))"
            i++;
            this.Map(m => m.UniversalInboundErrorPDU).Index(i).TypeConverter<MyDoubleConverter>();
            // "avg(AP~Generic~Universal~Errors~Outbound Errors (PDUs))"
            i++;
            this.Map(m => m.UniversalOutboundErrorPDU).Index(i).TypeConverter<MyDoubleConverter>();
            // "avg(AP~Generic~Universal~Throughput~Inbound Throughput (bps))"
            i++;
            this.Map(m => m.UniversalThroughputInboundBPS).Index(i).TypeConverter<MyDoubleConverter>();
            // "avg(AP~Generic~Universal~Throughput~Outbound Throughput (bps))"
            i++;
            this.Map(m => m.UniversalThroughputOutboundBPS).Index(i).TypeConverter<MyDoubleConverter>();
            // avg(AP~Generic~Universal~FET~Specific~Juniper_UTIL_CPU)
            i++;
            this.Map(m => m.JuniperUtilAvgCpu).Index(i).TypeConverter<MyDoubleConverter>();
            // avg(AP~Generic~Universal~FET~Specific~Juniper_UTIL_MEM)
            i++;
            this.Map(m => m.JuniperUtilAvgMem).Index(i).TypeConverter<MyDoubleConverter>();
            // avg(AP~Generic~Universal~FET~Specific~Juniper_FLOWS_CURRENT)
            i++;
            this.Map(m => m.JuniperFlowsAvgCurrent).Index(i).TypeConverter<MyDoubleConverter>();
            // """avg(AP~Generic~Universal~FET~Generic~Uptime)"""
            i++;
            this.Map(m => m.GenericUptime).Index(i);
            // """avg(AP~Generic~Universal~FET~Generic~adminStatus)"""
            i++;
            this.Map(m => m.GenericAdminStatus).Index(i);
            // """avg(AP~Generic~Universal~FET~Specific~operStatus)"""
            i++;
            this.Map(m => m.SpecificOperStatus).Index(i);
            // """avg(AP~Generic~Universal~FET~Specific~Juniper_RE_Role)"""
            i++;
            this.Map(m => m.SpecificJuniperReRole).Index(i);

            //avg(AP~Generic~Universal~FET~Specific~Cisco_RedunMbrMode)
            i++;
            this.Map(m => m.SpecificCiscoRedunMbrMode).Index(i);

            // resource[DisplaySpeed]
            i++;
            this.Map(m => m.ResourceDisplaySpeed).Index(i);
            // resource[AP_ifStatus]
            i++;
            this.Map(m => m.ResourceAPIfStatus).Index(i);
            // resource[AP_ifType]
            i++;
            this.Map(m => m.ResourceAPIfType).Index(i);
            // resource[sysName]
            i++;
            this.Map(m => m.ResourceSysName).Index(i);
            // resource[AP_ifName]
            i++;
            this.Map(m => m.ResourceAPIfName).Index(i);
            // resourceName
            i++;
            this.Map(m => m.ResourceName).Index(i);
            // resourceLabel
            i++;
            this.Map(m => m.ResourceLabel).Index(i);
            // Type
            i++;
            this.Map(m => m.NodeType).Index(i);
        }
    }
}