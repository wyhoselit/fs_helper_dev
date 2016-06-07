using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsHelper.SiteScope.Model.Api;
using FsHelper.SiteScope.Repository.DataApi;

namespace FsHelper.SiteScope.Repository
{
    public partial  class SiteScopeRepository
    {
        public List<SiteScopePerformanceData> GetlastData()
        {
            try
            {
                var api = _configuration.ToDataApi();
                if (api == null)
                    return null;

                var perfData = new List<SiteScopePerformanceData>();
                var query = new SiteScopeGetDataQuery(DateTime.UtcNow.AddMinutes(
                    -1 * _configuration.AgeInMinute
                    ));

                
                return perfData;
            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("GetLastData Error", exp);
                return null;
            }
           
        }

        public PerformanceMonitors GetPerformanceData(SiteScopeGetDataQuery query)
        {
            try
            {
                var api = _configuration.ToDataApi();

                var perfData =api?.getData(query.ToSiteScopeQuery(),
                    _configuration.Username,
                    _configuration.Password)
                    .GzipDecompressToString()
                    .ParseXML<PerformanceMonitors>();
               

                return perfData;
            }
            catch (Exception exp)
            {
                Logger.ErrorFormat("Query: {0}", query.ToJson());
                Logger.ErrorFormat("GetPerformanceData Error", exp);

                return null;
            }
        }
    }
}
