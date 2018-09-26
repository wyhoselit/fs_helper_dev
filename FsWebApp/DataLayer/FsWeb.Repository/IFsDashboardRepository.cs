using System.Collections.Generic;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model;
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
        FsDbPerformanceInfo FsDbPerformanceInfo();
        List<CacheInformation> CleanCache();
        OperationStatus UpdatePerformanceCache();
        OperationStatus UpdateHealthStateCache();
        OperationStatus UpdateAlertCache();

        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        DashboardConfiguration Configuration { get; }
        ICache CacheData { get; }
    }
}