using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Twm.Repository.Helper;
using FsHelper.Twm.Repository.Model;
using FsHelper.Twm.Repository.ViewModel;

namespace FsHelper.Twm.Repository
{
    public partial class TwmRepository
    {
        private List<TwmContactView> _twmContactsView;

        public TwmContactView GetContactView(string key)
        {
            try
            {
                return GetAllContacts()
                .FirstOrDefault(k => k.Key.Match(key)) ?? new TwmContactView();
            }
            catch (Exception exp)
            {
                Logger.Error("GetContactView: Error", exp);
                return new TwmContactView();
            }
            
        }

        public List<CacheInformation> CleanCache()
        {
            try
            {
                Logger.Debug("TwmRepository: CleanCache ");
                return _cacheData.CleanCache();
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
                    },
                    new CacheInformation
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
                    },
                    new CacheInformation
                    {
                        DataId = exp.InnerException?.Message,
                        CacheType = "MemCache.ExceptionInnerMessage"
                    }
                };
            }
        }

        public List<TwmContactView> GetAllContacts()
        {
   //         IEnumerable`1 < System.__Canon >)
   //於 System.Linq.Enumerable.ToList[[System.__Canon, mscorlib, Version = 4.0.0.0, Culture = neutral, PublicKeyToken = b77a5c561934e089]](System.Collections.Generic.IEnumerable`1 < System.__Canon >)
   //於 FsHelper.Twm.Repository.TwmRepository.GetAllDcmsSettings()
            var twmContacts = new List<TwmContactView>();
            try
            {
                //GetAllDcmsSettings().Where(w => w.Active)
                //    .ToList()
                //    .ForEach(s =>
                //    {
                //            twmContacts.AddRange(GetDcmsContacts(s));
                //    }
                //    );
                //http://stackoverflow.com/questions/18227430/how-to-implement-multi-threading-and-parallel-execute-several-tasks
                var dcmssetting = GetAllDcmsSettings().Where(w => w.Active)
                 .ToList();
                Parallel.ForEach(dcmssetting,
                //new ParallelOptions { MaxDegreeOfParallelism = MaxParallel },
                t =>
                {
                    var contacts = GetDcmsContacts(t);
                    lock (twmContacts)
                    {
                        twmContacts.AddRange(contacts);
                    }
                });
                return twmContacts;
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllContacts: Error;", exp );
                
            }
            return twmContacts;

        }

        public List<TwmContactView> GetDcmsContacts(TwmDcmsSetting dcmsSetting)
        {
            //Logger.Debug($"GetDcmsContacts [{GetCacheTime.TotalMinutes}]: {_cacheData.CacheStatus().ToJson()}");
            var twmContact = new List<TwmContactView>();
            try
            {
                return _cacheData.GetOrSet(
                    () =>
                    {
                        Logger.Debug($"Get: {dcmsSetting.DcmsUrl}. Mem Cache to {DateTime.Now.Add(GetCacheTime)}");
                        dcmsSetting.LastGetTime = DateTime.UtcNow;
                        dcmsSetting.ErrorMessage = string.Empty;
                        var jsonData = dcmsSetting.DcmsUrl.GetAsyncOperationStatus().Result;
                        if (jsonData.Status)
                        {
                            var result = jsonData.Data.ToString().JsonToTwmContactViews();
                            if (result != null)
                            {
                                dcmsSetting.ErrorMessage = "";
                                dcmsSetting.NumberOfData = result.Count;
                                dcmsSetting.NumberOfRetry = 0;
                                Logger.Debug($"GetDcmsContacts: {dcmsSetting.DcmsUrl} return {result.Count}");
                                UpdateDcmsSetting(dcmsSetting);
                                return result;
                            }
                            dcmsSetting.NumberOfData = 0;
                            dcmsSetting.NumberOfRetry++;

                            dcmsSetting.ErrorMessage += "\nCannot Convert " +
                                                        jsonData.Data.ToString().TruncStringWithLast(300);

                            Logger.Warn($"GetDcmsContacts: cannot convert: {jsonData.Data} ");
                        }
                        else
                        {
                            dcmsSetting.NumberOfData = 0;
                            dcmsSetting.NumberOfRetry++;

                            dcmsSetting.ErrorMessage += "\nCannot Get Data ";
                            dcmsSetting.ErrorMessage += $"\n Message: {jsonData.Message}";
                            dcmsSetting.ErrorMessage += "\nException:  " + jsonData.ExceptionMessage;
                            dcmsSetting.ErrorMessage += "\nException Inner:  " + jsonData.ExceptionInnerMessage;
                            Logger.Debug($"GetDcmsContacts: Problem: {jsonData.ToJson()}");
                        }

                        UpdateDcmsSetting(dcmsSetting);
                        return null;
                    },
                    dcmsSetting.DcmsUrl,
                    GetCacheTime
                    ) ?? twmContact;
            }
            catch (Exception exp)
            {
                Logger.Error($"GetDcmsContacts: Error {dcmsSetting.DcmsUrl} ", exp);
            }


            return twmContact;
        }
    }
}