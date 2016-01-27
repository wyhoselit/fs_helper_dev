namespace FSHelper.Nagios.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    using FSHelper.Nagios.Model;

    #endregion

    public interface INagiosRepository
    {
        NagiosServicePerformanceViews GetAllPerformanceData { get; }

        NagiosServiceStateViews GetAllServiceData { get; }

        string AssemblyFileVersion { get; }

        NagiosServicePerformanceViews GetAllPerformaceViewsFromSqLite { get; }

        NagiosConfiguration NagiosConfiguration { get; }

        List<NagiosServicePerformanceRawView> GetPerformanceRawViews();

        List<NagiosServicePerformanceRawView> GetPerformanceRawViews(NagiosServiceStateFilter filter);

        NagiosServicePerformanceViews GetPerformanceViews();

        NagiosServicePerformanceViews GetPerformanceViews(NagiosServiceStateFilter filter);

        NagiosServiceStateViews GetServiceStateViews();

        NagiosServiceStateViews GetServiceStateViews(NagiosServiceStateFilter filter);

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
    }
}