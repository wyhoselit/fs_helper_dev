using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET.Helpers
{
    public sealed class FetSocketTrapDataMap : CsvClassMap<FetSocketTrap>
    {
        public FetSocketTrapDataMap()
        {
            Map(m => m.TimeStamp).Index(0).TypeConverter<DateTimeConverter>();
            Map(m => m.Initial).Index(1);
            Map(m => m.Identifier).Index(2);
            Map(m => m.Node).Index(3);
            Map(m => m.AlertGroup).Index(4);
            Map(m => m.AlertKey).Index(5);
            Map(m => m.Trapname).Index(6);
            Map(m => m.Severity).Index(7);
            Map(m => m.Summary).Index(8);
            Map(m => m.LastOccurrence).Index(9).TypeConverter<DateTimeConverter>();
        }
    }
}
