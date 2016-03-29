namespace FSHelper.Scom.Repository
{
    #region

    using System.Collections.Generic;
    using System.Threading.Tasks;

    using FSHelper.Scom.Model;

    #endregion

    public partial interface IScomRepository
    {

        Task<ScomPerformanceDataViews> GetPerformanceDataViewsAsync();

        Task<ScomPerformanceDataViews> GetPerformanceDataViewsAsync(List<ScomPerformanceDataFilter> filters);

        ScomPerformanceDataViews GetPerformanceDataViews();

        ScomPerformanceDataViews GetPerformanceDataViews(ScomPerformanceDataFilter filter);

        ScomPerformanceDataViews GetAllPerformanceDataViews();

        ScomPerformanceDataViews GetAllPerformanceDataViewsFromDb();

        ScomPerformanceDataViews GetPerformanceDataViews(List<ScomPerformanceDataFilter> filters);
    }
}