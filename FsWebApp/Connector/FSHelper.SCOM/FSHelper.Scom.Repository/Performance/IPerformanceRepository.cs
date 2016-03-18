namespace FSHelper.Scom.Repository
{
    #region

    using System.Collections.Generic;

    using FSHelper.Scom.Model;

    #endregion

    public partial interface IScomRepository
    {
        ScomPerformanceDataViews GetPerformanceDataViews();

        ScomPerformanceDataViews GetPerformanceDataViews(ScomPerformanceDataFilter filter);

        ScomPerformanceDataViews GetAllPerformanceDataViews();

        ScomPerformanceDataViews GetAllPerformanceDataViewsFromDb();

        ScomPerformanceDataViews GetPerformanceDataViews(List<ScomPerformanceDataFilter> filters);
    }
}