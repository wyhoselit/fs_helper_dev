namespace FSHelper.Nagios.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using log4net;

    #endregion

    public class NagiosConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private string _cacheFolder = String.Empty;

        private string _cacheFileName = String.Empty;

        private TimeSpan _cacheDbTime;

        public MysqlDbSetting Mysql { get; set; }

        public NagiosConfiguration():
            this(string.Empty,0, string.Empty,string.Empty,String.Empty)
        {
            
        }
        public NagiosConfiguration(string mysqlServer, int port, string mysqlDatabase, string username, string password)
        {
            this.Mysql = new MysqlDbSetting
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
        }

        public TimeSpan CacheDatabaseTime
        {
            get
            {
                return _cacheDbTime;
                ;
            }
            set
            {
                SetPropertyField("CacheDatabaseTime", ref _cacheDbTime, value);
            }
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
            set
            {
                SetPropertyField("CacheFolder", ref _cacheFolder, value);
            }
        }

        public string CacheFileName
        {
            get
            {
                return _cacheFileName;
            }
            set
            {
                SetPropertyField("CacheFileName", ref _cacheFileName, value);
            }
        }

        public virtual string NagiosCachePath
        {
            get
            {
                return Path.Combine(
                    CacheFolder,
                    "{0}-{1}-{2}-{3}.db".FormatString(
                        _cacheFileName,
                        this.Mysql.Server,
                        this.Mysql.Port,
                        this.Mysql.Database));
            }
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            //http://stackoverflow.com/questions/2246777/raise-an-event-whenever-a-propertys-value-changed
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
    }
}