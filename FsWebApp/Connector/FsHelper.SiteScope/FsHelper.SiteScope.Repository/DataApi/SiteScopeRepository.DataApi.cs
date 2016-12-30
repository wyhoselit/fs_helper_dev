using System;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsHelper.SiteScope.Model.Api;
using FsHelper.SiteScope.Repository.DataApi;

namespace FsHelper.SiteScope.Repository
{
    public partial class SiteScopeRepository
    {
        public async Task<SiteScopePerformanceDataViews> GetLastDataAsync(double ageInMinute = 0)
        {
            return await Task.Run(() => GetLastData(ageInMinute));
        }

        public SiteScopePerformanceDataViews GetLastData(double ageInMinute = 0)
        {
            try
            {
                ageInMinute = (ageInMinute.Equals(0)) ? _configuration.AgeInMinute : ageInMinute;
                var query = new SiteScopeGetDataQuery(ageInMinute);

                Logger.Debug("GetLastData: Query:" + query.ToJson());

                var perfMonitors = GetPerformanceData(query);
                return GetLastData(perfMonitors);
            }
            catch (Exception exp)
            {
                _repoOperationStatus.Add($"GetLastData for {ageInMinute} Error", exp);
                Logger.Error("GetLastData Error: " + _configuration.GetConfigId(), exp);
                return null;
            }
        }

        public SiteScopePerformanceDataViews GetLastData(string xmlData)
        {
            try
            {
                var perfData = xmlData?
                    .ParseXML<PerformanceMonitors>();
                return GetLastData(perfData);
            }
            catch (Exception exp)
            {
                _repoOperationStatus.Add("ParseXML Error", exp);
                Logger.Error("GetLastData Error: " + _configuration.GetConfigId(), exp);
                return null;
            }
        }

        public SiteScopePerformanceDataViews GetLastData(PerformanceMonitors perfMonitors)
        {
            try
            {
                if (perfMonitors?.Groups == null)
                    return null;
                return new SiteScopePerformanceDataViews(
                    perfMonitors.ToPerformanceData()
                        .OrderByDescending(t => t.UnixTime)
                        .GroupBy(g => new
                        {
                            g.GroupName,
                            g.MonitorName,
                            g.MonitorTargetName,
                            g.MonitorTargetIp,
                            g.MonitorType,
                            g.CounterName
                        })
                        .Select(l => new SiteScopePerformanceDataView
                        {
                            GroupName = l.Key.GroupName,
                            MonitorName = l.Key.MonitorName,
                            MonitorTargetName = l.Key.MonitorTargetName,
                            MonitorTargetIp = l.Key.MonitorTargetIp,
                            MonitorType = l.Key.MonitorType,
                            CounterName = l.Key.CounterName,
                            Value = l.First().Value,
                            UnixTime = l.First().UnixTime
                        }));
            }
            catch (Exception exp)
            {
                _repoOperationStatus.Add("Get Performance Data Error", exp);
                Logger.Error("GetLastData Error: " + _configuration.GetConfigId(), exp);
                return null;
            }
        }

        public PerformanceMonitors GetPerformanceData(SiteScopeGetDataQuery query)
        {
            var perfData = GetPerformanceDataXml(query);
            return perfData?
                .ParseXML<PerformanceMonitors>();
        }

        public string GetPerformanceDataXml(SiteScopeGetDataQuery query)
        {
            try
            {
                var api = _configuration.ToDataApi();

                var apiData = api?.getData(query.ToSiteScopeQuery(),
                    _configuration.Username,
                    _configuration.Password)
                    .GzipDecompressToString();
                return apiData;
            }
            catch (Exception exp)
            {
                _repoOperationStatus.Add($"{_configuration.GetConfigId()} Error: {query.ToJsonNullIgnore()}", exp);

                Logger.ErrorFormat("Query: {0}", query.ToJson());
                Logger.Error("GetPerformanceDataXml Error: " + _configuration.GetConfigId(), exp);

                return null;
            }
        }
    }
}