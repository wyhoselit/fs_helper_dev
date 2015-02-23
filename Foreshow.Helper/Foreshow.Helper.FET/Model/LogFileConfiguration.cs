using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET.Model
{
    /// <summary>
    ///     Class LogFileConfiguration.
    /// </summary>
    public class LogFileConfiguration
    {
        private string _backupFolder = @"Backup\";
        private TimeSpan _backupPeriod = new TimeSpan(1, 0, 0);
        private string _cacheFolder = @"Cache\";
        private string _delimiter = ",";
        private string _historyFolder = @"History\";
        private TimeSpan _historyPeriod = new TimeSpan(1, 0, 0, 0);
        private List<string> _idFilterList = new List<string>();
        private List<string> _logFileFilter = new List<string> {".csv"};
        private string _logFolder = @"Log\";

        public LogFileConfiguration()
        {
            UpdateLogOnCall = false;
        }

        /// <summary>
        ///     Gets or sets the log folder.
        /// </summary>
        /// <value>The log folder.</value>
        public string LogFolder
        {
            get { return _logFolder; }
            set { _logFolder = value; }
        }

        /// <summary>
        ///     Gets or sets the cache folder.
        /// </summary>
        /// <value>The cache folder inside LogFolder, not Full path.</value>
        public string CacheFolder
        {
            get
            {
                string cacheFolder = _cacheFolder;
                if(!cacheFolder.IsPathRooted())
                    cacheFolder = Path.Combine(_logFolder, _cacheFolder);
                if (!Directory.Exists(cacheFolder))
                {
                    Directory.CreateDirectory(cacheFolder);
                }
                return cacheFolder;
            }
            set { _cacheFolder = value; }
        }

        /// <summary>
        ///     Gets or sets the history folder.
        /// </summary>
        /// <value>The history folder for Analysis Objects, not Full path.</value>
        public string HistoryFolder
        {
            get
            {
                string historyFolder = _historyFolder;
                if (!historyFolder.IsPathRooted())
                    historyFolder = Path.Combine(_logFolder, _historyFolder);
                
                if (!Directory.Exists(historyFolder))
                {
                    Directory.CreateDirectory(historyFolder);
                }
                return historyFolder;
            }
            set { _historyFolder = value; }
        }

        /// <summary>
        ///     Gets or sets the history save period.
        /// </summary>
        /// <value>The history save period. Default: 1 Day</value>
        public TimeSpan HistorySavePeriod
        {
            get { return _historyPeriod; }
            set { _historyPeriod = value; }
        }

        /// <summary>
        ///     Gets or sets the backup folder.
        /// </summary>
        /// <value>The backup folder for raw Log.</value>
        public string BackupFolder
        {
            get
            {
                string bkFolder = _backupFolder;
                if(!bkFolder.IsPathRooted()) bkFolder = Path.Combine(_logFolder, _backupFolder);
                if (!Directory.Exists(bkFolder))
                {
                    Directory.CreateDirectory(bkFolder);
                }
                return bkFolder;
            }
            set { _backupFolder = value; }
        }

        /// <summary>
        ///     Gets or sets the backup save period.
        /// </summary>
        /// <value>The backup save period. Default: 1 Hour</value>
        public TimeSpan BackupSavePeriod
        {
            get { return _backupPeriod; }
            set { _backupPeriod = value; }
        }

        public List<string> LogFileFilter
        {
            get { return _logFileFilter; }
            set { _logFileFilter = value; }
        }

        /// <summary>
        ///     Gets or sets the delimiter.
        /// </summary>
        /// <value>The delimiter.</value>
        public string Delimiter
        {
            get { return _delimiter; }
            set { _delimiter = value; }
        }

        /// <summary>
        ///     Gets or sets the identifier filter list.（NA)
        /// </summary>
        /// <value>The identifier filter list.</value>
        public List<string> IdFilterList
        {
            get { return _idFilterList; }
            set { _idFilterList = value; }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether [update log on call].
        ///     If you want to update raw log files in every method call set to true.
        /// </summary>
        /// <value><c>true</c> if [update log on call]; otherwise, <c>false (Default)</c>.</value>
        public bool UpdateLogOnCall { get; set; }

        public string IndexFile
        {
            get
            {
                var indexFolder = Path.Combine(LogFolder, ".index");
                if (!Directory.Exists(indexFolder))
                {
                    Directory.CreateDirectory(indexFolder);
                }
                return Path.Combine(indexFolder, @"Index");
            }
        }

        /// <summary>
        ///     Gets or sets the type of the log format.(NA)
        /// </summary>
        /// <value>The type of the log format.</value>
        public LogFormatType LogFormatType { get; set; }

        public override string ToString()
        {
            //var info = "".Add(
            //    "Log Folder: {0}".FormatString(LogFolder),
            //    "Cache Folder: {0}".FormatString(CacheFolder),
            //    "History Folder: {0} will be save for {1}"
            //        .FormatString(HistoryFolder,
            //        HistorySavePeriod.GetReadableTimespan()
            //        ),
            //    "Backup raw Folder: {0} will be save for {1}"
            //        .FormatString(BackupFolder,
            //        BackupSavePeriod.GetReadableTimespan() ),
            //    "Log Extension Filter: {0}"
            //            .FormatString(LogFileFilter),
                
            //            "Update Raw Log on call: {0}":
            //    );
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}