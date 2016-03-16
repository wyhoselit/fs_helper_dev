namespace FsWeb.Repository.Scom.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    public class ScomEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly ScomConfiguration _configuartion;

        public FsDbPerformanceList GetAllScomPerformance(List<ScomPerformanceDataFilter> filters)
        {
            using (var scomRepo = new ScomRepository(this._configuartion))
            {
                var scomPerfData = scomRepo.GetPerformanceDataViews(filters);
                return scomPerfData.ToFsDbPerformanceList(this._configuartion);
            }
        }

        public async Task<FsDbPerformanceList> GetAllScomPerformanceAsync(List<ScomPerformanceDataFilter> filters)
        {
            using (var scomRepo = new ScomRepository(this._configuartion))
            {
                try
                {
                    var scomPerfData = await scomRepo.GetPerformanceDataViewsAsync(filters);
                    if (scomPerfData.IsNotNull())
                    {
                        return scomPerfData.ToFsDbPerformanceList(this._configuartion);
                    }
                }
                catch (Exception exp)
                {
                  Logger.Error("GetAllScomPerformanceAsync Error", exp);
                }
                return null;
            }
        }

        public FsDbPerformanceList GetAllScomPerformance()
        {
            //return AsyncHelper.RunSync(() => GetAllScomPerformanceAsync())
            using (var scomRepo = new ScomRepository(this._configuartion))
            {
                var scomPerfData = scomRepo.GetPerformanceDataViews();
                return scomPerfData.ToFsDbPerformanceList(this._configuartion);
            }
        }

        public FsDbPerformanceList GetAllScomPerformance(ScomPerformanceDataFilter filter)
        {
            using (var scomRepo = new ScomRepository(this._configuartion))
            {
                var scomPerfData = scomRepo.GetPerformanceDataViews(filter);
                return scomPerfData.ToFsDbPerformanceList(this._configuartion);
            }
        }

        public ScomEngine()
            : this(new ScomConfiguration())
        {
        }

        public ScomEngine(ScomConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("Configuration is null?");
                throw new ArgumentException("Configuration null");
            }
            this._configuartion = configuration;
        }

        public virtual ScomConfiguration Configuration
        {
            get
            {
                return this._configuartion;
            }
        }
    }
}