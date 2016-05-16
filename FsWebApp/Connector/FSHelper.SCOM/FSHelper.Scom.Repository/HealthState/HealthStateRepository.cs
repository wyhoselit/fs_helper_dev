namespace FSHelper.Scom.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository.HealthState;

    #endregion

    public partial class ScomRepository
    {
        public async Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync()
        {
            try
            {
                return await this.GetAllHealthStateDataViewsFromDbAsync();
            }
            catch (Exception exp)
            {
                Logger.Error("GetHealthStateDataViewsAsync Error.", exp);
                return null;
            }
        }

        public async Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync(
            ScomHealthStateDataFilter filter)
        {
            return await GetHealthStateDataViewsAsync(new List<ScomHealthStateDataFilter> { filter });
        }


        public async Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync(
            List<ScomHealthStateDataFilter> filters)
        {
            try
            {
                var stateData = await this.GetAllHealthStateDataViewsFromDbAsync();

                foreach (var filter in filters)
                {
                    stateData = stateData.Filter(filter);
                }
                return stateData;
            }
            catch (Exception exp)
            {
                Logger.Error("GetHealthStateDataViewsAsync Error.", exp);
                return null;
            }
        }
    }
}