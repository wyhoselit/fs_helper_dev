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

        private bool _autoUpdateCache = false;

        private TimeSpan _caheRepoTime;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DashboardConfiguration" /> class.
        /// </summary>
        public DashboardConfiguration()
        {
            this._caheRepoTime = TimeSpan.FromSeconds(10);
            this._cacheFolder = Path.Combine(Path.GetTempPath(), @".Cache");
            this._cacheFileName = "FsDashboard";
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

        public bool AutoUpdateCache
        {
            get
            {
                return this._autoUpdateCache;
            }

            set
            {
                this.SetPropertyField("AutoUpdateCache", ref this._autoUpdateCache, value);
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