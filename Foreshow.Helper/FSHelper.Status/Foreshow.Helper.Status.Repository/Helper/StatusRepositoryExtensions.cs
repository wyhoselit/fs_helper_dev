using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Status.Model;
using log4net;

namespace Foreshow.Helper.Status.Repository.Helper
{
    public static class StatusRepositoryExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
//       http://stackoverflow.com/questions/4855756/random-number-generation-same-number-returned
        private static readonly Random Random = new Random();
        public static List<DataEntryItemValue> SimulateDataEntryItemValues(this ArrayOfProfileDefinition profileDefinition)
        {
            return profileDefinition
                .ToDataEntryItemInfo()
                .Select(
                    s => s.RandomDataEntryItemValue()
                ).ToList();
        }

        public static List<DataEntryItemValue> SimulateDataEntryItemValues(this List<DataEntryItemInfo> dataEntryItemInfos)
        {
            return dataEntryItemInfos
                .Select(
                    s => s.RandomDataEntryItemValue()
                ).ToList();
        }

        public static DataEntryItemValue RandomDataEntryItemValue(this DataEntryItemInfo dataEntryItemInfo)
        {
            var thisVal = Random.NextDouble(0, 100000000);
            if((thisVal < 5000000) )
                thisVal =  -1; //Simulate null;

            var dataValue = new DataEntryItemValue(dataEntryItemInfo)
            {
                TimeStamp = DateTime.Now.RoundDown(TimeSpan.FromMinutes(5)),
                Value = thisVal.ToString(CultureInfo.InvariantCulture)
            };
            Logger.Debug("ItemPath: {0} Value: {1} Time: {2}".FormatString(
                dataValue.ItemName,
                dataValue.Value,
                dataValue.TimeStamp
                ));
            return dataValue;
        }

        public static List<DataEntry> ToDataEntryList(this List<DataEntryItemValue> dataEntryItemValues)
        {
            try
            {
                return dataEntryItemValues
                .GroupBy(g => new
                {
                    DataSourceName = g.DataSource,
                    g.ProfileName,
                    ItemPath = g.ItemName,
                    g.MethodName,
                })
                .Select(d => new DataEntry
                {
                    ItemPath = d.Key.ItemPath + ".Value",
                    Name = d.Key.ItemPath,
                    ProfileName = d.Key.ProfileName,
                    DataSourceName = d.Key.DataSourceName,
                    Area = d.Select(v => v.Value.ToDisplayNumber("",1000)).ToList().ToString("+", 100),
                    TimeStamp = d.Select(t => t.TimeStamp).Max(),
                    Value = d.Select(v => v.Value)
                                .ToList()
                                .CalcValueByMethodName(d.Key.MethodName),
                    Quality = d.Select(v => v.Value)
                            .ToList()
                            .GetValueQuailty()
                }).ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("ToDataEntryList Exception:".TraceError()
                    , exp);
                throw new Exception("ToDataEntryList Exception:");
            }
            
        }

        public static string CalcValueByMethodName(this IList<string> values, string methodName)
        {
            switch (methodName)
            {
                case "AddParams":
                    var dbValue = values
                        .Select(s => s.TryGetDouble())
                        .ToList();
                    if (dbValue.Any(s => s >= 0))
                    {
                        return dbValue.Where(w => w >= 0)     //Dont Sum <0
                            .Sum()
                            .ToString(CultureInfo.InvariantCulture);
                    }
                    return "NaN";
                            
                    break;
                default:
                    return "NaN";
                    break;
            }
        }
        public static int GetValueQuailty(this IList<string> values)
        {
            //0	BAD
            //4	BAD_CONFIGURATION_ERROR
            //8	BAD_NOT_CONNECTED
            //12	BAD_DEVICE_FAILURE
            //16	BAD_SENSOR_FAILURE
            //20	BAD_LAST_KNOWN_VALUE
            //24	BAD_COMM_FAILURE
            //28	BAD_OUT_OF_SERVICE
            //32	BAD_WAITING_FOR_INITIAL_DATA
            //64	UNKNOWN
            //68	UNCERTAIN_LAT_USEABLE_VALUE
            //80	UNCERTAIN_SENSOR_NOT_ACCURATE
            //84	UNCERTAIN_EU_EXCEEDED
            //88	UNCERTAIN_SUB_NORMAL
            //192	GOOD
            //216	GOOD_LOCAL_OVERRIDE
            var haveEmpty = values
                .Any(n => n.IsNull() || n.TryGetDouble() < 0);
            return haveEmpty ? 0 : 192;
        }
        public static DataEntry ToDataEntry(this DataEntryItemValue dataEntryItemValue)
        {
            return new DataEntry
            {
                Value = dataEntryItemValue.Value,
                ItemPath = dataEntryItemValue.ItemName,
                TimeStamp = dataEntryItemValue.TimeStamp,
                ProfileName = dataEntryItemValue.ProfileName,
                DataSourceName = dataEntryItemValue.DataSource
            };
        }
    }
}
