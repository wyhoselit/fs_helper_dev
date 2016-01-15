namespace FsWeb.WebApp.Extensions
{
    using FsWeb.WebApp.Models;

    public static class WebAppConfigExtensions
    {
        public static WebAppConfig UpdateConfig(this WebAppConfig orgConfig, WebAppConfig newConfig)
        {
            var updateConfig = new WebAppConfig();
            updateConfig.Host = newConfig.Host ?? orgConfig.Host;
            updateConfig.Port = (newConfig.Port> 0 ) ? newConfig.Port: orgConfig.Port;
            updateConfig.ConfigFile = newConfig.ConfigFile ?? orgConfig.ConfigFile;
            updateConfig.ConfigFolder = newConfig.ConfigFolder ?? orgConfig.ConfigFolder;
            
            return updateConfig;
        }
    }
}
