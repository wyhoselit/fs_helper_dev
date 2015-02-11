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
    public class TrafficFolderManageEngine
    {
        #region LogFileManagement

        public void LogFolderManagement()
        {
            //TODO :
            Logger.Debug("Call LogFolderManagement");
            CleanBackupFolder();
            var histroyEngine = new TrafficHistoryEngine(_configuration);

            histroyEngine.CleanTrafficHistory();
        }

        #endregion LogFileManagement

        private readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));
        private readonly LogFileConfiguration _configuration;
        private readonly string _trafficLogFile = "TrafficLogConfig.conf";

        public OperationStatus DeleteBkFile()
        {
            var opStatus = new OperationStatus {Status = true};

            IFileHelper fileHelper = new FileHelper();
            List<FileInfo> bkFiles = fileHelper
                .GetFilesInfo(_configuration.LogFolder
                    , "bk"
                    , SearchOption.AllDirectories).ToList();


            return opStatus;
        }

        public string LogFolderInformation()
        {
            string info = String.Empty;
            IFileHelper fileHelper = new FileHelper();
            List<FileInfo> allFiles = fileHelper
                .GetFilesInfo(_configuration.LogFolder
                    , ""
                    , SearchOption.AllDirectories).ToList();

            info = info.Add(
                "Files information in {0} Folder".FormatString(_configuration.LogFolder),
                allFiles.FileInfoInformation()
                );

            info = info.Add("Top 5 Biggest Files\n=======================");
            info = allFiles.OrderByDescending(o => o.Length).Take(5)
                .Aggregate(info, (current, fileInfo) =>
                    current.Add(
                        "\tFile Name: {0}\n Size: {1}".FormatString(fileInfo.FullName,
                            fileInfo.Length.ToDisplayBandwidth("bytes")),
                        "\tCreation Time: {0}".FormatString(fileInfo.CreationTime.ToTimeRange(DateTime.Now)),
                        "\tLastAccessTime: {0}".FormatString(fileInfo.LastAccessTime.ToTimeRange(DateTime.Now)),
                        "\tLastWriteTime: {0}".FormatString(fileInfo.LastWriteTime.ToTimeRange(DateTime.Now))
                        , ""));
            info = info.Add("Top 5 Oldest Write Files\n=======================");
            info = allFiles.OrderBy(o => o.LastWriteTime).Take(5)
                .Aggregate(info, (current, fileInfo)
                    => current.Add(
                        "\tFile Name: {0}\n Size: {1}".FormatString(fileInfo.FullName,
                            fileInfo.Length.ToDisplayBandwidth("bytes")),
                        "\tCreation Time: {0}".FormatString(fileInfo.CreationTime.ToTimeRange(DateTime.Now)),
                        "\tLastAccessTime: {0}".FormatString(fileInfo.LastAccessTime.ToTimeRange(DateTime.Now)),
                        "\tLastWriteTime: {0}".FormatString(fileInfo.LastWriteTime.ToTimeRange(DateTime.Now))
                        , "")
                );
            Logger.Debug(info);
            return info;
        }

        #region SaveTrafficAndBackupManagement

        public void CleanBackupFolder()
        {
            try
            {
                Logger.Debug("Delete older success ");
                IFileHelper fileHelper = new FileHelper();
                //get all history files if creation time is greater delete it.
                var bkFileName = new List<string> {".success"};
                List<FileInfo> bkFiles = fileHelper.GetFilesInfo(_configuration.BackupFolder, bkFileName).ToList();

                Logger.Info("Folder {0} Information".FormatString(
                    _configuration.BackupFolder
                    ));
                Logger.Info(bkFiles.FileInfoInformation());
                DeleteOlderFiles(bkFiles, _configuration.BackupSavePeriod);
            }
            catch (Exception exp)
            {
                Logger.Error("Error in CleanBackupFolder.", exp);
            }
        }

        private void DeleteOlderFiles(IEnumerable<FileInfo> fileLists, TimeSpan olderThenSpan)
        {
            List<FileInfo> cleanLists = fileLists
                .Where(c => DateTime.Now.Subtract(c.CreationTime) > olderThenSpan)
                .ToList();


            Logger.Debug("There are {0} files will be delete.".FormatString(cleanLists.Count));
            Logger.Info(cleanLists.FileInfoInformation());

            IFileHelper fileHelper = new FileHelper();
            foreach (string cleanList in cleanLists.Select(s => s.FullName).ToList())
            {
                try
                {
                    fileHelper.DeleteFile(cleanList, 5);
                    Logger.Debug("File: {0} deleted.".FormatString(cleanList));
                }
                catch (Exception exp)
                {
                    Logger.Debug("File: {0} cannot deleted.".FormatString(cleanList), exp);
                }
            }
        }

        #endregion SaveTrafficAndBackupManagement

        #region InitialTrafficHistoryEngine

        public TrafficFolderManageEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
            //Load Default Config
            string appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            _trafficLogFile = Path.Combine(appBaseDir, _trafficLogFile);
            if (File.Exists(_trafficLogFile))
            {
                var savedConfig = _trafficLogFile.ReadJsonFile<LogFileConfiguration>();
                if (savedConfig.IsNotNull()) _configuration = savedConfig;
            }
        }

        public TrafficFolderManageEngine(LogFileConfiguration configuration)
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

        #endregion InitialTrafficHistoryEngine
    }
}