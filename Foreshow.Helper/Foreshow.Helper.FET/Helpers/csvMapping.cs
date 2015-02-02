using CsvHelper.Configuration;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.FET.Model.Traffic;

namespace Foreshow.Helper.FET.Helpers
{
    public sealed class TrafficRawDataMap : CsvClassMap<TrafficLogRawFormat>
    {
        //http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
        public TrafficRawDataMap()
        {
            Map(m => m.Group).Index(0);
            Map(m => m.Id).Index(1);
            Map(m => m.Time).Index(2);
            Map(m => m.InterfaceInboundPPS).Index(3);
            Map(m => m.InterfaceOutboundPPS).Index(4);
            Map(m => m.UniversalInboundErrorPDU).Index(5);
            Map(m => m.UniversalOutboundErrorPDU).Index(6);
            Map(m => m.UniversalThroughputInboundBPS).Index(7);
            Map(m => m.UniversalThroughputOutboundBPS).Index(8);
            Map(m => m.ResourceAPIfSpeed).Index(9);
            Map(m => m.ResourceAPIfStatus).Index(10);
            Map(m => m.ResourceAPIfType).Index(11);
            Map(m => m.ResourceSysName).Index(12);
            Map(m => m.ResourceAPIfName).Index(13);
            Map(m => m.ResourceName).Index(14);
            Map(m => m.ResourceLabel).Index(15);
        }
    }

    public sealed class LogStatusRawDataMap : CsvClassMap<LogStatusRawFormat>
    {
        //http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
        public LogStatusRawDataMap()
        {
            Map(m => m.LogType).Index(0);
            Map(m => m.NetworkType).Index(1);
            Map(m => m.HostName).Index(2);
            Map(m => m.ID).Index(3);
            Map(m => m.Description).Index(4);
            Map(m => m.StartTime).Index(5);
            Map(m => m.EndTime).Index(6);
            Map(m => m.Description2).Index(7);
            Map(m => m.Status).Index(8);
        }
    }
}