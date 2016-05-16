namespace FSHelper.Scom.Repository
{
    #region

    using System.Collections.Generic;
    using System.Threading.Tasks;

    using FSHelper.Scom.Model;

    #endregion

    public partial interface IScomRepository
    {
        Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync();

        Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync(ScomHealthStateDataFilter filter);
        Task<ScomHealthStateDataViews> GetHealthStateDataViewsAsync(List<ScomHealthStateDataFilter> filters);
    }
}