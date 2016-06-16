using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsHelper.SiteScope.Model.Api;
using FsHelper.SiteScope.Repository.DataApi;

namespace FsHelper.SiteScope.Repository
{
    public partial class SiteScopeRepository
    {
        public List<SiteScopePerformanceData> GetLastData(double ageInMinute = 0)
        {
            try
            {
                ageInMinute = (ageInMinute == 0) ? _configuration.AgeInMinute: ageInMinute;
                var query = new SiteScopeGetDataQuery(ageInMinute);

                Logger.Debug("Query:" + query.ToJson());

                var perfMonitors = GetPerformanceData(query);
                return GetLastData(perfMonitors);

            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("GetLastData Error", exp);
                return null;
            }
        }

        public List<SiteScopePerformanceData> GetLastData(string xmlData)
        {
            try
            {
              var perfData =  xmlData?
                                .ParseXML<PerformanceMonitors>();
                return GetLastData(perfData);
            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("GetlastData Error", exp);
                return null;
            }
        }
        public List<SiteScopePerformanceData> GetLastData(PerformanceMonitors perfMonitors)
        {
            try
            {
                if (perfMonitors?.Groups == null)
                    return null;
                return perfMonitors.ToPerformanceData()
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
                    .Select(l => new SiteScopePerformanceData
                    {
                        GroupName = l.Key.GroupName,
                        MonitorName = l.Key.MonitorName,
                        MonitorTargetName = l.Key.MonitorTargetName,
                        MonitorTargetIp = l.Key.MonitorTargetIp,
                        MonitorType = l.Key.MonitorType,
                        CounterName = l.Key.CounterName,
                        Value = l.First().Value,
                        UnixTime = l.First().UnixTime
                    })
                    .ToList();

            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("GetLastData Error", exp);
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
                Logger.ErrorFormat("Query: {0}", query.ToJson());
                Logger.ErrorFormat("GetPerformanceDataXml Error", exp);

                return null;
            }
        }
    }
}