using System;
using System.IO;
using CommandLine;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.SiteScope.Model;
using log4net;
using SiteScope.Api.Debug.Helper;

namespace SiteScope.Api.Debug
{
    internal class Program
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (Program));

        private static void Main(string[] args)
        {
            var config = new SitescopeConfig();

            if (File.Exists(config.ConfigFile))
            {
                Logger.Debug("Config from " + config.ConfigFile);
                config = config.GetFromConfigFile();

                Logger.Debug(config.ToString());
            }

            config = Parser.Default.ParseArguments<SitescopeConfig>(args)
                .MapResult(
                    newInput =>
                    {
                        if (!newInput.Server.IsEmpty())
                            config.Server = newInput.Server;
                        if (!newInput.Username.IsEmpty())
                            config.Username = newInput.Username;
                        if (!newInput.Password.IsEmpty())
                            config.Password = newInput.Password;
                        config.SaveConfigFile();
                        return config;
                    },
                    errors =>
                    {
                        Logger.Error(errors.ToJson());
                        return config;
                    }
                );
            if (!config.IsComplete)
            {
                Console.WriteLine("Please fill All information.");

                Console.WriteLine("config Info:" + config.ToJson(JsonFormatting.Indented));
                Logger.Info(config.ToJson());
                Logger.Error("Configuration not Complete.");
                Console.ReadKey();
                return;
            }
            var siteScopeConfig = new SiteScopeConfiguration
            {
                ApiUrl = config.Server,
                Username = config.Username,
                Password = config.Password
            };
            var engine = new SiteScopeEngine(siteScopeConfig);

            engine.SaveLastDataAnalysis();

        }
    }
}