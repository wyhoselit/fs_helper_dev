namespace FsWeb.Repository.Scom.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository;

    using global::FsDashboard.Model;

    #endregion

    public partial class ScomEngine
    {
        public FsDbPerformanceList GetAllScomPerformance(List<ScomPerformanceDataFilter> filters)
        {
            using (var scomRepo = new ScomRepository(this._configuartion))
            {
                var scomPerfData = scomRepo.GetPerformanceDataViews(filters);
                return scomPerfData.ToFsDbPerformanceList(this._configuartion);
            }
        }

        public async Task<FsDbPerformanceList> GetAllScomPerformanceAsync()
        {
            return await GetAllScomPerformanceAsync(new List<ScomPerformanceDataFilter>());
        }

        public async Task<FsDbPerformanceList> GetAllScomPerformanceAsync(List<ScomPerformanceDataFilter> filters)
        {
          return await  _cacheMemory.GetAsync(
                async() =>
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
                },
                this.GetType().FullName + filters.ToJsonNullIgnore()
                ,_configuartion.CacheDatabaseTime

                );
            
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
    }
}