using System.Collections.Generic;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Repository
{
    #region

    

    #endregion

    public partial interface IFsDashboardRepository
    {
        void StartUpdateCache();
        void StopUpdateCache();
        List<CacheInformation> GetCacheStatus();
        List<CacheInformation> CleanCache();
        OperationStatus UpdatePerformanceCache();
        OperationStatus UpdateHealthStateCache();
        OperationStatus UpdateAlertCache();
    }
}