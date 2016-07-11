using FSHelper.Scom.Repository.Helper;

namespace FsWeb.Repository.Scom.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository;

    using global::FsDashboard.Model;

    #endregion

    public partial class ScomEngine
    {
        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync()
        {
            return await GetAllScomHealthStateAsync(new List<ScomHealthStateDataFilter>());
        }

        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync(List<ScomHealthStateDataFilter> filters)
        {
            return await _cacheMemory.GetAsync(
                 async () =>
                 {
                     using (var scomRepo = new ScomRepository(this._configuartion))
                     {
                         try
                         {
                             var scomData = await scomRepo.GetHealthStateDataViewsAsync(filters);
                             if (scomData.IsNotNull())
                             {
                                 return scomData.ToFsDbHealthStateList(this._configuartion);
                             }
                         }
                         catch (Exception exp)
                         {
                             Logger.Error("GetAllScomHealthStateAsync Error", exp);
                         }
                         return null;
                     }
                 },
                 this.GetType().FullName + _configuartion.GetConfigId() + filters.ToJsonNullIgnore(),
                 _configuartion.CacheDatabaseTime
                 );
            
        }

        public FsDbHealthStateList GetAllScomHealthState()
        {
            return AsyncHelper.RunSync(GetAllScomHealthStateAsync);
        }
    }
}