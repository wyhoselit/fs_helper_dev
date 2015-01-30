using System;
using System.Collections.Generic;
using System.IO;

namespace Foreshow.Helper.FET.Model
{
    public class LogFileConfiguration
    {
        private string _cacheFolder = @"Cache\";
        private string _cacheName = @"trafficLog.bin";
        private string _backupFolder = @"Backup\";
        private string _historyFolder = @"History\";
        private TimeSpan _historyPeriod = new TimeSpan(1,0,0,0);
        private TimeSpan _backupPeriod = new TimeSpan(1,0,0);
        private string _logFolder = @"Log\";
        private List<string> _logFileFilter = new List<string>() { ".csv" };
        private string _delimiter = ",";
        private List<string> _idFilterList = new List<string>();

        public string LogFolder
        {
            get { return _logFolder; }
            set { _logFolder = value; }
        }

        public string CacheFolder
        {
            get
            {
                var cacheFolder = Path.Combine(_logFolder, _cacheFolder);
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
        public string HistoryFolder
        {
            get
            {
                var historyFolder = Path.Combine(_logFolder, _historyFolder);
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
        public TimeSpan HistorySavePeriod
        {
            get { return _historyPeriod; }
            set
            {
                _historyPeriod = value;
            }
        }

        public string CacheName
        {
            get { return Path.Combine(_logFolder, _cacheFolder, _cacheName); }
            set { _cacheName = value; }
        }

        public string BackupFolder
        {
            get
            {
                var bkFolder = Path.Combine(_logFolder, _backupFolder);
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
        public TimeSpan BackupSavePeriod
        {
            get { return _backupPeriod; }
            set
            {
                _backupPeriod = value;
            }
        }
        public List<string> LogFileFilter
        {
            get { return _logFileFilter; }
            set { _logFileFilter = value; }
        }

        public string Delimiter
        {
            get { return _delimiter; }
            set { _delimiter = value; }
        }

        public List<string> IdFilterList
        {
            get { return _idFilterList; }
            set { _idFilterList = value; }
        }

        public LogFormatType LogFormatType { get; set; }
    }
}