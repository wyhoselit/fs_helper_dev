// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogFileConfiguration.cs" company="">
//   
// </copyright>
// <summary>
//   Class LogFileConfiguration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Foreshow.Helper.Model;
    using Foreshow.Helper.Status.Model;

    using Newtonsoft.Json;

    #endregion

    /// <summary>
    ///     Class LogFileConfiguration.
    /// </summary>
    public class LogFileConfiguration
    {
        /// <summary>
        /// The _backup folder.
        /// </summary>
        private string _backupFolder = @"Backup\";

        /// <summary>
        /// The _backup period.
        /// </summary>
        private TimeSpan _backupPeriod = TimeSpan.FromHours(1);

        /// <summary>
        /// The _cache folder.
        /// </summary>
        private string _cacheFolder = @"Cache\";

        /// <summary>
        /// The _delimiter.
        /// </summary>
        private string _delimiter = ",";

        /// <summary>
        /// The _history folder.
        /// </summary>
        private string _historyFolder = @"History\";

        /// <summary>
        /// The _history period.
        /// </summary>
        private TimeSpan _historyPeriod = TimeSpan.FromDays(1);

        /// <summary>
        /// The _id filter list.
        /// </summary>
        private List<string> _idFilterList = new List<string>();

        /// <summary>
        /// The _in complete folder.
        /// </summary>
        private string _inCompleteFolder = @"InComplete\";

        /// <summary>
        /// The _log file filter.
        /// </summary>
        private List<string> _logFileFilter = new List<string> { ".csv" };

        /// <summary>
        /// The _log folder.
        /// </summary>
        private string _logFolder = @"Log\";

        /// <summary>
        /// Initializes a new instance of the <see cref="LogFileConfiguration"/> class.
        /// </summary>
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
            get
            {
                return _logFolder;
            }

            set
            {
                _logFolder = value;
            }
        }

        /// <summary>
        ///     Gets or sets the cache folder.
        /// </summary>
        /// <value>The cache folder inside LogFolder, not Full path.</value>
        public string CacheFolder
        {
            get
            {
                // no Log folder; do nothing
                if (!Directory.Exists(LogFolder))
                {
                    return null;
                }

                var cacheFolder = _cacheFolder;
                if (!cacheFolder.IsPathRooted())
                {
                    cacheFolder = Path.Combine(_logFolder, _cacheFolder);
                }

                if (!Directory.Exists(cacheFolder))
                {
                    Directory.CreateDirectory(cacheFolder);
                }

                return cacheFolder;
            }

            set
            {
                _cacheFolder = value;
            }
        }

        /// <summary>
        /// Gets or sets the in complete folder.
        /// </summary>
        public string InCompleteFolder
        {
            get
            {
                // no Log folder; do nothing
                if (!Directory.Exists(LogFolder))
                {
                    return null;
                }

                var inCompleteFolder = _inCompleteFolder;
                if (!inCompleteFolder.IsPathRooted())
                {
                    inCompleteFolder = Path.Combine(_logFolder, _inCompleteFolder);
                }

                if (!Directory.Exists(inCompleteFolder))
                {
                    Directory.CreateDirectory(inCompleteFolder);
                }

                return inCompleteFolder;
            }

            set
            {
                _inCompleteFolder = value;
            }
        }

        /// <summary>
        ///     Gets or sets the history folder.
        /// </summary>
        /// <value>The history folder for Analysis Objects, not Full path.</value>
        public string HistoryFolder
        {
            get
            {
                // no Log folder; do nothing
                if (!Directory.Exists(LogFolder))
                {
                    return null;
                }

                var historyFolder = _historyFolder;
                if (!historyFolder.IsPathRooted())
                {
                    historyFolder = Path.Combine(_logFolder, _historyFolder);
                }

                if (!Directory.Exists(historyFolder))
                {
                    Directory.CreateDirectory(historyFolder);
                }

                return historyFolder;
            }

            set
            {
                _historyFolder = value;
            }
        }

        /// <summary>
        ///     Gets or sets the history save period.
        /// </summary>
        /// <value>The history save period. Default: 1 Day</value>
        public TimeSpan HistorySavePeriod
        {
            get
            {
                return _historyPeriod;
            }

            set
            {
                _historyPeriod = value;
            }
        }

        /// <summary>
        ///     Gets or sets the backup folder.
        /// </summary>
        /// <value>The backup folder for raw Log.</value>
        public string BackupFolder
        {
            get
            {
                // no Log folder; do nothing
                if (!Directory.Exists(LogFolder))
                {
                    return null;
                }

                var bkFolder = _backupFolder;
                if (!bkFolder.IsPathRooted())
                {
                    bkFolder = Path.Combine(_logFolder, _backupFolder);
                }

                if (!Directory.Exists(bkFolder))
                {
                    Directory.CreateDirectory(bkFolder);
                }

                return bkFolder;
            }

            set
            {
                _backupFolder = value;
            }
        }

        /// <summary>
        ///     Gets or sets the backup save period.
        /// </summary>
        /// <value>The backup save period. Default: 1 Hour</value>
        public TimeSpan BackupSavePeriod
        {
            get
            {
                return _backupPeriod;
            }

            set
            {
                _backupPeriod = value;
            }
        }

        /// <summary>
        /// Gets or sets the log file filter.
        /// </summary>
        public List<string> LogFileFilter
        {
            get
            {
                return _logFileFilter.Distinct().ToList();
            }

            set
            {
                _logFileFilter = value.Distinct().ToList();
            }
        }

        /// <summary>
        ///     Gets or sets the delimiter.
        /// </summary>
        /// <value>The delimiter.</value>
        public string Delimiter
        {
            get
            {
                return _delimiter;
            }

            set
            {
                _delimiter = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether has header record.
        /// </summary>
        public bool HasHeaderRecord { get; set; }

        /// <summary>
        /// Gets or sets the log format type.
        /// </summary>
        public LogFormatType LogFormatType { get; set; }

        /// <summary>
        /// Gets or sets the cache period.
        /// </summary>
        public TimeSpan CachePeriod { get; set; }

        /// <summary>
        ///     Gets or sets the identifier filter list.（NA)
        /// </summary>
        /// <value>The identifier filter list.</value>
        /// Todo:
        [JsonIgnore]
        public List<string> IdFilterList
        {
            get
            {
                return _idFilterList;
            }

            set
            {
                _idFilterList = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether [update log on call].
        ///     If you want to update raw log files in every method call set to true.
        /// </summary>
        /// <value><c>true</c> if [update log on call]; otherwise, <c>false (Default)</c>.</value>
        /// Todo:
        [JsonIgnore]
        public bool UpdateLogOnCall { get; set; }

        /// <summary>
        /// Gets or sets the status db server.
        /// </summary>
        public string StatusDbServer { get; set; }

        /// <summary>
        /// Gets or sets the status database.
        /// </summary>
        public string StatusDatabase { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether status db integrated security.
        /// </summary>
        public bool StatusDbIntegratedSecurity { get; set; }

        /// <summary>
        /// Gets or sets the status db username.
        /// </summary>
        public string StatusDbUsername { get; set; }

        /// <summary>
        /// Gets or sets the status db password.
        /// </summary>
        public string StatusDbPassword { get; set; }

        /// <summary>
        /// Gets or sets the status calc profile path.
        /// </summary>
        public string StatusCalcProfilePath { get; set; }

        /// <summary>
        /// Gets or sets the status db grooming period.
        /// </summary>
        public TimeSpan StatusDbGroomingPeriod { get; set; }

        /// <summary>
        /// Gets the get status server configuration.
        /// </summary>
        [JsonIgnore]
        public virtual StatusServerConfiguration GetStatusServerConfiguration
        {
            get
            {
                if (StatusCalcProfilePath.IsEmpty() || StatusDbServer.IsEmpty())
                {
                    return null;
                }

                return new StatusServerConfiguration(
                    StatusCalcProfilePath, 
                    StatusDbServer, 
                    StatusDatabase, 
                    StatusDbIntegratedSecurity, 
                    StatusDbUsername, 
                    StatusDbPassword) {
                                         DbGroomingPeriod = StatusDbGroomingPeriod 
                                      };
            }
        }

        /// <summary>
        /// Gets the index file.
        /// </summary>
        [JsonIgnore]
        public string IndexFile
        {
            get
            {
                // no Log folder; do nothing
                if (!Directory.Exists(LogFolder))
                {
                    return null;
                }

                var indexFolder = Path.Combine(LogFolder, ".index");
                if (!Directory.Exists(indexFolder))
                {
                    Directory.CreateDirectory(indexFolder);
                }

                return Path.Combine(indexFolder, @"Index");
            }
        }

        /// <summary>
        /// Gets the index file lock.
        /// </summary>
        [JsonIgnore]
        public virtual string IndexFileLock
        {
            get
            {
                return IndexFile + ".lock";
            }
        }

        /// <summary>
        /// Gets or sets the current logs.
        /// </summary>
        [JsonIgnore]
        public virtual List<string> CurrentLogs { get; set; }

        /// <summary>
        /// Gets or sets the log index.
        /// </summary>
        [JsonIgnore]
        public virtual List<LogFileIndex> LogIndex { get; set; }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }

        /// <summary>
        /// The log folder set.
        /// </summary>
        /// <param name="logFolder">
        /// The log folder.
        /// </param>
        /// <returns>
        /// The <see cref="LogFileConfiguration"/>.
        /// </returns>
        public static LogFileConfiguration LogFolderSet(string logFolder)
        {
            return new LogFileConfiguration { LogFolder = logFolder, HasHeaderRecord = true };
        }
    }
}