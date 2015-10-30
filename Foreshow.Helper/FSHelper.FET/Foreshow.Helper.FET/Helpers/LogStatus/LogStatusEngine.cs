// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The log status engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

// ReSharper disable once CheckNamespace

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using System;

    using Foreshow.Helper.FET.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The log status engine.
    /// </summary>
    public class LogStatusEngine
    {
        /// <summary>
        /// The get log status nodes.
        /// </summary>
        /// <returns>
        /// The <see cref="LogStatusNodes"/>.
        /// </returns>
        public LogStatusNodes GetLogStatusNodes()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<LogStatusNodes>();
            return logLastHistory.Data as LogStatusNodes;
        }

        #region InitialLogStatusEngine

        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(LogStatusEngine));

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly LogFileConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogStatusEngine"/> class.
        /// </summary>
        public LogStatusEngine()
            : this(new LogFileConfiguration { LogFolder = "LogStatus", LogFormatType = LogFormatType.Overwrite })
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LogStatusEngine"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public LogStatusEngine(LogFileConfiguration configuration)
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

        #endregion InitialLogStatusEngine
    }
}