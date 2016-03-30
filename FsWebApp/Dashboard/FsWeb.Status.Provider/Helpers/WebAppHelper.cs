namespace FsWeb.Status.Provider.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Windows;

    using FsDashboard.Model.ViewModel;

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

        public OperationStatus GetServerData(string id)
        {
            var statusUrl = new StatusUrlFormat(_baseUrl, id);

            return 
                _cacheData.GetOrSet(
                    () =>
                        {
                            
                            return statusUrl.BaseUrl.GetAsyncOperationStatus(statusUrl.Query).Result;
                        },
                    statusUrl.GetRequestId(),
                    _cacheTime);

        }

        public OperationStatus GetData(string id)
        {
            var statusUrl = new StatusUrlFormat(_baseUrl, id);

            var data = _cacheData.GetOrSet(
                () =>
                    {
                        try
                        {
                            var result = GetServerData(id);

                            //no value.
                            if (result== null || !result.Status)
                            {
                                return result;
                            }

                            if (statusUrl.GetValue.IsEmpty() )
                            {
                                return result;
                            }
                            
                            var dataItem = result.Data.ToString().FromJson<StatusDataItem>();

                            //get RequestValue
                            if (dataItem.Value.ToString().IsEmpty())
                            {
                                result.Status = false;
                                return result;
                            }


                            var resultDic = dataItem.Value.ToString().ParseJsonProperties();
                            var allValue = new List<string>();
                            string[,] resultArray = null;

                            foreach (var valueKey in statusUrl.GetValue.Split(","))
                            {
                                if (resultDic.ContainsKey(valueKey))
                                {
                                    var thisVal = resultDic[valueKey];
                                    if (thisVal.StartsWith("["))
                                    {
                                        resultArray = thisVal.FromJson<List<Object>>().To2DArrayString();

                                    }
                                    allValue.Add(thisVal);
                                }
                                else
                                {
                                    Logger.Warn(valueKey + " not Found");
                                }
                            }
                            var returnData = new StatusDataItem()
                            {
                                TimeStamp = dataItem.TimeStamp
                            };
                            if (resultArray.IsNull())
                            {
                                returnData.Value = allValue.JoinFormat(" ", "");
                            }
                            else
                            {
                                returnData.Value = resultArray;
                            }


                            var getValue = new OperationStatus { Status = true, Data = returnData };

                            return getValue;
                        }
                        catch (Exception exp)
                        {
                            Logger.Error("GetData Error.", exp);

                            return new OperationStatus { Status = false, Data = null };
                        }
                        
                    },
                statusUrl.GetUriId(),
                _cacheTime);

            if (data.IsNull())
            {
                return OperationStatus.CreateFromException("No Data Return.",new NullReferenceException());
            }
            return data;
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
                Logger.Error("Read Registry Error", exp);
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