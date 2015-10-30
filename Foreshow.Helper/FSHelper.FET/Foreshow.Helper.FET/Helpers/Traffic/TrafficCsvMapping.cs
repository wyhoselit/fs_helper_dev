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