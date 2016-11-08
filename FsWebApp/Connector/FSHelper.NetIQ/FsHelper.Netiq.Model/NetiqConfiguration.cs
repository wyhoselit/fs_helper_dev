using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Netiq.Model
{
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;
    using Foreshow.Helper.Windows;

    using log4net;

    public class NetiqConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private string _cacheFolder = String.Empty;

        private string _cacheFileName = String.Empty;

        private TimeSpan _cacheDbTime;

        private DbSetting _netiqDb = new DbSetting();
        private double _outedateHours =0;

        public NetiqConfiguration()
            : this(new DbSetting())
        {
            
        }

        public NetiqConfiguration(DbSetting dbSetting)
        {
            if (dbSetting.IsNull())
            {
                Logger.Error("NetIQ Configuration: Db Setting is null?");
                throw new ArgumentNullException("DbSetting not defined.");
            }
            _netiqDb.PropertyChanged += _netiqDb_PropertyChanged;
            _netiqDb = dbSetting;
            _cacheFileName = "Netiq";
            _cacheDbTime = TimeSpan.FromMinutes(3);
            _cacheFolder = Path.Combine(Path.GetTempPath(), ".Cache");
        }


        void _netiqDb_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(new PropertyChangedEventArgs("NetiqDb"));
        }

        public DbSetting NetiqDb
        {
            get
            {
                return _netiqDb;
            }
            set
            {
                SetPropertyField("NetiqDb", ref _netiqDb, value);
            }
        }

        public TimeSpan CacheDatabaseTime
        {
            get
            {
                return _cacheDbTime;
            }
            set
            {
                SetPropertyField("CacheDatabaseTime", ref _cacheDbTime, value);
            }
        }

        public double OutdateHours
        {
            get
            {
                return _outedateHours;
            }
            set
            {
                SetPropertyField("OutdateHours", ref _outedateHours, value);
            }
        }


        public string CacheFolder
        {
            get
            {
                try
                {
                    if (_cacheFolder.IsEmpty()) return Path.Combine(Path.GetTempPath(), ".Cache");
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

        public virtual string NetiqCachePath
        {
            get
            {
                return Path.Combine(
                    CacheFolder,
                    "{0}-{1}-{2}.db".FormatString(
                        _cacheFileName,
                        _netiqDb.DataSource.GetValidPath(),
                        _netiqDb.Database));
            }
        }

        public string GetConfigId()
        {
            return "{0}-{1}-{2}".FormatString(
                       _netiqDb.DataSource,
                       _netiqDb.Database,
                       _netiqDb.UserName);
        }

        #region PropertyChanged

        /// <summary>
        ///     The on property changed.
        /// </summary>
        /// <param name="e">
        ///     The e.
        /// </param>
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        /// <summary>
        ///     The set property field.
        /// </summary>
        /// <param name="propertyName">
        ///     The property name.
        /// </param>
        /// <param name="field">
        ///     The field.
        /// </param>
        /// <param name="newValue">
        ///     The new value.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        ///     The property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion


    }
}
