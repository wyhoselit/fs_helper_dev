using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        private readonly string extraDataConfigType = "ExtraDataConfig";


        public Dictionary<string, string> GetExtraDataConfig()
        {
            var config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var extraConfigs = GetAllGeneralConnectorConfiguations().Where(w => w.Type == extraDataConfigType).ToList();
            foreach (var extraConfig in extraConfigs)
            {
                extraConfig.Config.FromJson<Dictionary<string, string>>()
                    .ToList()
                    .ForEach(x => config[x.Key] = x.Value);
            }

            if (config.Any())
            {
                Logger.Debug($"GetExtraDataConfig:  return #{config.Count}");
                config["version"] = GetType().Assembly.GetVersion().ToString();
                return config;
            }

            Logger.Error("GetExtraDataConfig: config problem. set default value.");

            config["CacheMinute"] = "30";
            config["version"] = GetType().Assembly.GetVersion().ToString();
            SaveExtraDataConfig(config);
            return config;
        }

        public OperationStatus UpdateExtraDataConfig()
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                var dbData = DataContext.GeneralConnectorConfiguations
                    .Where(w => w.Type == extraDataConfigType)
                    .ToList();

                var config =
                    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var extraDataConfig in dbData)
                {
                    foreach (var c in extraDataConfig.Config
                        .FromJson<Dictionary<string, string>>())
                    {
                        if (config.ContainsKey(c.Key))
                        {
                            config[c.Key] = c.Value;
                        }
                        else
                        {
                            config.Add(c.Key, c.Value);
                        }
                    }
                }


                if (config.IsNotNull() && config.Any())
                {
                    //update version.
                    config["version"] = GetType().Assembly.GetVersion().ToString();

                    //= config;
                    opStatus.Message = "RepoConfig Update;";
                    return opStatus;
                }
                opStatus.Message = "return null?";
                opStatus.Status = false;
                Logger.Warn("UpdateExtraDataConfig: No Data.");
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateExtraDataConfig: Error", exp);
                return OperationStatus.CreateFromException("UpdateExtraDataConfig: Error.", exp);
            }
        }

        public OperationStatus SaveExtraDataConfig(Dictionary<string, object> dbConfig)
        {
            return SaveExtraDataConfig(dbConfig.ToDictionary(p => p.Key, p => p.Value.ToString()));
        }

        public OperationStatus SaveExtraDataConfig(Dictionary<string, string> extraConfig)
        {
            try
            {
                var currentConfig =
                    GetAllGeneralConnectorConfiguations().FirstOrDefault(w => w.Type == extraDataConfigType) ??
                    new GeneralConnectorConfiguation
                    {
                        Type = extraDataConfigType,
                        Config = ""
                    };

                //https://stackoverflow.com/questions/294138/merging-dictionaries-in-c-sharp
                var current = currentConfig.Config.FromJson<Dictionary<string, string>>() ??
                              new Dictionary<string, string>()
                    ;

                extraConfig.ToList()
                    .ForEach(x =>
                        current[x.Key] = x.Value
                    );
                current["version"] = GetType().Assembly.GetVersion().ToString();
                currentConfig.Config = current.ToJson();
                var saveResult = SaveGeneralConnectorConfig(currentConfig);
                saveResult.Data = current;
                return saveResult;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveExtraDataConfig: Error.".Add(extraConfig.ToJsonNullIgnore(), exp.Message), exp);

                return OperationStatus.CreateFromException("SaveExtraDataConfig Error. ", exp);
            }
        }
    }
}