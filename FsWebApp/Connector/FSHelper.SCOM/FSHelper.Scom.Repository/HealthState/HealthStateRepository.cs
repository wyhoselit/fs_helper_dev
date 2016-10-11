using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository.HealthState;

namespace FSHelper.Scom.Repository
{
    #region

    

    #endregion

    public partial class ScomRepository
    {
        public async Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync()
        {
            try
            {
                return await GetAllHealthStateDataViewsFromDbAsync();
            }
            catch (Exception exp)
            {
                _repoOperationStatus.Add($"GetHealthStateDataViewsAsync: Exception" , exp);

                Logger.Error("GetHealthStateDataViewsAsync Error.", exp);
                return null;
            }
        }

        public async Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync(
            ScomHealthStateDataFilter filter)
        {
            return await GetHealthStateDataViewsAsync(new List<ScomHealthStateDataFilter> {filter});
        }

        public async Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync(
            List<ScomHealthStateDataFilter> filters)
        {
            //return await _cacheData.GetAsync(
            //    async () =>
            //    {
                    try
                    {
                        var stateData = await GetAllHealthStateDataViewsFromDbAsync();

                        foreach (var filter in filters)
                        {
                            stateData = stateData.Filter(filter);
                        }
                        return stateData;
                    }
                    catch (Exception exp)
                    {
                _repoOperationStatus.Add($"GetHealthStateDataViewsAsync: Exception", exp);
                Logger.Error("GetHealthStateDataViewsAsync Error.", exp);
                        return null;
                    }
                //}
                //, GetType().FullName + filters.ToJsonNullIgnore()
                //, _scomConfiguration.CacheDatabaseTime
                //);
        }
    }
}