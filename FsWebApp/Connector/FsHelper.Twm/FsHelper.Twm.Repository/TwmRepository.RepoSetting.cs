using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Twm.Repository.Model;

namespace FsHelper.Twm.Repository
{
    public partial class TwmRepository
    {
        private static Dictionary<string, string> _repoConfig =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public TimeSpan GetCacheTime 
        {
            get
            {
                if (GetRepoConfig().ContainsKey("cacheminute"))
                {
                    return TimeSpan.FromMinutes(GetRepoConfig()["cacheminute"].TryGetDouble());
                }
                Logger.Warn("GetCacheTime: From default??");
                return TimeSpan.FromMinutes(1);
            }
       
        }

        public Dictionary<string, string> GetRepoConfig()
        {
            try
            {
                if (_repoConfig == null || !_repoConfig.Any())
                {
                    var updateState = UpdateRepoConfig();
                    if (updateState.Status && _repoConfig.IsNotNull() && _repoConfig.Any())
                    {
                        return _repoConfig;
                    }
                }
                return _repoConfig;
            }
            catch (Exception exp)
            {
                Logger.Error("GetRepoConfig: Error", exp);
            }

            //still null
            var config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Logger.Error("GetRepoConfig: config problem. set default value.");

            config.Add(
                "CacheMinute", "30"
                );

            return config;
        }

        public OperationStatus UpdateRepoConfig()
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                var config =
                    new Dictionary<string, string>(
                        DataContext.TwmRepoConfigs
                            .ToList()
                            .ToDictionary(k => k.Name, k => k.Value),
                        StringComparer.OrdinalIgnoreCase);
                if (config.IsNotNull() && config.Any())
                {
                    //update version.
                    config["version"] = GetType().Assembly.GetVersion().ToString();

                    _repoConfig = config;
                    opStatus.Message = "RepoConfig Update;";
                    return opStatus;
                }
                opStatus.Message = "return null?";
                opStatus.Status = false;
                Logger.Warn("UpdateRepoConfig: No Data.");
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateRepoConfig: Error", exp);
                return OperationStatus.CreateFromException("UpdateRepoConfig: Error.", exp);
            }
        }

        public OperationStatus SaveRepoConfig(Dictionary<string, object> dbConfig)
        {
            return SaveRepoConfig(dbConfig.ToDictionary(p => p.Key, p => p.Value.ToString()));
        }

        public OperationStatus SaveRepoConfig(Dictionary<string, string> dbConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                var fsDbConfig =
                    dbConfig.Where(s => !s.Value.IsEmpty())
                        .Select(
                            s =>
                                new TwmRepoConfig
                                {
                                    Name = s.Key.ToLower(),
                                    Value = s.Value.ToString(),
                                    UpdateOn = DateTime.Now
                                })
                        .ToArray();
                if (!fsDbConfig.Any())
                {
                    opStatus.Message = "No value to update.";
                    return opStatus;
                }
                DataContext.TwmRepoConfigs.AddOrUpdate(k => k.Name, fsDbConfig);
                lock (CacheLockObject)
                {
                    DataContext.SaveChanges();

                    opStatus.Message = "Repo Config have been saved.";
                    // update fsdashboardcache;
                    UpdateRepoConfig();

                    opStatus.Data = _repoConfig;
                }

                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveRepoConfig Error.".Add(dbConfig.ToJsonNullIgnore(), exp.Message), exp);

                return OperationStatus.CreateFromException("SaveRepoConfig Error. ", exp);
            }
        }
    }
}