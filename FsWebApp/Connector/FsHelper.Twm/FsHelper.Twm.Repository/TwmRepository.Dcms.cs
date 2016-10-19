using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.Twm.Repository.Helper;
using FsHelper.Twm.Repository.Model;
using FsHelper.Twm.Repository.ViewModel;

namespace FsHelper.Twm.Repository
{
    public partial class TwmRepository
    {

        public TwmContactView GetContactView(string key)
        {
            return GetAllContacts()
                .FirstOrDefault(k => k.Key.Match(key)) ?? new TwmContactView();
        }
        public List<CacheInformation> CleanCache()
        {
            try
            {
               return  _cacheData.CleanCache();
            }
            catch (Exception exp)
            {
                Logger.Error("CleanCache Error", exp);
                return new List<CacheInformation>
                {
                    new CacheInformation
                    {
                        DataId = exp.Message,
                        CacheType = "MemCache.ExceptionMessage"
                    } ,
                    new CacheInformation()
                    {
                        DataId = exp.InnerException?.Message,
                        CacheType = "MemCache.ExceptionInnerMessage"
                    }
                };
            }
        }
        public List<CacheInformation> CacheStatus()
        {
            try
            {
                return _cacheData.CacheStatus();
            }
            catch (Exception exp)
            {
                Logger.Error("CacheStatus Error", exp);
                return new List<CacheInformation>
                {
                    new CacheInformation
                    {
                        DataId = exp.Message,
                        CacheType = "MemCache.ExceptionMessage"
                    } ,
                    new CacheInformation()
                    {
                        DataId = exp.InnerException?.Message,
                        CacheType = "MemCache.ExceptionInnerMessage"
                    }
                };
            }
        }

        public List<TwmContactView> GetAllContacts()
        {
            
            return _cacheData.GetOrSet(
                () =>
                {
                    var twmContacts = new List<TwmContactView>();
                    Logger.DebugFormat("GetAllContacts {0}. Memory Cache Until {1}",
                        "GetAllDcmsContacts",
                        DateTime.Now.Add(GetCacheTime));
                    var activeDcmsUrl = GetAllDcmsSettings().Where(w => w.Active);
                    //http://stackoverflow.com/questions/18227430/how-to-implement-multi-threading-and-parallel-execute-several-tasks
                    Parallel.ForEach(activeDcmsUrl, t =>
                    {
                        var contacts = GetDcmsContacts(t);
                        lock (twmContacts)
                        {
                            twmContacts.AddRange(contacts);
                        }
                    });
                    SaveDbChanges();

                    return twmContacts;
                },
                GetType().FullName,
                GetCacheTime);
        }

        public List<TwmContactView> GetDcmsContacts(TwmDcmsSetting dcmsSetting)
        {
            var twmContacts = new List<TwmContactView>();
            try
            {
                Logger.Debug($"Get: {dcmsSetting.DcmsUrl}");

                dcmsSetting.LastGetTime = DateTime.Now;

                var jsonData = dcmsSetting.DcmsUrl.GetAsyncOperationStatus().Result;
                if (jsonData.Status)
                {
                    var result = jsonData.Data.ToString().JsonToTwmContactViews();
                    if(result != null)
                    {
                        dcmsSetting.ErrorMessage = "";
                        dcmsSetting.NumberOfData = result.Count;
                        dcmsSetting.NumberOfRetry = 0;
                        Logger.Debug($"GetDcmsContacts: {dcmsSetting.DcmsUrl} return {twmContacts.Count}");
                        twmContacts = result;
                    }
                    else
                    {
                        dcmsSetting.NumberOfData = 0;
                        dcmsSetting.NumberOfRetry++;

                        dcmsSetting.ErrorMessage += "\nCannot Convert " + jsonData.Data.ToString().TruncStringWithLast(300);

                            Logger.Warn($"GetDcmsContacts: cannot convert: { jsonData.Data} ");
                    }
                    
                }
                else
                {
                    dcmsSetting.NumberOfData = 0;
                    dcmsSetting.NumberOfRetry++;

                    dcmsSetting.ErrorMessage += "\nCannot Get Data ";
                    dcmsSetting.ErrorMessage += $"\n Message: {jsonData.Message}" ;
                    dcmsSetting.ErrorMessage += "\nException:  " + jsonData.ExceptionMessage;
                    dcmsSetting.ErrorMessage += "\nException Inner:  " + jsonData.ExceptionInnerMessage;
                    Logger.Debug($"GetDcmsContacts: Problem: {jsonData.ToJson()}");
                }
                UpdateDcmsSetting(dcmsSetting);
                return twmContacts;
            }
            catch (Exception exp)
            {
                Logger.Error($"GetDcmsContacts: Error {dcmsSetting.DcmsUrl} ", exp);
                return new List<TwmContactView>();
            }

            

        }
    }
}