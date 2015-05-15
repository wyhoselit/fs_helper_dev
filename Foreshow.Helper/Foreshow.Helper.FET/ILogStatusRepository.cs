#region

using System.Collections.Generic;
using Foreshow.Helper.FET.Model;

#endregion

namespace Foreshow.Helper.FET
{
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
        ///     Gets all log status nodes.
        /// </summary>
        /// <returns></returns>
        LogStatusNodes GetAllLogStatusNodes();

        /// <summary>
        ///     Gets all log status nodes.
        /// </summary>
        /// <param name="filter">The LogStatus filter.</param>
        /// <returns></returns>
        LogStatusNodes GetAllLogStatusNodes(LogStatusFilter filter);

        /// <summary>
        ///     Gets LogStatus by Grouping Type.
        /// </summary>
        /// <returns></returns>
        List<LogStatusGroupView> GetTypeGroup();

        /// <summary>
        ///     Gets LogStatus by Grouping Type.
        /// </summary>
        /// <param name="filter">The LogStatus filter.</param>
        /// <returns></returns>
        List<LogStatusGroupView> GetTypeGroup(LogStatusFilter filter);

        /// <summary>
        ///     Gets LogStatus by Grouping type and status.
        /// </summary>
        /// <returns></returns>
        List<LogStatusGroupView> GetTypeStatusGroup();

        /// <summary>
        ///     Gets LogStatus by Grouping type and status.
        /// </summary>
        /// <param name="filter">The LogStatus filter.</param>
        /// <returns></returns>
        List<LogStatusGroupView> GetTypeStatusGroup(LogStatusFilter filter);

        /// <summary>
        ///     Gets LogStatus by Grouping Type, description2.
        /// </summary>
        /// <returns></returns>
        List<LogStatusGroupView> GetTypeDescription2Group();

        /// <summary>
        ///     Gets LogStatus by Grouping Type, description2.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        List<LogStatusGroupView> GetTypeDescription2Group(LogStatusFilter filter);

        /// <summary>
        /// Updates the raw log.
        /// </summary>
        void UpdateRawLog();
    }
}