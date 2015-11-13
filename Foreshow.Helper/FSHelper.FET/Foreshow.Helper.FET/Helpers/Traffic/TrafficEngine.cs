// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

// ReSharper disable once CheckNamespace

using System.Reflection;

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using System;

    using Foreshow.Helper.FET.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The traffic engine.
    /// </summary>
    public class TrafficEngine
    {
        /// <summary>
        /// The get traffic nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public TrafficNodes GetTrafficNodes()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<TrafficNodes>();
            return logLastHistory.Data as TrafficNodes;
        }

        #region InitialTrafficEngine

        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly LogFileConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficEngine"/> class.
        /// </summary>
        public TrafficEngine()
            : this(new LogFileConfiguration { LogFolder = "Traffic" })
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficEngine"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public TrafficEngine(LogFileConfiguration configuration)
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
        public virtual LogFileConfiguration Configuration
        {
            get
            {
                return _configuration;
            }
        }

        #endregion InitialTrafficEngine
    }
}