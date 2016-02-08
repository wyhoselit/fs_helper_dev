namespace FsDashboard.Repository.Models
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Nagios.Model;

    using log4net;

    #endregion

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
            :this("",3306,"","","")
        {
        }

        public FsNagiosConfiguration(string server, int port, string database, string username, string password)
        {
            this._mysqlServer = server;
            this._mysqlPort = port;
            this._mysqlDataBase = database;
            this._mysqlUserName = username;
            this._mysqlPassword = password.Encrypt();
            this._cacheFolder = Path.Combine(Path.GetTempPath(), ".Cache");
            this._cacheDatabaseTime = TimeSpan.FromMinutes(3);
            this.DefaultPerformanceFilters = new List<NagiosServiceStateFilter>();
            this.DefaultServiceStateFilters = new List<NagiosServiceStateFilter>();
        }

        public string MysqlServer
        {
            get
            {
                return this._mysqlServer;
            }
            set
            {
                this.SetPropertyField("MysqlServer", ref this._mysqlServer, value);
            }
        }

        public int MysqlPort
        {
            get
            {
                return this._mysqlPort;
                ;
            }
            set
            {
                this.SetPropertyField("MysqlPort", ref this._mysqlPort, value);
            }
        }

        public string MysqlDatabase
        {
            get
            {
                return this._mysqlDataBase;
            }
            set
            {
                this.SetPropertyField("MysqlDatabase", ref this._mysqlDataBase, value);
            }
        }

        public string MysqlUsername
        {
            get
            {
                return this._mysqlUserName;
            }
            set
            {
                this.SetPropertyField("MysqlUsername", ref this._mysqlUserName, value);
            }
        }

        public string MysqlPassword
        {
            get
            {
                return this._mysqlPassword;
            }
            set
            {
                this.SetPropertyField("MysqlPassword", ref this._mysqlPassword, value);
            }
        }

        public TimeSpan CacheDatabaseTime
        {
            get
            {
                return this._cacheDatabaseTime;
            }
            set
            {
                this.SetPropertyField("CacheDatabaseTime", ref this._cacheDatabaseTime, value);
            }
        }

        public List<NagiosServiceStateFilter> DefaultServiceStateFilters { get; set; }

        public List<NagiosServiceStateFilter> DefaultPerformanceFilters { get; set; }

        public string CacheFolder
        {
            get
            {
                return Path.GetFullPath(this._cacheFolder);
            }
            set
            {
                if (value.IsNotNull())
                { 
                    //Logger.Debug("FsNagiosConfiguration set CacheFolder: " + value);
                    this.SetPropertyField("CacheFolder", ref this._cacheFolder, value);
                }
               
            }
        }

        public bool IsComplete
        {
            get
            {
                return !(this.MysqlServer.IsEmpty() 
                    || this.MysqlPort.IsNull() 
                    || this.MysqlDatabase.IsEmpty());
            }
        }

        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            
            if (field.IsNotNull() && !field.Equals(newValue)  )
            {
                field = newValue;
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}