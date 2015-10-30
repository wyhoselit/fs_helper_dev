// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ILogStatusRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The LogStatusRepository interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.FET.Model;

    #endregion

    /// <summary>
    /// The LogStatusRepository interface.
    /// </summary>
    public interface ILogStatusRepository
    {
        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        /// <value>
        ///     The configuration.
        /// </value>
        LogFileConfiguration Configuration { get; }

        /// <summary>
        /// Gets all log status nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="LogStatusNodes"/>.
        /// </returns>
        LogStatusNodes GetAllLogStatusNodes();

        /// <summary>
        /// Gets all log status nodes.
        /// </summary>
        /// <param name="filter">
        /// The LogStatus filter.
        /// </param>
        /// <returns>
        /// The <see cref="LogStatusNodes"/>.
        /// </returns>
        LogStatusNodes GetAllLogStatusNodes(LogStatusFilter filter);

        /// <summary>
        /// Gets LogStatus by Grouping Type.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<LogStatusGroupView> GetTypeGroup();

        /// <summary>
        /// Gets LogStatus by Grouping Type.
        /// </summary>
        /// <param name="filter">
        /// The LogStatus filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<LogStatusGroupView> GetTypeGroup(LogStatusFilter filter);

        /// <summary>
        /// Gets LogStatus by Grouping type and status.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<LogStatusGroupView> GetTypeStatusGroup();

        /// <summary>
        /// Gets LogStatus by Grouping type and status.
        /// </summary>
        /// <param name="filter">
        /// The LogStatus filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<LogStatusGroupView> GetTypeStatusGroup(LogStatusFilter filter);

        /// <summary>
        /// Gets LogStatus by Grouping Type, description2.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<LogStatusGroupView> GetTypeDescription2Group();

        /// <summary>
        /// Gets LogStatus by Grouping Type, description2.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        List<LogStatusGroupView> GetTypeDescription2Group(LogStatusFilter filter);

        /// <summary>
        /// The clean log folder.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string CleanLogFolder();

        /// <summary>
        /// The update raw log.
        /// </summary>
        void UpdateRawLog();
    }
}