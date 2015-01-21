using System.Collections.Generic;
using System.IO;

namespace Foreshow.Helper.FET.Model
{
    public class LogFileConfiguration
    {
        private string _processFolder = @"..\Processing\";
        private string _backupFolder = @"..\Backup\";
        private string _logFolder = @"Log\";
        private List<string> _logFileFilter = new List<string>(){".csv"};
        private string _delimiter = ",";
        private List<string> _idFilterList = new List<string>();

        public string LogFolder
        {
            get { return _logFolder; }
            set { _logFolder = value; }
        }

        public string ProcessFolder
        {
            get { return Path.Combine(_logFolder, _processFolder); }
            set { _processFolder = value; }
        }

        public string BackupFolder
        {
            get { return Path.Combine(_logFolder,_backupFolder); }
            set { _backupFolder = value; }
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