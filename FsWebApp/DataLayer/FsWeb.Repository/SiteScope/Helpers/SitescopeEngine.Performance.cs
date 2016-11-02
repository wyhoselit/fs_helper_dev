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
                    _configuration.LastUpdateTime = DateTime.Now;

                    if (perfData.IsNotNull() && perfData.Any())
                    {
                        _configuration.NumberOfPerformance = perfData.Count;
                        _configuration.LastPerformanceTime = perfData.Max(m => m.ModificationTime);
                        _configuration.CanConnect = true;
                        _configuration.NumberOfRetry = 0;
                        _configuration.Message = "";
                        _configuration.ExceptionMessage = "";
                        perfList.AddRange(perfData);
                        _webAppRepo.UpdateAllConfigurationInMemory(_configuration);

                        return perfList;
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
                
            }
            catch (Exception exp)
            {
                _configuration.LastUpdateTime = DateTime.Now;
                _configuration.NumberOfPerformance = 0;
                _configuration.CanConnect = false;
                _configuration.NumberOfRetry++;
                _configuration.Message = "Exception: " + exp.Message;
                _configuration.ExceptionMessage = exp.Message;

                Logger.Error("GetDbPerformanceListAsync Error." + _configuration.ConfigId(), exp);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(_configuration);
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