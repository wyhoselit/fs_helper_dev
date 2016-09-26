namespace FSHelper.Scom.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;
    using Foreshow.Helper.Windows;

    using log4net;

    #endregion

    public class ScomConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private string _cacheFolder = String.Empty;

        private string _cacheFileName = String.Empty;

        private TimeSpan _cacheDbTime;

        private DbSetting _scomDb = new DbSetting();
        private string _scomWebUrl;

        public ScomConfiguration()
            : this(new DbSetting())
        {
        }

        public ScomConfiguration(DbSetting dbSetting)
        {
            if (dbSetting.IsNull())
            {
                Logger.Error("ScomConfiguration: Db Setting is null?");
                throw new ArgumentException("DbSetting not defined.");
            }

            _scomDb.PropertyChanged += _scomDb_PropertyChanged;

            _scomDb = dbSetting;
            _cacheFileName = "Scom";
            _cacheDbTime = TimeSpan.FromMinutes(3);
            _cacheFolder = Path.Combine(Path.GetTempPath(), ".Cache");
        }

        private void _scomDb_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(new PropertyChangedEventArgs("ScomDb"));
        }

        public DbSetting ScomDb
        {
            get
            {
                return _scomDb;
            }
            set
            {
                SetPropertyField("ScomDb", ref _scomDb, value);
            }
        }

        public string ScomWebUrl
        {
            get
            {
                return _scomWebUrl;
            }
            set
            {
                SetPropertyField("ScomWebUrl", ref _scomWebUrl, value);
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

        public virtual string ScomCachePath
        {
            get
            {
                return Path.Combine(
                    CacheFolder,
                    "{0}-{1}-{2}.db".FormatString(
                        _cacheFileName,
                        _scomDb.DataSource.GetValidPath(),
                        _scomDb.Database));
            }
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