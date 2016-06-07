using System.Reflection;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsHelper.SiteScope.Repository.SiteScopeDataApi;
using log4net;

namespace FsHelper.SiteScope.Repository.DataApi
{
    public static class SiteScopeExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static SiteScopeExternalDataAPI ToDataApi(this SiteScopeConfiguration config)
        {
            if (config.IsNull() || !config.IsComplete)
            {
                Logger.WarnFormat("Configuration not Complete.\n {0}",
                    config.ToJson());
                return null;
            }
            var api = new SiteScopeExternalDataAPI();
            api.Url = config.ApiUrl;

            return api;
        }

        public static string[] ToSiteScopeQuery(this SiteScopeGetDataQuery dataQuery)
        {
            string[] query =
            {
                (dataQuery.StartTime.DateTimeToUnixTimestamp()*1000).ToString("#"),
                (dataQuery.EndTime.DateTimeToUnixTimestamp()*1000).ToString("#"),
                dataQuery.MonitorType,
                dataQuery.MonitorType2,
                dataQuery.TargetServer,
                dataQuery.TargetServer2,
                dataQuery.Granularity
            };
            return query;
        }
    }
}