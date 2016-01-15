using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model
{
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Nagios.Model;

    using log4net;

    using Newtonsoft.Json;

    public class FsNagiosConfiguration
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private int _mysqlPort = 3306;

        private string _mysqlServer;

        private string _mysqlDataBase;

        private string _mysqlUserName;

        private string _mysqlPassword;

        private TimeSpan _cacheDatabaseTime;

        private string _cacheFolder = string.Empty;

        public FsNagiosConfiguration()
        {
            _cacheFolder = Path.Combine(Path.GetTempPath(), ".Cache");
        }

        public FsNagiosConfiguration(string server,
            int port,
            string database,
            string username,
            string password)
        {
            _mysqlServer = server;
            _mysqlPort = port;
            _mysqlDataBase = database;
            _mysqlUserName = username;
            _mysqlPassword = password.Encrypt();
            _cacheFolder = Path.Combine(Path.GetTempPath(), ".Cache");
            _cacheDatabaseTime = TimeSpan.FromMinutes(3);
        }

        public string MySqlServer
        {
            get
            {
                return _mysqlServer;
            }
            set
            {
                SetPropertyField("MySqlServer", ref  _mysqlServer, value);
            }
        }

        public int MysqlPort
        {
            get
            {
                return _mysqlPort;;
            }
            set
            {
                SetPropertyField("MysqlPort", ref  _mysqlPort, value);
            }
        }

        public string MysqlDatabase
        {
            get
            {
                return _mysqlDataBase;
            }
            set
            {
                SetPropertyField("MysqlDatabase", ref  _mysqlDataBase, value);
            }
        }
        public string MySqlUsername
        {
            get
            {
                return _mysqlUserName;
            }
            set
            {
                SetPropertyField("MySqlUsername", ref  _mysqlUserName, value);
            }
        }

        public string MysqlPassword
        {
            get
            {
                return _mysqlPassword;
            }
            set
            {
                SetPropertyField("MysqlPassword", ref  _mysqlPassword, value);
            }
        }

        public TimeSpan CacheDatabaseTime
        {
            get
            {
                return _cacheDatabaseTime;
            }
            set
            {
                SetPropertyField("CacheDatabaseTime", ref  _cacheDatabaseTime, value);
            }
        }

        public NagiosServiceStateFilter DefaultServiceStateFilter { get; set; }
        public NagiosServiceStateFilter DefaultPerformanceFilter { get; set; }

        public string CacheFolder
        {
            get
            {
                return Path.GetFullPath(_cacheFolder);
            }
            set
            {
                //Logger.Debug("FsNagiosConfiguration set CacheFolder: " + value);
                SetPropertyField("CacheFolder", ref  _cacheFolder, value);
            }
        }

        public bool IsComplete
        {
            get
            {
                return !(MySqlServer.IsEmpty() || MysqlPort.IsNull() || MysqlDatabase.IsEmpty());
            }
        }

        #region PropertyChanged
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged; 
        #endregion
    }
}
