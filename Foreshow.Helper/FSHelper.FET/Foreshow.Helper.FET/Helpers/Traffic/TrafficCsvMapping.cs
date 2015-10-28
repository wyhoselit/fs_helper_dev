#region

using System;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using Foreshow.Helper.FET.Model;

#endregion

namespace Foreshow.Helper.FET.Helpers
{
    [Obsolete]
    public sealed class TrafficRawDataMap : CsvClassMap<TrafficLogRawFormat>
    {
        //http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
        public TrafficRawDataMap()
        {
            Map(m => m.Group).Index(0);
            Map(m => m.Id).Index(1);
            Map(m => m.Time).Index(2);
            Map(m => m.CpuLoading).Index(3);
            Map(m => m.MemoryLoading).Index(4);
            Map(m => m.InterfaceInboundPPS).Index(5);
            Map(m => m.InterfaceOutboundPPS).Index(6);
            Map(m => m.UniversalInboundErrorPDU).Index(7);
            Map(m => m.UniversalOutboundErrorPDU).Index(8);
            Map(m => m.UniversalThroughputInboundBPS).Index(9);
            Map(m => m.UniversalThroughputOutboundBPS).Index(10);
            Map(m => m.ResourceDisplaySpeed).Index(11);
            Map(m => m.ResourceAPIfStatus).Index(12);
            Map(m => m.ResourceAPIfType).Index(13);
            Map(m => m.ResourceSysName).Index(14);
            Map(m => m.ResourceAPIfName).Index(15);
            Map(m => m.ResourceName).Index(16);
            Map(m => m.ResourceLabel).Index(17);
        }
    }

    public sealed class TrafficNodeDataMap : CsvClassMap<TrafficNode>
    {
        //http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
        public TrafficNodeDataMap()
        {
            var i = 0;

            Map(m => m.Group).Index(i);
            Map(m => m.GroupId).Index(i).TypeConverter<GroupIdConverter>();
            i++;
            Map(m => m.NetworkNodeId).Index(i);
            i++;
            Map(m => m.Time).Index(i).TypeConverter<DateTimeConverter>();
            i++;
            Map(m => m.CpuLoading).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.MemoryLoading).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.InterfaceInboundPPS).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.InterfaceOutboundPPS).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.UniversalInboundErrorPDU).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.UniversalOutboundErrorPDU).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.UniversalThroughputInboundBPS).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.UniversalThroughputOutboundBPS).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.JuniperUtilAvgCpu).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.JuniperUtilAvgMem).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.JuniperFlowsAvgCurrent).Index(i).TypeConverter<MyDoubleConverter>();
            i++;
            Map(m => m.ResourceDisplaySpeed).Index(i);
            i++;
            Map(m => m.ResourceAPIfStatus).Index(i);
            i++;
            Map(m => m.ResourceAPIfType).Index(i);
            i++;
            Map(m => m.ResourceSysName).Index(i);
            i++;
            Map(m => m.ResourceAPIfName).Index(i);
            i++;
            Map(m => m.ResourceName).Index(i);
            i++;
            Map(m => m.ResourceLabel).Index(i);
        }
    }
}