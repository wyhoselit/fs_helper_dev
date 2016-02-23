using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Twm.Repository.Model
{
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    using log4net;

    public class TwmContactConfiguration
    {
        private string _baseApiUrl = string.Empty;
        private string _cacheFolder = string.Empty;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private TimeSpan _cacheDbTime;


        public TwmContactConfiguration()
        {
            _cacheDbTime = TimeSpan.FromDays(1);
        }

        public string BaseApiUrl { 
            get
            {
                return _baseApiUrl;
            }
            set
            {
                SetPropertyField("BaseApiUrl", ref _baseApiUrl, value);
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
            }
            set
            {
                SetPropertyField("CacheFolder", ref _cacheFolder, value);
            }
        }

        public virtual string CachePath
        {
            get
            {
                return Path.Combine(
                    CacheFolder,
                    "TwmContact.db");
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
