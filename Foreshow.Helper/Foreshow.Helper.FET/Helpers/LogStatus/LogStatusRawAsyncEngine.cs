using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper.FET.Helpers.LogStatus
{

    public class LogStatusRawAsyncEngine
    {


        public async Task<LogStatusNodes> LogStatusNodesFromRawSaveHistory()
        {
            Stopwatch thisTimer = Stopwatch.StartNew();

            List<LogFileIndex> indexList = _configuration.GetIndexFileToUpdate();
            if (!indexList.Any())
            {
                Logger.Debug("LogStatusNodesFromRawSaveHistory: No New log File in Folder [{0}] to update.".FormatString(
                    _configuration.LogFolder
                    ));
                //return current cache.

            }

            thisTimer.Stop();
            throw new NotImplementedException();
        }


        public static async Task<LogStatusNodes> ParseLogRawDataAsync(string fileName)
        {
            //TODO: Not True Async???
            return await Task.Run(() =>
            {
                var opStatus = new OperationStatus { Status = true };
                opStatus.Stopwatch.Start();
                Logger.Debug("ParseLogRawDataAsync: {0}".FormatString(fileName));

                var logRawDataList = new List<LogStatusRawFormat>();

                try
                {
                    using (FileStream stream = File.OpenRead(fileName))
                    using (var reader = new CsvReader(new StreamReader(stream)))
                    {
                        reader.Configuration.RegisterClassMap<LogStatusRawDataMap>();
                        IEnumerable<LogStatusRawFormat> records = reader.GetRecords<LogStatusRawFormat>().ToList();
                        logRawDataList.AddRange(records);
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("ParseLogRawDataAsync: Exception in Read {0} file.".FormatString(
                        fileName
                        ), exp);
                }
                opStatus.Stopwatch.Stop();
                Logger.Info("ParseLogRawDataAsync: {0} files have {1} rows. Span: {2}".FormatString(fileName,
                    logRawDataList.Count
                    , opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                    )
                    );
                return logRawDataList.ToLogStatusNode();
            }
                );
        }



        #region InitialLogStatusRawAsyncEngine

        public LogStatusRawAsyncEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "LogStatus",
                LogFormatType = LogFormatType.LogStatus
            })
        {
            
        }

        public LogStatusRawAsyncEngine(LogFileConfiguration configuration)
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

        #endregion TrafficLogStatusRawAsyncEngine

        private static readonly ILog Logger = LogManager.GetLogger(typeof(LogStatusRawAsyncEngine));
        private readonly LogFileConfiguration _configuration;


    }
}
