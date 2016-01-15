// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardGetDataExtension.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard get data extension.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Helper.FsDashboard
{
    #region

    using System.Reflection;

    using global::FsDashboard.Repository.Helper.Nagios;
    using global::FsDashboard.Repository.Helper.Scom;
    using global::FsDashboard.Repository.Models;

    using log4net;

    #endregion

    /// <summary>
    /// The fs dashboard get data extension.
    /// </summary>
    public static class FsDashboardGetDataExtension
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The get all fs db health state from repo.
        /// </summary>
        /// <param name="config">
        /// The config.
        /// </param>
        /// <returns>
        /// The <see cref="FsDbHealthStateList"/>.
        /// </returns>
        public static FsDbHealthStateList GetAllFsDbHealthStateFromRepo(this DashboardConfiguration config)
        {
            var healthStateList = new FsDbHealthStateList();
            healthStateList.AddRange(config.FsNagiosConfiguration.GetHealthStateList());
            
            // Logger.Debug("GetAllFsDbHealthStateFromRepo:" + healthStateList.Count);
            return healthStateList;
        }

        /// <summary>
        /// The get all fs db performance list.
        /// </summary>
        /// <param name="config">
        /// The config.
        /// </param>
        /// <returns>
        /// The <see cref="FsDbPerformanceList"/>.
        /// </returns>
        public static FsDbPerformanceList GetAllFsDbPerformanceListFromRepo(this DashboardConfiguration config)
        {
            var perfList = new FsDbPerformanceList();
            //todo: MultiTrace

            perfList.AddRange(config.FsNagiosConfiguration.GetDbPerformanceList());
            perfList.AddRange(config.FsScomConfiguration.GetDbPerformanceList());
            return perfList;
        }
    }
}