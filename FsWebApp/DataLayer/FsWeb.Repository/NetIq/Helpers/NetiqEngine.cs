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

    public class NetiqEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly NetiqConfiguration _configuartion;

        public FsDbPerformanceList GetAllPerformance()
        {
            using (var netiqRepo = new NetiqRepository(_configuartion))
            {
                var filters = new List<NetiqPerformanceDataFilter>();
                var perfData = netiqRepo.GetPerformanceDataViews(filters);
                return perfData.ToFsDbPerformanceList(_configuartion);
            }
        }

        public FsDbPerformanceList GetAllPerformance(NetiqPerformanceDataFilter filter)
        {
            using (var netiqRepo = new NetiqRepository(_configuartion))
            {
                var filters = new List<NetiqPerformanceDataFilter> { filter };
                var perfData = netiqRepo.GetPerformanceDataViews(filters);
                return perfData.ToFsDbPerformanceList(_configuartion);
            }
        }

        public FsDbPerformanceList GetAllPerformance(List<NetiqPerformanceDataFilter> filters)
        {
            using (var netiqRepo = new NetiqRepository(_configuartion))
            {
                var perfData = netiqRepo.GetPerformanceDataViews(filters);
                return perfData.ToFsDbPerformanceList(_configuartion);
            }
        }

        public async Task<FsDbPerformanceList> GetAllPerformanceAsync(List<NetiqPerformanceDataFilter> filters)
        {
            using (var netiqRepo = new NetiqRepository(_configuartion))
            {
                var perfData = await netiqRepo.GetPerformanceDataViewsAsync(filters);
                return perfData.ToFsDbPerformanceList(_configuartion);
            }
        }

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
            this._configuartion = configuration;
        }

        public virtual NetiqConfiguration Configuration
        {
            get
            {
                return this._configuartion;
            }
        }

        #endregion
    }
}