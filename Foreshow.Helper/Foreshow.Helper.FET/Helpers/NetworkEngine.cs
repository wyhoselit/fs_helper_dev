using System;
using System.Collections.Generic;
using System.IO;
using CsvHelper;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET.Helpers
{
    public class NetworkEngine
    {



        private List<LogRawFormat> GetLogRawData(string fileName)
        {
            var logRawDataList = new List<LogRawFormat>();

            try
            {
                using (var stream = File.OpenRead(fileName))
                using (var reader = new CsvReader(new StreamReader(stream)))
                {

                    reader.Configuration.RegisterClassMap<RawDataMap>();
                    var records = reader.GetRecords<LogRawFormat>();
                    logRawDataList.AddRange(records);

                }
            }
            catch (Exception exp)
            {
                    logRawDataList.Add(
                        new LogRawFormat
                        {
                            Id = "-1",
                            Group = "Problem Parsing Log File. {0}".FormatString(
                                exp.Message
                            ),

                        }
                        );
            }
            

            return logRawDataList;
        }

    }
}
