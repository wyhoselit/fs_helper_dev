using System;
using System.Collections.Generic;
using System.IO;
using CsvHelper;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET.Helpers
{
    public class LogStatusEngine
    {
        public List<LogStatusNode> GetLogStatusNode(string fileName)
        {
            return GetLogStatusRawData(fileName).ToLogStatusNode();
        }
        public List<LogStatusRawFormat> GetLogStatusRawData(string fileName)
        {
            var logRawData = new List<LogStatusRawFormat>();

            try
            {
                using (var stream = File.OpenRead(fileName))
                using(var  reader = new CsvReader(new StreamReader(stream)))
                {
                    reader.Configuration.RegisterClassMap<LogStatusRawDataMap>();
                    var records = reader.GetRecords<LogStatusRawFormat>();
                    logRawData.AddRange(records);
                }
            }
            catch (Exception exp)
            {
                logRawData.Add(
                        new LogStatusRawFormat
                        {
                            ID = "-1",
                            Description = "Problem Parsing Log File. {0}".FormatString(
                                    exp.Message
                            )
                        }
                    );
                
            }
            return logRawData;
        }
    }
}
