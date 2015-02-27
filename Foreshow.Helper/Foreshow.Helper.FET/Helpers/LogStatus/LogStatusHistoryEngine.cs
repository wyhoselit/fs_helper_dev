using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class LogStatusHistoryEngine
    {

        public LogStatusHistory GetLastHistoryData(string fileFolder)
        {
            var logStatusHistory = new LogStatusHistory();
            IFileHelper fileHelper = new FileHelper();
            Logger.Debug("GetLastHistoryData: Calling getLastHistoryData.");

            try
            {
                IEnumerable<FileInfo> historyFiles = fileHelper.GetFilesInfo(fileFolder, ".bin").ToList();
                if (!historyFiles.Any())
                {
                    Logger.Info("GetLastHistoryData: No Cache File in {0}.".FormatString(
                        fileFolder
                        ));
                    return logStatusHistory;
                }
                Logger.Debug("GetLastHistoryData: There are {0} cache Files in {1}".FormatString(
                    historyFiles.Count(),
                    fileFolder
                    ));
                IEnumerable<string> lastHistory = historyFiles
                    .OrderByDescending(o => o.CreationTime)
                    .Select(s => s.FullName);
                
                foreach (string lastFile in lastHistory)
                {
                    logStatusHistory = GetCacheFile(lastFile);

                    if (logStatusHistory.LogStatusNodes.Any())
                    {
                        //engine.SaveCacheTrafficNotes(nodeHistroy);
                        return logStatusHistory;
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetLastHistoryData: getLastHistoryData Error", exp);
            }
            return logStatusHistory;
        }

        private LogStatusHistory GetCacheFile(string fileName)
        {
            var logStatusHistory = new LogStatusHistory();
            try
            {
                if (File.Exists(fileName))
                {
                    logStatusHistory = fileName.ReadBinaryFile<LogStatusHistory>();
                    Logger.Debug("GetCacheFile: {0} cache Info:\n {1} ".FormatString(
                        fileName,
                        logStatusHistory.Information
                        ));
                }
                else
                {
                    Logger.Warn("GetCacheFile: cache File: {0} not found".FormatString(fileName));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetCacheFile: {0} Error.".FormatString(fileName), exp);
            }
            return logStatusHistory;
        }


        #region InitialLogStatusHistoryEngine

        public LogStatusHistoryEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "LogStatus",
                LogFormatType = LogFormatType.LogStatus
            })
        {
        }

        public LogStatusHistoryEngine(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("LogStatusHistoryEngine: configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            _configuration = configuration;
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion InitialTrafficHistoryEngine

        private readonly ILog Logger = LogManager.GetLogger(typeof(LogStatusHistoryEngine));
        private readonly LogFileConfiguration _configuration;

    }
}
