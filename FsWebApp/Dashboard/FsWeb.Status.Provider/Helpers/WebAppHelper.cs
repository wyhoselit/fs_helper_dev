using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Status.Provider.Helpers
{
    using System.IO;

    using Foreshow.Helper;
    using Foreshow.Helper.Windows;

    using Microsoft.Win32;

    public class WebAppHelper
    {



        public static string GetWebUrlFromRegistry()
        {
            var regHelper = new RegistryHelper();
            var configFile = string.Empty;
            var configFolder = string.Empty;
            var webapiurl = string.Empty;

            var regStatus = regHelper.RegistryRead(Registry.LocalMachine, @"SOFTWARE\FsWebApp", "ConfigFile");
            if (regStatus.Status)
            {
                configFile = regStatus.OperationID as string;
            }

            regStatus = regHelper.RegistryRead(Registry.LocalMachine, @"SOFTWARE\FsWebApp", "ConfigFolder");
            if (regStatus.Status)
            {
                configFolder = regStatus.OperationID as string;
            }
            if (configFile.IsEmpty() || configFolder.IsEmpty())
            {
                return webapiurl;
            }

            
                var configPath = Path.Combine(configFolder, configFile);
                if (!File.Exists(configPath))
                {
                    return webapiurl;

                }

                var config = configPath.ReadJsonFile<WebAppConfig>();
                if (config.IsNotNull())
                {
                    return "http://{0}:{1}".FormatString(config.Host, config.Port);
                }

            return webapiurl;
        }
    }
}
