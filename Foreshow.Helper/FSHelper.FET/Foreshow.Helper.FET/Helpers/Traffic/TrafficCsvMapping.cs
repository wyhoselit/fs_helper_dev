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
    [Obsolete]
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

            var i = 0;

            this.Map(m => m.Group).Index(i);
            this.Map(m => m.GroupId).Index(i).TypeConverter<GroupIdConverter>();
            i++;
            this.Map(m => m.NetworkNodeId).Index(i);
            i++;
            this.Map(m => m.Time).Index(i).TypeConverter<DateTimeConverter>();
            i++;
            this.Map(m => m.CpuLoading).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.MemoryLoading).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.InterfaceInboundPPS).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.InterfaceOutboundPPS).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.UniversalInboundErrorPDU).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.UniversalOutboundErrorPDU).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.UniversalThroughputInboundBPS).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.UniversalThroughputOutboundBPS).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.JuniperUtilAvgCpu).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.JuniperUtilAvgMem).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.JuniperFlowsAvgCurrent).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            this.Map(m => m.GenericUptime).Index(i);
            i++;
            this.Map(m => m.GenericAdminStatus).Index(i);
            i++;
            this.Map(m => m.SpecificOperStatus).Index(i);
            i++;
            this.Map(m => m.SpecificJuniperReRole).Index(i);
            i++;
            this.Map(m => m.ResourceDisplaySpeed).Index(i);
            i++;
            this.Map(m => m.ResourceAPIfStatus).Index(i);
            i++;
            this.Map(m => m.ResourceAPIfType).Index(i);
            i++;
            this.Map(m => m.ResourceSysName).Index(i);
            i++;
            this.Map(m => m.ResourceAPIfName).Index(i);
            i++;
            this.Map(m => m.ResourceName).Index(i);
            i++;
            this.Map(m => m.ResourceLabel).Index(i);
        }
    }
}