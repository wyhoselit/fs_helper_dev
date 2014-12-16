using CsvHelper;
using Foreshow.Helper.FET.Model;
using System;
using System.Collections.Generic;
using System.IO;

namespace Foreshow.Helper.FET.Helpers
{
    public class NetworkEngine
    {


        public List<TrafficNode> GetTrafficNodes(string file)
        {
            var rawData = GetLogRawData(file);
            var networkNode = rawData.ToNetworkNodes();
            //var nodeData = rawData.ToNetworkNodeDatas();
            return networkNode;
        }

        private List<TrafficLogRawFormat> GetLogRawData(string fileName)
        {
            var logRawDataList = new List<TrafficLogRawFormat>();

            try
            {
                using (var stream = File.OpenRead(fileName))
                using (var reader = new CsvReader(new StreamReader(stream)))
                {
                    reader.Configuration.RegisterClassMap<TrafficRawDataMap>();
                    var records = reader.GetRecords<TrafficLogRawFormat>();
                    logRawDataList.AddRange(records);
                }
            }
            catch (Exception exp)
            {
                logRawDataList.Add(
                    new TrafficLogRawFormat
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