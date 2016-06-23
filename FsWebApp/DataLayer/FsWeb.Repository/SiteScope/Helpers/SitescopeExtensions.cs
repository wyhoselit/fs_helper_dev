using System;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsWeb.Models;

namespace FsWeb.Repository.SiteScope.Helpers
{
    public static class SitescopeExtensions
    {
        public static SiteScopeConfiguration ToSiteScopeConfiguration(this SitescopeConnectorConfiguration connector)
        {
            return
                SitescopeAutoMapperConfig.Mapper.Map<SitescopeConnectorConfiguration, SiteScopeConfiguration>(connector);
        }

        public static string ConfigId(this SitescopeConnectorConfiguration config)
        {
            var server = config.Server;
            try
            {
                var myUri = new Uri(config.Server);
                server = myUri.Host;
            }
            catch (Exception)
            {
            }
            return "{0}{1}".FormatString(
                server,
                config.Username);
        }

        public static string ConfigId(this SiteScopeConfiguration config)
        {
            return SitescopeAutoMapperConfig.Mapper
                .Map<SiteScopeConfiguration, SitescopeConnectorConfiguration>
                (config)
                .ConfigId();
        }
    }
}