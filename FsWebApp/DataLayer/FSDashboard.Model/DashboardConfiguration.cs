// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DashboardConfiguration.cs" company="">
//   
// </copyright>
// <summary>
//   The dashboard configuration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using Foreshow.Helper;
using log4net;
using Newtonsoft.Json;

namespace FsDashboard.Model
{
    #region

    

    #endregion

    /// <summary>
    ///     The dashboard configuration.
    /// </summary>
    public class DashboardConfiguration
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private bool _autoUpdateCache;
        private bool _useSqLiteCache;
        private TimeSpan _autoUpdateRate = TimeSpan.FromMinutes(1);

        /// <summary>
        ///     The _cache file name.
        /// </summary>
        private string _cacheFileName = string.Empty;

        /// <summary>
        ///     The _cache folder.
        /// </summary>
        private string _cacheFolder = string.Empty;

        private TimeSpan _cacheRepoTime;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DashboardConfiguration" /> class.
        /// </summary>
        public DashboardConfiguration()
        {
            _cacheRepoTime = TimeSpan.FromSeconds(10);
            _cacheFolder = Path.Combine(Path.GetTempPath(), @".Cache");
            _cacheFileName = "FsDashboard";
            _useSqLiteCache = false;
        }

        /// <summary>
        ///     Gets or sets the cache repo time.
        /// </summary>
        public TimeSpan CacheRepoTime
        {
            get { return _cacheRepoTime; }

            set { SetPropertyField("CacheRepoTime", ref _cacheRepoTime, value); }
        }

        public TimeSpan CacheWebTime { get; set; } = TimeSpan.FromSeconds(15);

        public bool AutoUpdateCache
        {
            get { return _autoUpdateCache; }

            set { SetPropertyField("AutoUpdateCache", ref _autoUpdateCache, value); }
        }

        public TimeSpan AutoUpdateRate
        {
            get { return _autoUpdateRate; }

            set { SetPropertyField("AutoUpdateRate", ref _autoUpdateRate, value); }
        }

        public bool UseSqLiteCache
        {
            get { return _useSqLiteCache; }
            set { SetPropertyField("UseSqLiteCache", ref _useSqLiteCache, value); }
        }
        /// <summary>
        ///     Gets or sets the cache folder.
        /// </summary>
        public string CacheFolder
        {
            get
            {
                try
                {
                    _cacheFolder = Path.GetFullPath(_cacheFolder);
                    if (!Directory.Exists(_cacheFolder))
                    {
                        Directory.CreateDirectory(_cacheFolder);
                    }

                    if (Directory.Exists(_cacheFolder))
                    {
                        //Logger.Debug("DashboardConfiguration Cache Folder: " + _cacheFolder);
                        return _cacheFolder;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("CreateCacheFolder Error".Add(exp.Message), exp);
                }
                Logger.Debug("DashboardConfiguration Cache Folder from Temp?? " + Path.GetTempPath());
                return Path.GetTempPath();
            }

            set { SetPropertyField("CacheFolder", ref _cacheFolder, value); }
        }

        /// <summary>
        ///     Gets or sets the cache file name.
        /// </summary>
        public string CacheFileName
        {
            get { return _cacheFileName; }

            set { SetPropertyField("CacheFileName", ref _cacheFileName, value); }
        }
        

        /// <summary>
        ///     Gets the sq lite cache path.
        /// </summary>
        [JsonIgnore]
        public virtual string SQLiteCachePath
        {
            get
            {
                var cachePath = Path.Combine(CacheFolder, "{0}.db".FormatString(_cacheFileName));
                //Logger.Debug("SQLiteCachePath: " + Path.GetFullPath(cachePath));
                return cachePath;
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
            var handler = PropertyChanged;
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
            if (!field.Equals(newValue))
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