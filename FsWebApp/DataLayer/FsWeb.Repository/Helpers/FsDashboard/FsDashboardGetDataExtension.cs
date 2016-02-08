// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardGetDataExtension.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard get data extension.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Helpers.FsDashboard
{
    #region

    using System.Linq;
    using System.Reflection;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers.Scom;

    using global::FsDashboard.Repository.Models;

    using log4net;
    using AutoMapper;

    using FsWeb.Repository.Nagios.Helpers;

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
        /// <param name="webAppRepo"></param>
        /// <returns>
        /// The <see cref="FsDbHealthStateList"/>.
        /// </returns>
        public static FsDbHealthStateList GetAllFsDbHealthStateFromRepo(this IWebAppRepository webAppRepo)
        {
            var healthStateList = new FsDbHealthStateList();

            //ToDo: Async version.
            foreach (var connector in webAppRepo.GetAllNagiosConfigs()
                                                                    .Where(w => w.Active))
            {
                var nagiosConfig = NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, FsNagiosConfiguration>(connector);
                healthStateList.AddRange(nagiosConfig.GetHealthStateList());
            }
            // Logger.Debug("GetAllFsDbHealthStateFromRepo:" + healthStateList.Count);
            return healthStateList;
        }

        /// <summary>
        /// The get all fs db performance list.
        /// </summary>
        /// <param name="webAppRepo">
        /// The config.
        /// </param>
        /// <returns>
        /// The <see cref="FsDbPerformanceList"/>.
        /// </returns>
        public static FsDbPerformanceList GetAllFsDbPerformanceListFromRepo(this IWebAppRepository webAppRepo)
        {
            var perfList = new FsDbPerformanceList();
            //todo: MultiTrace
            foreach (var nagiosConnector in webAppRepo.GetAllNagiosConfigs()
                .Where(w => w.Active)
                )
            {
                var fsNagiosConfig =
                    NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, FsNagiosConfiguration>(nagiosConnector);
                perfList.AddRange(fsNagiosConfig.GetDbPerformanceList());
            }
            
            //perfList.AddRange(webAppRepo.FsScomConfiguration.GetDbPerformanceList());
            return perfList;
        }
    }
}