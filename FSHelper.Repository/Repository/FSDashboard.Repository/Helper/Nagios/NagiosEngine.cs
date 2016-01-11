// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The nagios engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Helper
{
    #region

    using System;
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Model;

    using FSHelper.Nagios.Model;
    using FSHelper.Nagios.Repository;

    using log4net;

    #endregion

    /// <summary>
    /// The nagios engine.
    /// </summary>
    public class NagiosEngine
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly NagiosConfiguration _configuration;

        /// <summary>
        /// The get all nagios health state data.
        /// </summary>
        /// <returns>
        /// The <see cref="FsDbHealthStateList"/>.
        /// </returns>
        public FsDbHealthStateList GetAllNagiosHealthStateData(NagiosServiceStateFilter filter)
        {
            using (var nagiosRepo = new NagiosRepository(_configuration))
            {
                var nagiosHealth = nagiosRepo.GetServiceStateViews(filter);
                //Logger.Debug("GetAllNagiosHealthStateData" + nagiosHealth.Count);
                return nagiosHealth.ToFsDbHealthStateList(_configuration);
            }
        }

        public FsDbPerformanceList GetAllNagiosPerformanceData(NagiosServiceStateFilter filter)
        {
            using (var nagiosRepo = new NagiosRepository(_configuration))
            {
                var nagiosPerfData = nagiosRepo.GetPerformanceRawViews(filter);
                //Logger.Debug("GetAllNagiosHealthStateData" + nagiosHealth.Count);
                return nagiosPerfData.ToFsDbPerformanceList(_configuration);
            }

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NagiosEngine"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public NagiosEngine(NagiosConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }

            _configuration = configuration;
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        public virtual NagiosConfiguration Configuration
        {
            get
            {
                return _configuration;
            }
        }
    }
}