// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IFsDashboardRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The FsDashboardRepository interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace FsDashboard.Repository
{
    #region

    using FsDashboard.Repository.Models;
    using FsDashboard.Repository.Models.ViewModel;

    #endregion

    /// <summary>
    ///     The FsDashboardRepository interface.
    /// </summary>
    public interface IFsDashboardRepository
    {


        /// <summary>
        /// Gets the get all fs db health state list.
        /// </summary>
        FsDbHealthStateList GetAllFsDbHealthStateList { get; }

        /// <summary>
        /// Gets the get all fs db performance list.
        /// </summary>
        FsDbPerformanceList GetAllFsDbPerformanceList { get; }

        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        DashboardConfiguration Configuration { get; }

        string AssemblyFileVersion { get; }

        /// <summary>
        /// The get health state analysis view.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="TopNHealthStateAnalysisView"/>.
        /// </returns>
        TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(FsDbHealthStateFilter filter);

        TopNHealthStateGroupAnalysisView GetTopNHealthStateGroupAnalysisView(string query);

        TopNHealthStateGroupAnalysisView GetTopNHealthStateGroupAnalysisView(FsDbHealthStateFilter filter);

        TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(string query);

        StatusDataItem GetDashboardDataItem(string query);
    }
}