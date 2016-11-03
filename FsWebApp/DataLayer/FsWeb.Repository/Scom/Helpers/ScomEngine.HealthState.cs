using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository;
using FSHelper.Scom.Repository.Helper;

namespace FsWeb.Repository.Scom.Helpers
{
    #region

    

    #endregion

    public partial class ScomEngine
    {
        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync()
        {
            return await GetAllScomHealthStateAsync(new List<ScomHealthStateDataFilter>());
        }
        [Obsolete("Call: GetScomHealthStateFromSqLite")]
        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync(List<ScomHealthStateDataFilter> filters)
        {
            var returnData = await _cacheMemory.GetAsync(
                async () =>
                {
                    using (var scomRepo = new ScomRepository(_configuration))
                    {
                        try
                        {
                            var scomData = await scomRepo.GetHealthStateDataViewsAsync(filters);
                            var fsHealthState = scomData?.ToFsDbHealthStateList(_configuration);
                            Logger.DebugFormat("GetAllScomHealthStateAsync From {0}: # {1} Memory Cache Until: {2}",
                                        _configuration.GetConfigId(),
                                        fsHealthState?.Count,
                                        DateTime.Now.Add(_configuration.CacheDatabaseTime));
                            return fsHealthState;
                        }
                        catch (Exception exp)
                        {
                            Logger.Error("GetAllScomHealthStateAsync Error", exp);
                        }
                        return null;
                    }
                },
                GetType().FullName + _configuration.GetConfigId() + filters.ToJsonNullIgnore(),
                _configuration.CacheDatabaseTime
                );
            
            Logger.DebugFormat("GetAllScomHealthStateAsync From {0}: # {1}",
                _configuration.GetConfigId(),
                returnData?.Count);
            return returnData;

        }

        public FsDbHealthStateList GetAllScomHealthState()
        {
            return AsyncHelper.RunSync(GetAllScomHealthStateAsync);
        }
    }
}