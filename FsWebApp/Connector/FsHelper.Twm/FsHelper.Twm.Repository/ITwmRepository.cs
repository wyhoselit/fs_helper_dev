using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using FsHelper.Twm.Repository.Model;
using FsHelper.Twm.Repository.ViewModel;

namespace FsHelper.Twm.Repository
{
    public partial interface ITwmRepository
    {
        TwmContactConfiguration TwmContactConfiguration { get; }
        OperationStatus SaveDbChanges();
        Dictionary<string, string> GetRepoConfig();
        OperationStatus UpdateRepoConfig();
        OperationStatus SaveRepoConfig(Dictionary<string, object> dbConfig);
        OperationStatus SaveRepoConfig(Dictionary<string, string> dbConfig);
        TwmContactView GetContactView(string key);
        List<CacheInformation> CleanCache();
        List<CacheInformation> CacheStatus();
        List<TwmContactView> GetAllContacts();
        List<TwmContactView> GetDcmsContacts(TwmDcmsSetting dcmsSetting);
        List<TwmDcmsSetting> GetAllDcmsSettings();
        OperationStatus UpdateDcmsSetting(TwmDcmsSetting setting);
        OperationStatus SaveDcmsSetting(TwmDcmsSetting dcmsSetting);
        TwmDcmsSetting GetDcmsSetting(int id);
        OperationStatus DeleteDcmsSetting(TwmDcmsSetting dcmsSetting);
        OperationStatus DeleteDcmsSetting(int id);

        void Dispose();
    }
}
