#region

using System;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using Foreshow.Helper.FET.Model;

#endregion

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

    public class MyDoubleConverter : DefaultTypeConverter
    {
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            double d;
            var success = double.TryParse(text, out d);
            return success ? d : -1;
        }

        public override bool CanConvertFrom(Type type)
        {
            return type == typeof (string);
        }
    }

    public class GroupIdConverter : DefaultTypeConverter
    {
        public override object ConvertFromString(TypeConverterOptions options, string text)
        {
            if (text.IsNull()) return base.ConvertFromString(options, null);

            return text.GetFileName("~");
        }

        public override bool CanConvertFrom(Type type)
        {
            return type == typeof (string);
        }
    }

    public sealed class TrafficNodeDataMap : CsvClassMap<TrafficNode>
    {
        //http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
        public TrafficNodeDataMap()
        {
            Map(m => m.Group).Index(0);
            Map(m => m.GroupId).Index(0).TypeConverter<GroupIdConverter>();
            Map(m => m.NetworkNodeId).Index(1);
            Map(m => m.Time).Index(2).TypeConverter<DateTimeConverter>();
            Map(m => m.InterfaceInboundPPS).Index(3).TypeConverter<MyDoubleConverter>();
            Map(m => m.InterfaceOutboundPPS).Index(4).TypeConverter<MyDoubleConverter>();
            Map(m => m.UniversalInboundErrorPDU).Index(5).TypeConverter<MyDoubleConverter>();
            Map(m => m.UniversalOutboundErrorPDU).Index(6).TypeConverter<MyDoubleConverter>();
            Map(m => m.UniversalThroughputInboundBPS).Index(7).TypeConverter<MyDoubleConverter>();
            Map(m => m.UniversalThroughputOutboundBPS).Index(8).TypeConverter<MyDoubleConverter>();
            Map(m => m.ResourceAPIfSpeed).Index(9).TypeConverter<MyDoubleConverter>();
            Map(m => m.ResourceAPIfStatus).Index(10);
            Map(m => m.ResourceAPIfType).Index(11);
            Map(m => m.ResourceSysName).Index(12);
            Map(m => m.ResourceAPIfName).Index(13);
            Map(m => m.ResourceName).Index(14);
            Map(m => m.ResourceLabel).Index(15);
        }
    }

    public sealed class LogStatusDataMap : CsvClassMap<LogStatusNode>
    {
        //http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
        public LogStatusDataMap()
        {
            Map(m => m.LogType).Index(0);
            Map(m => m.NetworkType).Index(1);
            Map(m => m.HostName).Index(2);
            Map(m => m.Id).Index(3);
            Map(m => m.Description).Index(4);
            Map(m => m.StartTime).Index(5).TypeConverter<DateTimeConverter>();
            Map(m => m.EndTime).Index(6).TypeConverter<DateTimeConverter>();
            Map(m => m.Description2).Index(7);
            Map(m => m.Status).Index(8);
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