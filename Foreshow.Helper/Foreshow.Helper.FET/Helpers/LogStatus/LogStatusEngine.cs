using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using Foreshow.Helper.FET.Helpers.LogStatus;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using log4net;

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
                Logger.Error("Exception in Read {0} file.".FormatString(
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
            Logger.Debug("{0} file span: {1} convert to RawFormat".FormatString(
                fileName,
                opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                ));
            Logger.Info("{0} files have {1} rows.".FormatString(fileName,
                logRawData.Count
                )
                );
            return logRawData;
        }

        public LogStatusNodes GetLogStatusNodes()
        {
            Logger.Debug("GetLogStatusNodes: LogStatusNodes From Cache.");
            LogStatusNodes logStatusNodes = GetLastCacheData();
            if (!logStatusNodes.Any())
            {
                Logger.Debug("GetLogStatusNodes: LogStatusNodes From history.");
                logStatusNodes = GetLastHistoryData();
                if (!logStatusNodes.Any())
                {
                    Logger.Debug("GetLogStatusNodes: LogStatusNodes From Raw.");
                    logStatusNodes = GetRawData();
                }
            }
            return logStatusNodes;
        }

        private LogStatusNodes GetRawData()
        {
            var rawEngine = new LogStatusRawAsyncEngine(_configuration);
            Logger.Debug("GetRawData");
            var tasks = new List<Task<LogStatusNodes>>
            {
                rawEngine.LogStatusNodesFromRawSaveHistory()
            };

            return tasks.First().Result;

        }

        private LogStatusNodes GetLastHistoryData()
        {
            Logger.Debug("GetLastHistoryData");
            var logStatusNodes = new LogStatusNodes();
            var historyEngine = new LogStatusHistoryEngine(_configuration);
            var lastHistoryData = historyEngine.GetLastHistoryData(_configuration.HistoryFolder);
            if (lastHistoryData.LogStatusNodes.Any())
            {
                Logger.Warn("GetLastHistoryData: May be Read Cache Data Problem, save last history ");
                //Save this to Cache.
                this.SaveCacheFile(lastHistoryData);

                return lastHistoryData.LogStatusNodes;
            }
            var message = "GetLastHistoryData: No LogStatus History Data in Folder:\n [{0}].\n Please check Log Folder: [{0}]."
                    .FormatString(
                        _configuration.HistoryFolder,
                        _configuration.LogFolderInformation()
                    );
            Logger.Warn(message);

            return logStatusNodes;
        }

        private LogStatusNodes GetLastCacheData()
        {
            Logger.Debug("GetLastCacheData");
            var logStatusNodes = new LogStatusNodes();
            var historyEngine = new LogStatusHistoryEngine(_configuration);
            var lastCacheData = historyEngine.GetLastHistoryData(_configuration.CacheFolder);
            if (lastCacheData.LogStatusNodes.Any()) return lastCacheData.LogStatusNodes;
            return logStatusNodes;
        }

        #region InitialLogStatusEngine

        private static readonly ILog Logger = LogManager.GetLogger(typeof (LogStatusEngine));
        private readonly LogFileConfiguration _configuration;


        public LogStatusEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "LogStatus",
                LogFormatType = LogFormatType.LogStatus
            })
        {
        }

        public LogStatusEngine(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            _configuration = configuration;
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion InitialLogStatusEngine
    }
}