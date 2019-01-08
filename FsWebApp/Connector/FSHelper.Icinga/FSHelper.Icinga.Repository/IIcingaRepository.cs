using System.Collections.Generic;
using Foreshow.Helper.Model;
using FSHelper.Icinga.Model;

namespace FSHelper.Icinga.Repository
{

    #region

    #endregion

    public interface IIcingaRepository
    {
        OperationStatus RepoOperationStatus { get; }
        IcingaServicePerformanceViews GetAllPerformanceData { get; }
        IcingaServiceStateViews GetAllServiceData { get; }
        string AssemblyFileVersion { get; }
        IcingaServicePerformanceViews GetAllPerformaceViewsFromSqLite { get; }
        IcingaConfiguration IcingaConfiguration { get; }
        OperationStatus DbConnectionStatus { get; }
        OperationStatus GetDatabaseStatus { get; }
        List<IcingaServicePerformanceRawView> GetPerformanceRawViews();
        List<IcingaServicePerformanceRawView> GetPerformanceRawViews(IcingaServiceStateFilter filter);
        List<IcingaServicePerformanceRawView> GetPerformanceRawViews(List<IcingaServiceStateFilter> filters);
        IcingaServicePerformanceViews GetPerformanceViews();
        IcingaServicePerformanceViews GetPerformanceViews(IcingaServiceStateFilter filter);
        IcingaServicePerformanceViews GetPerformanceViews(List<IcingaServiceStateFilter> filters);
        IcingaServiceStateViews GetServiceStateViews();
        IcingaServiceStateViews GetServiceStateViews(IcingaServiceStateFilter filter);
        IcingaServiceStateViews GetServiceStateViews(List<IcingaServiceStateFilter> filters);
        IcingaServiceStateViews GetIcingaServicesFromSqLite();

        /// <summary>
        ///     The get Icinga services data from db.
        /// </summary>
        /// <returns>
        ///     The <see cref="IcingaServiceStateViews" />.
        /// </returns>
        IcingaServiceStateViews GetIcingaServicesDataFromDb();

        void Dispose();
    }
}