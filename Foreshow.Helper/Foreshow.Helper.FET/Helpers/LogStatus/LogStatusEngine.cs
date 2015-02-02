using System;
using System.Collections.Generic;
using System.IO;
using CsvHelper;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.FET.Model.LogStatus;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper.FET.Helpers.LogStatus
{
    public class LogStatusEngine
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof (LogStatusEngine));

        public List<LogStatusNode> GetLogStatusNode(string fileName)
        {
            return GetLogStatusRawData(fileName).ToLogStatusNode();
        }

        public List<LogStatusRawFormat> GetLogStatusRawData(string fileName)
        {
            var opStatus = new OperationStatus {Status = true};
            opStatus.Stopwatch.Start();

            var logRawData = new List<LogStatusRawFormat>();

            try
            {
                using (FileStream stream = File.OpenRead(fileName))
                using (var reader = new CsvReader(new StreamReader(stream)))
                {
                    reader.Configuration.RegisterClassMap<LogStatusRawDataMap>();
                    IEnumerable<LogStatusRawFormat> records = reader.GetRecords<LogStatusRawFormat>();
                    logRawData.AddRange(records);
                }
            }
            catch (Exception exp)
            {
                _log.Error("Exception in Read {0} file.".FormatString(
                    fileName
                    ), exp);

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
            opStatus.Stopwatch.Stop();
            _log.Debug("{0} file span: {1} convert to RawFormat".FormatString(
                fileName,
                opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                ));
            _log.Info("{0} files have {1} rows.".FormatString(fileName,
                logRawData.Count
                )
                );
            return logRawData;
        }
    }
}