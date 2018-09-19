namespace FSHelper.Nagios.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    using FSHelper.Nagios.Model;

    #endregion

    public interface INagiosRepository
    {

        OperationStatus RepoOperationStatus { get; }

        NagiosServicePerformanceViews GetAllPerformanceData { get; }

        NagiosServiceStateViews GetAllServiceData { get; }

        string AssemblyFileVersion { get; }

        NagiosServicePerformanceViews GetAllPerformaceViewsFromSqLite { get; }

        NagiosConfiguration NagiosConfiguration { get; }

        List<NagiosServicePerformanceRawView> GetPerformanceRawViews();

        List<NagiosServicePerformanceRawView> GetPerformanceRawViews(NagiosServiceStateFilter filter);

        List<NagiosServicePerformanceRawView> GetPerformanceRawViews(List<NagiosServiceStateFilter> filters);

        NagiosServicePerformanceViews GetPerformanceViews();

        NagiosServicePerformanceViews GetPerformanceViews(NagiosServiceStateFilter filter);

        NagiosServicePerformanceViews GetPerformanceViews(List<NagiosServiceStateFilter> filters);

        NagiosServiceStateViews GetServiceStateViews();

        NagiosServiceStateViews GetServiceStateViews(NagiosServiceStateFilter filter);
        NagiosServiceStateViews GetServiceStateViews(List<NagiosServiceStateFilter> filters);
        NagiosServiceStateViews GetNagiosServicesFromSqLite();

        /// <summary>
        ///     The get nagios services data from db.
        /// </summary>
        /// <returns>
        ///     The <see cref="NagiosServiceStateViews" />.
        /// </returns>
        NagiosServiceStateViews GetNagiosServicesDataFromDb();

        Foreshow.Helper.Model.OperationStatus DbConnectionStatus { get; }

        OperationStatus GetDatabaseStatus { get; }

        void Dispose();
    }
}