using System;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsWeb.Models;

namespace FsWeb.Repository.SiteScope.Helpers
{
    public static class SitescopeExtensions
    {
        public static TimeSpan CacheRepoTime(this SitescopeConnectorConfiguration config)
        {
            return TimeSpan.FromMinutes(config.CacheDatabaseMinute);
        }

        public static SiteScopeConfiguration ToSiteScopeConfiguration(this SitescopeConnectorConfiguration connector)
        {
            return
                new SiteScopeConfiguration
                {
                    ApiUrl = connector.Server,
                    AgeInMinute = connector.AgeInMinute,
                    Password = connector.Password.Decrypt(),
                    Username = connector.Username
                };
        }

        public static SitescopeConnectorConfiguration ToSitescopeConnectorConfiguration(
            this SiteScopeConfiguration config)
        {
            return
                new SitescopeConnectorConfiguration
                {
                    Server = config.ApiUrl,
                    AgeInMinute = config.AgeInMinute,
                    Password = config.Password.Encrypt(),
                    Username = config.Username
                };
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
            return
                config.ToSitescopeConnectorConfiguration().ConfigId();
        }
    }
}