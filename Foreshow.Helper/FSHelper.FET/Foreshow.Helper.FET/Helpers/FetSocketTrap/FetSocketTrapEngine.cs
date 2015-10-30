// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketTrapEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket trap engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using System;

    using Foreshow.Helper.FET.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The fet socket trap engine.
    /// </summary>
    public class FetSocketTrapEngine
    {
        /// <summary>
        /// The get fet socket traps.
        /// </summary>
        /// <returns>
        /// The <see cref="FetSocketTraps"/>.
        /// </returns>
        public FetSocketTraps GetFetSocketTraps()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<FetSocketTraps>();
            return logLastHistory.Data as FetSocketTraps;
        }

        #region InitialFetSocketTrapEngine

        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(FetSocketTrapEngine));

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly LogFileConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketTrapEngine"/> class.
        /// </summary>
        public FetSocketTrapEngine()
            : this(new LogFileConfiguration { LogFolder = "FetSocketTrap", Delimiter = ";" })
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketTrapEngine"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public FetSocketTrapEngine(LogFileConfiguration configuration)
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