#region

using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using Foreshow.Helper.FET.Model;

#endregion

namespace Foreshow.Helper.FET.Helpers
{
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