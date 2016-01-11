// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DashboardConfiguration.cs" company="">
//   
// </copyright>
// <summary>
//   The dashboard configuration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using log4net;

    using Newtonsoft.Json;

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

        /// <summary>
        ///     The _cache folder.
        /// </summary>
        private string _cacheFolder = string.Empty;

        /// <summary>
        ///     The _cache file name.
        /// </summary>
        private string _cacheFileName = string.Empty;

        /// <summary>
        ///     The _config file path.
        /// </summary>
        private string _configFilePath;

        private TimeSpan _cacheDbTime;

        private TimeSpan _caheRepoTime;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DashboardConfiguration" /> class.
        /// </summary>
        public DashboardConfiguration()
        {
            _caheRepoTime = TimeSpan.FromSeconds(10);
            AlertStateColor = new AlertStateColor();
            _cacheDbTime = TimeSpan.FromMinutes(2);
            _cacheFolder = Path.Combine(Path.GetTempPath(), @".Cache");
            _configFilePath = Path.Combine(Path.GetTempPath(), "FsDashboard.conf");
            _cacheFileName = "FsDashboard";
            FsNagiosConfiguration = new FsNagiosConfiguration();
            FsNagiosConfiguration.CacheFolder = _cacheFolder;
            FsNagiosConfiguration.CacheDatabaseTime = _cacheDbTime;
            FsScomConfiguration = new FsScomConfiguration();
            FsScomConfiguration.CacheFolder = _cacheFolder;
            FsScomConfiguration.CacheDatabaseTime = _cacheDbTime;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DashboardConfiguration" /> class.
        /// </summary>
        /// <param name="configFilePath">
        ///     The config file path.
        /// </param>
        public DashboardConfiguration(string configFilePath)
        {
            _configFilePath = configFilePath;
        }

        /// <summary>
        ///     Gets or sets the nagios configuration.
        /// </summary>
        public FsNagiosConfiguration FsNagiosConfiguration { get; set; }

        public FsScomConfiguration FsScomConfiguration { get; set; }
        /// <summary>
        ///     Gets or sets the alert state color.
        /// </summary>
        public AlertStateColor AlertStateColor { get; set; }

        /// <summary>
        ///     Gets or sets the config file.
        /// </summary>
        public string ConfigFile
        {
            get
            {
                return Path.GetFullPath(_configFilePath);
            }

            set
            {
                SetPropertyField("ConfigFile", ref _configFilePath, value);
            }
        }

        /// <summary>
        ///     Gets or sets the cache repo time.
        /// </summary>
        public TimeSpan CacheRepoTime
        {
            get
            {
                return _caheRepoTime;
            }

            set
            {
                SetPropertyField("CacheRepoTime", ref _caheRepoTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the cache database time.
        /// </summary>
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

            set
            {
                SetPropertyField("CacheFolder", ref _cacheFolder, value);
            }
        }

        /// <summary>
        ///     Gets or sets the cache file name.
        /// </summary>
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

        /// <summary>
        ///     The get config.
        /// </summary>
        /// <param name="configFileName">
        ///     The config file name.
        /// </param>
        /// <returns>
        ///     The <see cref="DashboardConfiguration" />.
        /// </returns>
        public static DashboardConfiguration GetConfig(string configFileName)
        {
            configFileName = Path.GetFullPath(configFileName);
            return new DashboardConfiguration(configFileName).GetConfig();
        }

        /// <summary>
        ///     The get config.
        /// </summary>
        /// <returns>
        ///     The <see cref="DashboardConfiguration" />.
        /// </returns>
        public virtual DashboardConfiguration GetConfig()
        {
            try
            {
                if (File.Exists(ConfigFile))
                {
                    return ConfigFile.ReadJsonFile<DashboardConfiguration>();
                }
            }
            catch (Exception)
            {
            }

            return new DashboardConfiguration();
        }

        /// <summary>
        ///     The save config.
        /// </summary>
        public virtual void SaveConfig()
        {
            try
            {
                //Logger.Debug("Config File @ " + ConfigFile);

                var opStatus = this.WriteJsonFile(ConfigFile, jsonFormat: JsonFormatting.Indented);
                Logger.Debug("Save Config." + opStatus.Message);
                if (!opStatus.Status)
                {
                    Logger.Warn(opStatus.ToJsonNullIgnore());
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Save Config Error".Add(exp.Message, _configFilePath, this.ToJsonNullIgnore()), exp);
            }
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