using System.Collections.Generic;

namespace Foreshow.Helper.FET.Model
{
    public class LogFileSetting
    {
        public string LogFolder { get; set; }

        private string _logFileFilter = "*.csv";

        public string LogFileFilter
        {
            get { return _logFileFilter; }
            set { _logFileFilter = value; }
        }

        private string _splitChar = ",";

        public string SplitChar
        {
            get { return _splitChar; }
            set { _splitChar = value; }
        }

        public string ProcessFolder { get; set; }

        public string BackupFolder { get; set; }

        private List<string> _idFilterList = new List<string>();

        public List<string> IdFilterList
        {
            get { return _idFilterList; }
            set { _idFilterList = value; }
        }

        public LogFormatType LogFormatType { get; set; }

    }
}