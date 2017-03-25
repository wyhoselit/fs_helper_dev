using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using Foreshow.Helper;
using log4net;

namespace FSHelper.Nagios.Model
{
    #region

    

    #endregion

    public class NagiosConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private TimeSpan _cacheDbTime;
        private string _cacheFileName = string.Empty;
        private string _cacheFolder = string.Empty;
        private MysqlDbSetting _mysqlDb = new MysqlDbSetting();

        public NagiosConfiguration() :
            this(string.Empty, 0, string.Empty, string.Empty, string.Empty)
        {
        }

        public NagiosConfiguration(string mysqlServer, int port, string mysqlDatabase, string username, string password)
        {
            _mysqlDb = new MysqlDbSetting
            {
                Server = mysqlServer,
                Database = mysqlDatabase,
                UserName = username,
                Password = password,
                Port = port
            };
            _cacheDbTime = TimeSpan.FromMinutes(3);
            _cacheFolder = Path.Combine(Path.GetTempPath(), ".Cache");
            _cacheFileName = "Nagios";
            _mysqlDb.PropertyChanged += MysqlDb_Changed;
        }

        public MysqlDbSetting Mysql
        {
            get { return _mysqlDb; }
            set { SetPropertyField("Mysql", ref _mysqlDb, value); }
        }

        public TimeSpan CacheDatabaseTime
        {
            get
            {
                return _cacheDbTime;
                ;
            }
            set { SetPropertyField("CacheDatabaseTime", ref _cacheDbTime, value); }
        }

        public string CacheFolder
        {
            get
            {
                try
                {
                    if (_cacheFolder.IsEmpty())
                    {
                        return Path.Combine(Path.GetTempPath(), ".Cache");
                        ;
                    }
                    _cacheFolder = Path.GetFullPath(_cacheFolder);

                    if (!Directory.Exists(_cacheFolder))
                    {
                        Directory.CreateDirectory(_cacheFolder);
                    }
                    if (Directory.Exists(_cacheFolder))
                    {
                        return _cacheFolder;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("CreateCacheFolder Error".Add(exp.Message), exp);
                }

                return Path.Combine(Path.GetTempPath(), ".Cache");
                ;
            }
            set { SetPropertyField("CacheFolder", ref _cacheFolder, value); }
        }

        public string CacheFileName
        {
            get { return _cacheFileName; }
            set { SetPropertyField("CacheFileName", ref _cacheFileName, value); }
        }

        public virtual string NagiosCachePath
        {
            get
            {
                return Path.Combine(
                    CacheFolder,
                    "{0}-{1}-{2}-{3}.db".FormatString(
                        _cacheFileName,
                        Mysql.Server,
                        Mysql.Port,
                        Mysql.Database));
            }
        }

        private void MysqlDb_Changed(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(new PropertyChangedEventArgs("MysqlDb"));
        }

        public virtual string GetConfigId()
        {
            return "{0}-{1}-{2}-{3}".FormatString(
                Mysql.Server,
                Mysql.Port,
                Mysql.Database,
                Mysql.UserName);
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            //http://stackoverflow.com/questions/2246777/raise-an-event-whenever-a-propertys-value-changed
            var handler = PropertyChanged;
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
    }
}