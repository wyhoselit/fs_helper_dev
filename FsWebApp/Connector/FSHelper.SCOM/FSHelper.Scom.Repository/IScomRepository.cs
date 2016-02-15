namespace FSHelper.Scom.Repository
{
    #region

    using System.Collections.Generic;

    using FSHelper.Scom.Model;

    #endregion

    public interface IScomRepository
    {
        ScomPerformanceDataViews GetPerformanceDataViews();

        ScomPerformanceDataViews GetPerformanceDataViews(ScomPerformanceDataFilter filter);

        ScomPerformanceDataViews GetAllPerformanceDataViews();

        ScomPerformanceDataViews GetAllPerformanceDataViewsFromDb();

        ScomConfiguration ScomConfiguration { get; }

        ScomPerformanceDataViews GetPerformanceDataViews(List<ScomPerformanceDataFilter> filters);
    }
}