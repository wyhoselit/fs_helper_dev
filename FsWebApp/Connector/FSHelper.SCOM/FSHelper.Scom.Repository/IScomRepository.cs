namespace FSHelper.Scom.Repository
{
    #region

    using FSHelper.Scom.Model;

    #endregion

    public interface IScomRepository
    {
        ScomPerformanceDataViews GetPerformanceDataViews();

        ScomPerformanceDataViews GetPerformanceDataViews(ScomPerformanceDataFilter filter);

        ScomPerformanceDataViews GetAllPerformanceDataViews();

        ScomPerformanceDataViews GetAllPerformanceDataViewsFromDb();

        ScomConfiguration ScomConfiguration { get; }
    }
}