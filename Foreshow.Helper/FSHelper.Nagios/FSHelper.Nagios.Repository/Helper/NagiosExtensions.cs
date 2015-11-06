using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FSHelper.Nagios.Model;
using log4net;

namespace FSHelper.Nagios.Repository.Helper
{
    public static class NagiosExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public static NagiosServiceStateViews Filter(this NagiosServiceStateViews serviceStateViews, NagiosServiceStateFilter filter)
        {

            try
            {
                if(filter.IsEmpty) return serviceStateViews;

                if (!filter.HostAlias.IsEmpty() && !filter.HostAlias.Trim().IsEmpty())
                {
                    filter.HostAliases.AddRange(filter.HostAlias.Trim().Split(filter.SplitBy));
                }
                if ( !filter.HostGroup.IsEmpty() &&  !filter.HostGroup.Trim().IsEmpty())
                {
                    filter.HostGroups.AddRange(filter.HostGroup.Trim().Split(filter.SplitBy));
                }
                if (!filter.ServiceDisplayName.IsEmpty() && !filter.ServiceDisplayName.Trim().IsEmpty())
                {
                    filter.ServiceDisplayNames.AddRange(filter.ServiceDisplayName.Trim().Split(filter.SplitBy));
                }
                var filterNode = serviceStateViews
                    .Where(
                    s => (
                        !filter.HostAliases.Any()
                        || filter.HostAliases.Any(
                            f => s.HostAlias.Contains(f,StringComparison.OrdinalIgnoreCase))
                            )
                      &&(
                        !filter.HostGroups.Any()
                        || filter.HostGroups.Any(f => s.HostGroup.Contains(f,StringComparison.OrdinalIgnoreCase))
                      )
                      && (
                        !filter.ServiceDisplayNames.Any()
                        || filter.ServiceDisplayNames.Any(f => s.ServiceDisplayName.Contains(f, StringComparison.OrdinalIgnoreCase))
                      ) 
                      && (
                       !filter.HostAddresses.Any()
                        || filter.HostAddresses.Any(f => s.HostAddress.Contains(f, StringComparison.OrdinalIgnoreCase))
                      )
                      && (
                        filter.ServiceCurrentStateRange.IsNull()
                        || filter.ServiceCurrentStateRange.Includes(s.ServiceCurrentState)
                      )
                      && (
                        filter.ServiceOutput.IsEmpty()
                        || (s.ServiceOutput ?? string.Empty).Contains(
                            filter.ServiceOutput,StringComparison.OrdinalIgnoreCase
                                )
                      )
                      && (
                        filter.ServicePerfData.IsEmpty()
                        || (s.ServicePerfData ?? string.Empty).Contains(
                            filter.ServicePerfData, StringComparison.OrdinalIgnoreCase
                                )
                      )
                      && (
                        filter.ServicePerfData.IsEmpty()
                        || (s.ServicePerfData ?? string.Empty).Contains(
                            filter.ServicePerfData, StringComparison.OrdinalIgnoreCase
                                )
                      )
                      && (
                        filter.ServiceUpdateRange.IsNull()
                        || filter.ServiceUpdateRange.ToTimeRange().HasInside(s.StatusUpdateTime)
                      )
                    );
                return filterNode.ToList().ToNagiosServices();
            }
            catch (Exception exp)
            {
                    Logger.Error("Filter: Error" + exp.Message , exp);
                return new NagiosServiceStateViews();
            }
           
        }


        public static NagiosServiceStateViews ToNagiosServices(this List<NagiosServiceStateView> nagiosServicesList)
        {
            return new NagiosServiceStateViews(nagiosServicesList);
        }

        public static string ToConnectionString(this MySqlDbSetting dbSetting)
        {
            //https://www.connectionstrings.com/mysql/
            return "server={0};port={1};database={2};uid={3};Pwd={4};".FormatString(
                dbSetting.Server, dbSetting.Port, dbSetting.Database, dbSetting.UserName, dbSetting.Password
                );
        }
    }
}
