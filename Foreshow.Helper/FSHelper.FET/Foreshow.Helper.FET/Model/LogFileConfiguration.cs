#region

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Foreshow.Helper.Model;
using Foreshow.Helper.Status.Model;
using Newtonsoft.Json;

#endregion

namespace Foreshow.Helper.FET.Model
{
    /// <summary>
    ///     Class LogFileConfiguration.
    /// </summary>
    public class LogFileConfiguration
    {
        private string _backupFolder = @"Backup\";
        private TimeSpan _backupPeriod = TimeSpan.FromHours(1);
        private string _cacheFolder = @"Cache\";
        private string _delimiter = ",";
        private string _historyFolder = @"History\";
        private TimeSpan _historyPeriod = TimeSpan.FromDays(1);
        private List<string> _idFilterList = new List<string>();
        private string _inCompleteFolder = @"InComplete\";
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
                //no Log folder; do nothing
                if (!Directory.Exists(LogFolder)) return null;

                var cacheFolder = _cacheFolder;
                if (!cacheFolder.IsPathRooted())
                    cacheFolder = Path.Combine(_logFolder, _cacheFolder);
                if (!Directory.Exists(cacheFolder))
                {
                    Directory.CreateDirectory(cacheFolder);
                }
                return cacheFolder;
            }
            set { _cacheFolder = value; }
        }

        public string InCompleteFolder
        {
            get
            {
                //no Log folder; do nothing
                if (!Directory.Exists(LogFolder)) return null;

                var inCompleteFolder = _inCompleteFolder;
                if (!inCompleteFolder.IsPathRooted())
                    inCompleteFolder = Path.Combine(_logFolder, _inCompleteFolder);
                if (!Directory.Exists(inCompleteFolder))
                {
                    Directory.CreateDirectory(inCompleteFolder);
                }
                return inCompleteFolder;
            }
            set { _inCompleteFolder = value; }
        }

        /// <summary>
        ///     Gets or sets the history folder.
        /// </summary>
        /// <value>The history folder for Analysis Objects, not Full path.</value>
        public string HistoryFolder
        {
            get
            {
                //no Log folder; do nothing
                if (!Directory.Exists(LogFolder)) return null;

                var historyFolder = _historyFolder;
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
                //no Log folder; do nothing
                if (!Directory.Exists(LogFolder)) return null;
                var bkFolder = _backupFolder;
                if (!bkFolder.IsPathRooted()) bkFolder = Path.Combine(_logFolder, _backupFolder);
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
            get { return _logFileFilter.Distinct().ToList(); }
            set { _logFileFilter = value.Distinct().ToList(); }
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

        public bool HasHeaderRecord { get; set; }


        public LogFormatType LogFormatType { get; set; }

        public TimeSpan CachePeriod { get; set; }

        /// <summary>
        ///     Gets or sets the identifier filter list.（NA)
        /// </summary>
        /// <value>The identifier filter list.</value>
        /// Todo:
        [JsonIgnore]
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
        /// Todo:
        
        [JsonIgnore]
        public bool UpdateLogOnCall { get; set; }

        public string StatusDbServer { get; set; }
        public string StatusDatabase { get; set; }
        public bool StatusDbIntegratedSecurity { get; set; }

        public string StatusDbUsername { get; set; }
        public string StatusDbPassword { get; set; }

        public string StatusCalcProfilePath { get; set; }

        public TimeSpan StatusDbGroomingPeriod { get; set; }
        [JsonIgnore]
        public virtual StatusServerConfiguration GetStatusServerConfiguration
        {
            get
            {
                if (StatusCalcProfilePath.IsEmpty() ||
                    StatusDbServer.IsEmpty()) return null;
                return new StatusServerConfiguration(
                    StatusCalcProfilePath,
                    StatusDbServer,
                    StatusDatabase,
                    StatusDbIntegratedSecurity,
                    StatusDbUsername,
                    StatusDbPassword)
                {
                    DbGroomingPeriod = StatusDbGroomingPeriod
                };
            }
        }
        [JsonIgnore]
        public string IndexFile
        {
            get
            {
                //no Log folder; do nothing
                if (!Directory.Exists(LogFolder)) return null;

                var indexFolder = Path.Combine(LogFolder, ".index");
                if (!Directory.Exists(indexFolder))
                {
                    Directory.CreateDirectory(indexFolder);
                }
                return Path.Combine(indexFolder, @"Index");
            }
        }
        [JsonIgnore]
        public virtual string IndexFileLock
        {
            get { return IndexFile + ".lock"; }
        }

        [JsonIgnore]
        public virtual List<string> CurrentLogs { get; set; }
        [JsonIgnore]
        public virtual List<LogFileIndex> LogIndex { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }

        public static LogFileConfiguration LogFolderSet(string logFolder)
        {
            return new LogFileConfiguration
            {
                LogFolder = logFolder,
                HasHeaderRecord = true
            };
        }
    }
}