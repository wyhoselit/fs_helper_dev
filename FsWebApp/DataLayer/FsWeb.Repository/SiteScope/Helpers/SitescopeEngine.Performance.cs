using System;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.SiteScope.Repository;

namespace FsWeb.Repository.SiteScope.Helpers
{
    public partial class SitescopeEngine
    {
        public async Task<FsDbPerformanceList> GetDbPerformanceListAsync()
        {
            try
            {
                var perfList = new FsDbPerformanceList();
                if (_configuration.IsComplete)
                {
                    var perfData = await Task.Run(() => GetAllPerformanceAsync());
                    if (perfData.IsNotNull() && perfData.Any())
                    {
                        _configuration.NumberOfPerformance = perfData.Count;
                        _configuration.LastPerformanceTime = perfData.Max(m => m.ModificationTime);
                        _configuration.CanConnect = true;
                        _configuration.NumberOfRetry = 0;
                        perfList.AddRange(perfData);
                    }
                    else
                    {
                        _configuration.NumberOfPerformance = 0;

                        Logger.Warn("Scom GetDbPerformanceListAsync no data:" + _configuration.ConfigId());
                        _configuration.Message = "No Data Return.";
                        _configuration.NumberOfRetry++;
                    }
                }
                else
                {
                    _configuration.NumberOfPerformance = 0;

                    Logger.Warn("Sitescope GetDbPerformanceListAsync no data:" + _configuration.ConfigId());
                    _configuration.Message = "No Data Return.";
                    _configuration.NumberOfRetry++;
                }
                _configuration.LastUpdateTime = DateTime.Now;
                //todo: move to outsite. crash
                //_webAppRepo.SaveSitescopeConnectorConfig(_configuration);
                return perfList;
            }
            catch (Exception exp)
            {
                Logger.Error("GetDbPerformanceListAsync Error." + _configuration.ConfigId(), exp);
            }
            return null;
        }

        public async Task<FsDbPerformanceList> GetAllPerformanceAsync()
        {
            try
            {
                var repo = new SiteScopeRepository(_configuration.ToSiteScopeConfiguration());

                var perfData = await Task.Run(() => repo.GetLastData());

                if (perfData.IsNotNull())
                {
                    return perfData.ToFsDbPerformanceList(_configuration);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllPerformanceAsync Error", exp);
            }
            return null;
        }
    }
}