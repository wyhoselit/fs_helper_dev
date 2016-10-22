namespace FsWeb.Repository.Netiq.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsHelper.Netiq.Model;
    using FsHelper.Netiq.Repository;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    public partial class NetiqEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly NetiqConfiguration _configuration;

        private static readonly object _cacheLockObject = new object();
        private static readonly InMemoryCache _cacheMemory = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        #region Init

        public NetiqEngine()
            : this(new NetiqConfiguration())
        {
        }

        public NetiqEngine(NetiqConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("Configuration is null?");
                throw new ArgumentException("Configuration null");
            }
            this._configuration = configuration;
        }

        public virtual NetiqConfiguration Configuration
        {
            get
            {
                return this._configuration;
            }
        }

        #endregion
    }
}