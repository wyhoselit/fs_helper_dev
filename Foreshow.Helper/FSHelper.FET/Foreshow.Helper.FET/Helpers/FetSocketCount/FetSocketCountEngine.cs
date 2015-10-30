// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketCountEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket count engine.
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
    /// The fet socket count engine.
    /// </summary>
    public class FetSocketCountEngine
    {
        /// <summary>
        /// The get fet socket counts.
        /// </summary>
        /// <returns>
        /// The <see cref="FetSocketCounts"/>.
        /// </returns>
        public FetSocketCounts GetFetSocketCounts()
        {
            var rawEngine = new RawAsyncEngine(_configuration);
            var logLastHistory = rawEngine.GetNodes<FetSocketCounts>();
            return logLastHistory.Data as FetSocketCounts;
        }

        #region InitialFetSocketCountEngine

        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(FetSocketTrapEngine));

        /// <summary>
        /// The _configuration.
        /// </summary>
        private readonly LogFileConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketCountEngine"/> class.
        /// </summary>
        public FetSocketCountEngine()
            : this(new LogFileConfiguration { LogFolder = "FetSocketCount", Delimiter = ";" })
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketCountEngine"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public FetSocketCountEngine(LogFileConfiguration configuration)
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

        #endregion InitialFetSocketCountEngine
    }
}