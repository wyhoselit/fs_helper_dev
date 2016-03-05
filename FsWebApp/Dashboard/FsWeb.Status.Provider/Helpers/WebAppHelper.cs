namespace FsWeb.Status.Provider.Helpers
{
    #region

    using System;
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Windows;

    using FsWeb.Status.Provider.DataItems;

    using log4net;

    using Microsoft.Win32;

    #endregion

    public class WebAppHelper
    {
        private string _baseUrl;

        private TimeSpan _cacheTime;

        private static ICache _cacheData = new InMemoryCache();

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public WebAppHelper(string baseUrl)
        {
            _baseUrl = baseUrl;
            _cacheTime = TimeSpan.FromSeconds(60);
        }
        public WebAppHelper(string baseUrl, int cacheInSec)
        {
            _baseUrl = baseUrl;
            _cacheTime = TimeSpan.FromSeconds(cacheInSec);
        }

        public OperationStatus GetData(string id)
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var query = id.GetQuery();
                        var url = "{0}/{1}".FormatString(_baseUrl.TrimEnd('/'), id.GetUrl().TrimStart('/'));

                        return url.GetAsyncOperationStatus(query).Result;
                    },
                _baseUrl + id,
                _cacheTime);
        }

        //public OperationStatus GetData(FsDashboardItem item)
        //{
        //    return _cacheData.GetOrSet(
        //        () =>
        //            {
        //                var query = item.Id.GetQuery();
        //                var url = "{0}/{1}".FormatString(_baseUrl.TrimEnd('/'), item.Id.GetUrl().TrimStart('/'));
        //                return url.GetAsyncOperationStatus(query).Result;
        //            },
        //        _baseUrl + item.Id,
        //        this.CacheTime);
        //}

        public bool CanConnect
        {
            get
            {
                if (_baseUrl.IsEmpty())
                {
                    return false;
                }

                return _baseUrl.GetAsyncOperationStatus().Result.Status;
            }
        }

        public TimeSpan CacheTime
        {
            get
            {
                return this._cacheTime;
            }
            set
            {
                this.SetPropertyField("CacheTime", ref this._cacheTime, value);
            }
        }

        public string BaseUrl
        {
            get
            {
                return this._baseUrl;
            }
            set
            {
                this.SetPropertyField("BaseUrl", ref this._baseUrl, value);
            }
        }

        public static string GetWebUrlFromRegistry()
        {
            try
            {
                var regHelper = new RegistryHelper();
                var configFile = string.Empty;
                var configFolder = string.Empty;
                var webapiurl = string.Empty;

                var regStatus = regHelper.RegistryRead(Registry.LocalMachine, @"SOFTWARE\FsWebApp", "ConfigFile");
                if (regStatus.Status)
                {
                    configFile = regStatus.OperationID as string;
                }

                regStatus = regHelper.RegistryRead(Registry.LocalMachine, @"SOFTWARE\FsWebApp", "ConfigFolder");
                if (regStatus.Status)
                {
                    configFolder = regStatus.OperationID as string;
                }
                if (configFile.IsEmpty() || configFolder.IsEmpty())
                {
                    return webapiurl;
                }

                var configPath = Path.Combine(configFolder, configFile);
                if (!File.Exists(configPath))
                {
                    return webapiurl;
                }

                var config = configPath.ReadJsonFile<WebAppConfig>();
                if (config.IsNotNull())
                {
                    return "http://{0}:{1}".FormatString(config.Host, config.Port);
                }

                return webapiurl;
            }
            catch (Exception exp)
            {
              
                Logger.Error("Read Registry Error",exp);
                return "";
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
            if (field == null || !field.Equals(newValue))
            {
                field = newValue;
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}