using System;
using System.IO;
using System.Reflection;
using CommandLine;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using log4net;
using Newtonsoft.Json;

namespace SiteScope.Api.Debug
{
    public class SitescopeConfig
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private string _configFile = "SitescopeConfig.conf";

        [Option('s', "Server", Required = false,
            HelpText = "Input Sitescope Server.")]
        public string Server { get; set; }

        [Option('u', "Username", Required = false,
            HelpText = "Input Username.")]
        public string Username { get; set; }

        [Option('p', "Password", Required = false,
            HelpText = "Input Password.")]
        public string Password { get; set; }

        [Option('f', "From", Required = false,
            HelpText = "Input Start From mintue.")]
        public int? Start { get; set; }

        [Option('t', "Times", Required = false,
            HelpText = "Input Collect times.")]
        public int? Times { get; set; }

        [JsonIgnore]
        public string ConfigFile
        {
            get { return GetConfigFile; }
            set { _configFile = value; }
        }

        [JsonIgnore]
        private string GetConfigFile
        {
            get
            {
                return _configFile.IsPathRooted()
                    ? _configFile
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _configFile);
            }
        }

        [JsonIgnore]
        public bool IsComplete => !Server.IsEmpty()
                                  && !Username.IsEmpty()
                                  && !Password.IsEmpty();

        public SitescopeConfig GetFromConfigFile()
        {
            var config = new SitescopeConfig();
            if (!File.Exists(GetConfigFile)) return config;

            Logger.Debug("Log Config from " + GetConfigFile);
            try
            {
                config = GetConfigFile.ReadJsonFile<SitescopeConfig>();

                return config.IsNotNull() ? config : new SitescopeConfig();
            }
            catch (Exception exp)
            {
                Logger.Error("Get Config Error", exp);
                return config;
            }
        }

        public void SaveConfigFile()
        {
            try
            {
                this.WriteJsonFile(GetConfigFile, jsonFormat: JsonFormatting.Indented);
                Logger.Debug("update Config file");
            }
            catch (Exception exp)
            {
                Logger.Error("Save Config Error.", exp);
            }
        }
    }
}