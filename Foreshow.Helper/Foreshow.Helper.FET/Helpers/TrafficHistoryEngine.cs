using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficHistoryEngine
    {
        public delegate void Func();

        #region HistoryData

        public void SaveTrafficHistory(TrafficNodes nodeData, string file, bool async = true)
        {
            Logger.Debug("SaveTrafficHistory: with {0}".FormatString(async ? "Async" : "Normal"));
            Func saveTraffic = () =>
            {
                if (nodeData.Count == 0)
                {
                    Logger.Warn("SaveTrafficHistory: no Data in this nodeData.{1}{0}\n{1}".FormatString(
                        nodeData.ToJson(),
                        "=".Repeat(30) + "\n"
                        ));
                    return;
                }
                var engine = new TrafficEngine(_configuration);

                OperationStatus opSave = engine.SaveCacheHistoryFile(nodeData);
                if (opSave.Status)
                {
                    // move to backup.
                    var fileHelper = new FileHelper();
                    fileHelper.MoveFile(file,
                        Path.Combine(_configuration.BackupFolder,
                            file.GetFileName().Replace(".success", ".saved"))
                        );
                    Logger.Info("SaveTrafficHistory: Move {0} to {1} ".FormatString(
                        file,
                        Path.Combine(_configuration.BackupFolder,
                            file.GetFileName().Replace(".success", ".saved"))
                        ));
                    CleanTrafficHistory();
                }
            };
            if (async)
            {
                AsyncCallback callbackFunction = ar =>
                {
                    //Excuted when update  complete.
                    Logger.Debug("SaveTrafficHistory: SaveTrafficHistory Async Complete.");
                };
                saveTraffic.BeginInvoke(callbackFunction, null);
            }
            else
            {
                saveTraffic();
            }
        }

        public void CleanTrafficHistory()
        {
            //http://stackoverflow.com/questions/8964561/timespan-between-now-and-past-datetime
            IFileHelper fileHelper = new FileHelper();
            //get all history files if creation time is greater delete it.
            var historyFileName = new List<string> {".bin"};
            try
            {
                List<FileInfo> historyFiles =
                    fileHelper.GetFilesInfo(_configuration.HistoryFolder, historyFileName).ToList();

                long totalSize = historyFiles.Select(s => s.Length).Sum();
                Logger.Info("CleanTrafficHistory: There are {0} Files with Total {1} sizes in {2}".FormatString(
                    historyFiles.Count(),
                    totalSize.ToDisplayBandwidth("Bytes"),
                    _configuration.HistoryFolder
                    ));

                List<string> cleanLists = historyFiles
                    .Where(c => DateTime.Now.Subtract(c.CreationTime) > _configuration.HistorySavePeriod)
                    .Select(s => s.FullName)
                    .ToList();
                Logger.Debug("CleanTrafficHistory: There are {0} history files to delete.".FormatString(
                    cleanLists.Count
                    ));
                foreach (string cleanList in cleanLists)
                {
                    File.Delete(cleanList);
                    Logger.Info("CleanTrafficHistory: Older History Files: {0} deleted.".FormatString(
                        cleanList
                        ));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("CleanTrafficHistory: Clean TrafficHistory Error", exp);
            }
        }

        public TrafficNodeHistory GetLastHistoryData()
        {
            var historyFileName = new List<string> {".bin"};
            IFileHelper fileHelper = new FileHelper();
            Logger.Warn("GetLastHistoryData: Calling getLastHistoryData.");

            try
            {
                IEnumerable<FileInfo> historyFiles = fileHelper.GetFilesInfo(_configuration.HistoryFolder,
                    historyFileName);
                if (historyFiles.Count() == 0)
                {
                    Logger.Info("GetLastHistoryData: No history File in {0}.".FormatString(
                        _configuration.HistoryFolder
                        ));
                    return new TrafficNodeHistory();
                }
                Logger.Debug("GetLastHistoryData: There are {0} history Files in {1}".FormatString(
                    historyFiles.Count(),
                    _configuration.HistoryFolder
                    ));
                IEnumerable<string> lastHistory = historyFiles
                    .OrderByDescending(o => o.CreationTime)
                    .Select(s => s.FullName);
                var engine = new TrafficEngine(_configuration);

                foreach (string lastFile in lastHistory)
                {
                    TrafficNodeHistory nodeHistroy = engine.GetCacheFile(lastFile);

                    if (nodeHistroy.TrafficNodes.Count > 0)
                    {
                        engine.SaveCacheTrafficNotes(nodeHistroy);
                        return nodeHistroy;
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetLastHistoryData: getLastHistoryData Error", exp);
                return new TrafficNodeHistory();
            }
            return new TrafficNodeHistory();
        }

        #endregion HistoryData

        #region InitialTrafficHistoryEngine

        public TrafficHistoryEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
        }

        public TrafficHistoryEngine(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("TrafficHistoryEngine: configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            _configuration = configuration;
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion InitialTrafficHistoryEngine

        private readonly ILog Logger = LogManager.GetLogger(typeof (TrafficHistoryEngine));
        private readonly LogFileConfiguration _configuration;
    }
}