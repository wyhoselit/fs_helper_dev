// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DashboardConfiguration.cs" company="">
//   
// </copyright>
// <summary>
//   The dashboard configuration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Models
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
            this._caheRepoTime = TimeSpan.FromSeconds(10);
            this.AlertStateColor = new AlertStateColor();
            this._cacheDbTime = TimeSpan.FromMinutes(2);
            this._cacheFolder = Path.Combine(Path.GetTempPath(), @".Cache");
            this._configFilePath = Path.Combine(Path.GetTempPath(), "FsDashboard.conf");
            this._cacheFileName = "FsDashboard";
            this.FsNagiosConfigurations = new List<FsNagiosConfiguration>();

            this.FsNagiosConfiguration = new FsNagiosConfiguration();
            this.FsNagiosConfiguration.CacheFolder = this._cacheFolder;
            this.FsNagiosConfiguration.CacheDatabaseTime = this._cacheDbTime;
            
            this.FsScomConfigurations = new List<FsScomConfiguration>();
            this.FsScomConfiguration = new FsScomConfiguration();
            this.FsScomConfiguration.CacheFolder = this._cacheFolder;
            this.FsScomConfiguration.CacheDatabaseTime = this._cacheDbTime;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DashboardConfiguration" /> class.
        /// </summary>
        /// <param name="configFilePath">
        ///     The config file path.
        /// </param>
        public DashboardConfiguration(string configFilePath)
        {
            this._configFilePath = configFilePath;
        }

        /// <summary>
        ///     Gets or sets the nagios configuration.
        /// </summary>
        public FsNagiosConfiguration FsNagiosConfiguration { get; set; }

        public List<FsNagiosConfiguration> FsNagiosConfigurations { get; set; }

        public FsScomConfiguration FsScomConfiguration { get; set; }

        public List<FsScomConfiguration> FsScomConfigurations { get; set; }
 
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
                return Path.GetFullPath(this._configFilePath);
            }

            set
            {
                this.SetPropertyField("ConfigFile", ref this._configFilePath, value);
            }
        }

        /// <summary>
        ///     Gets or sets the cache repo time.
        /// </summary>
        public TimeSpan CacheRepoTime
        {
            get
            {
                return this._caheRepoTime;
            }

            set
            {
                this.SetPropertyField("CacheRepoTime", ref this._caheRepoTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the cache database time.
        /// </summary>
        public TimeSpan CacheDatabaseTime
        {
            get
            {
                return this._cacheDbTime;
            }

            set
            {
                this.SetPropertyField("CacheDatabaseTime", ref this._cacheDbTime, value);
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
                    this._cacheFolder = Path.GetFullPath(this._cacheFolder);
                    if (!Directory.Exists(this._cacheFolder))
                    {
                        Directory.CreateDirectory(this._cacheFolder);
                    }

                    if (Directory.Exists(this._cacheFolder))
                    {
                        //Logger.Debug("DashboardConfiguration Cache Folder: " + _cacheFolder);
                        return this._cacheFolder;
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
                this.SetPropertyField("CacheFolder", ref this._cacheFolder, value);
            }
        }

        /// <summary>
        ///     Gets or sets the cache file name.
        /// </summary>
        public string CacheFileName
        {
            get
            {
                return this._cacheFileName;
            }

            set
            {
                this.SetPropertyField("CacheFileName", ref this._cacheFileName, value);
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
                if (File.Exists(this.ConfigFile))
                {
                    return this.ConfigFile.ReadJsonFile<DashboardConfiguration>();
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

                var opStatus = this.WriteJsonFile(this.ConfigFile, jsonFormat: JsonFormatting.Indented);
                Logger.Debug("Save Config." + opStatus.Message);
                if (!opStatus.Status)
                {
                    Logger.Warn(opStatus.ToJsonNullIgnore());
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Save Config Error".Add(exp.Message, this._configFilePath, this.ToJsonNullIgnore()), exp);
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
                var cachePath = Path.Combine(this.CacheFolder, "{0}.db".FormatString(this._cacheFileName));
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
            PropertyChangedEventHandler handler = this.PropertyChanged;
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
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        ///     The property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}