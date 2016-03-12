namespace FsWeb.Repository
{
    #region

    using Foreshow.Helper.Model;

    #endregion

    public partial interface IFsDashboardRepository
    {
        OperationStatus UpdateCache();

        void StartUpdateCache();

        void StopUpdateCache();
    }
}