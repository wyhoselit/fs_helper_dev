// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The nagios engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Helpers.Nagios
{
    #region

    using System;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FSHelper.Nagios.Model;
    using FSHelper.Nagios.Repository;

    using global::FsDashboard.Repository.Models;

    using log4net;
    using System.Collections.Generic;
    using System.Linq;

    using FSHelper.Nagios.Repository.Helper;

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

        public OperationStatus GetDatabaseStatus
        {
            get
            {
                using (var nagiosRepo = new NagiosRepository(this._configuration))
                {
                    return nagiosRepo.GetDatabaseStatus;
                }
            }
            
        }
        public OperationStatus DbConnectionStatus
        {
            get
            {
                using (var nagiosRepo = new NagiosRepository(this._configuration))
                {
                    return nagiosRepo.DbConnectionStatus;
                }
            }
            
        }

        public FsDbHealthStateList GetAllNagiosHealthStateData()
        {
            return this.GetAllNagiosHealthStateData(new List<NagiosServiceStateFilter> { new NagiosServiceStateFilter() });
         }

        /// <summary>
        /// The get all nagios health state data.
        /// </summary>
        /// <returns>
        /// The <see cref="FsDbHealthStateList"/>.
        /// </returns>
        public FsDbHealthStateList GetAllNagiosHealthStateData(NagiosServiceStateFilter filter)
        {
            
            return this.GetAllNagiosHealthStateData(new List<NagiosServiceStateFilter> { filter });
            
        }
        public FsDbHealthStateList GetAllNagiosHealthStateData(List<NagiosServiceStateFilter> filters)
        {
            using (var nagiosRepo = new NagiosRepository(this._configuration))
            {
                var nagiosHealth = nagiosRepo.GetServiceStateViews(filters);
                //Logger.Debug("GetAllNagiosHealthStateData" + nagiosHealth.Count);
                return nagiosHealth.ToFsDbHealthStateList(this._configuration);
            }
        }

        public FsDbPerformanceList GetAllNagiosPerformanceData()
        {
            return GetAllNagiosPerformanceData(new List<NagiosServiceStateFilter> { new NagiosServiceStateFilter() });
        }

        public FsDbPerformanceList GetAllNagiosPerformanceData(NagiosServiceStateFilter filter)
        {
            return this.GetAllNagiosPerformanceData(new List<NagiosServiceStateFilter> { filter });
        }
        public FsDbPerformanceList GetAllNagiosPerformanceData(List<NagiosServiceStateFilter> filters)
        {
    using (var nagiosRepo = new NagiosRepository(this._configuration))
            {
                var nagiosData = nagiosRepo.GetPerformanceRawViews(filters);
                return nagiosData.ToFsDbPerformanceList(_configuration);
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

            this._configuration = configuration;
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        public virtual NagiosConfiguration Configuration
        {
            get
            {
                return this._configuration;
            }
        }
    }
}