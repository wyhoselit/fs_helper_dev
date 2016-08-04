using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model;

namespace FsWeb.Repository
{

    #region

    #endregion

    public partial class WebAppRepository
    {
        private static Dictionary<string, string> _fsDashboardConfig = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public Dictionary<string, string> GetFsDashboardConfig()
        {
            try
            {
                if (_fsDashboardConfig == null || !_fsDashboardConfig.Any())
                {
                    var updateState = UpdateFsDashboardConfig();
                    if (updateState.Status && _fsDashboardConfig.IsNotNull() && _fsDashboardConfig.Any())
                    {
                        return _fsDashboardConfig;
                    }
                }
                return _fsDashboardConfig;
                
            }
            catch (Exception exp)
            {
                Logger.Error("GetFsDashboardConfig: Error", exp);
            }
            // still null.
            var config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            Logger.Error("GetFsDashboardConfig: config problem. set default value.");
            Logger.ErrorFormat("GetFsDashboardConfig: _fsdashboardConfig: {0}", _fsDashboardConfig?.ToJson());

            config.Add("cachepath", Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), ".Cache"));
            config.Add("cachefilename", "FsDashboard");
            config.Add("repocacheminute", "1");
            config.Add("autoupdatecache", false.ToString());
            config.Add("onlinecolor", Color.LimeGreen.HtmlColor());
            config.Add("criticalcolor", Color.MediumVioletRed.HtmlColor());
            config.Add("warningcolor", Color.DarkOrange.HtmlColor());
            config.Add("unknowncolor", Color.Gray.HtmlColor());
            config.Add("offlinecolor", Color.Crimson.HtmlColor());
            config.Add("maintenancecolor", Color.CadetBlue.HtmlColor());
            config.Add("notavailablecolor", Color.DarkSlateGray.HtmlColor());
            return config;
        }

        public Dictionary<string, string> GetFsDashboardConfigCache()
        {
            return _fsDashboardConfig;
        }

        public ExpandoObject GetFsDashboardConfigObjectCache()
        {
            return _fsDashboardConfig.ToExpando();
        }

        public ExpandoObject GetFsDashboardConfigObject()
        {
            return GetFsDashboardConfig().ToExpando();
        }

        public OperationStatus SaveFsDashboardConfig(Dictionary<string, object> dbConfig)
        {
            return SaveFsDashboardConfig(dbConfig.ToDictionary(p => p.Key, p => p.Value.ToString()));
        }

        public OperationStatus SaveFsDashboardConfig(Dictionary<string, string> dbConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                var fsDbConfig =
                    dbConfig.Where(s => !s.Value.IsEmpty())
                        .Select(
                            s =>
                                new FsDashboardConfig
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
                DataContext.FsDashboardConfigs.AddOrUpdate(k => k.Name, fsDbConfig);
                lock (CacheLockObject)
                {
                    DataContext.SaveChanges();

                    opStatus.Message = "Fs Dashboard Config have been saved.";
                    // update fsdashboardcache;
                    UpdateFsDashboardConfig();

                    opStatus.Data = GetFsDashboardConfig();
                }

                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveFsDashboardConfig Error.".Add(dbConfig.ToJsonNullIgnore(), exp.Message), exp);

                return OperationStatus.CreateFromException("Save Configuration Error. ", exp);
            }
        }

        public OperationStatus UpdateFsDashboardConfig()
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                var config =
                    new Dictionary<string, string>(
                        DataContext.FsDashboardConfigs
                            .ToList()
                            .ToDictionary(k => k.Name, k => k.Value),
                        StringComparer.OrdinalIgnoreCase);
                if (config.IsNotNull() && config.Any())
                {
                    //update version.
                    config["version"] = WebAppRepository.Version.ToString();

                    _fsDashboardConfig = config;
                    opStatus.Message = "FsDashboardConfig Update;";
                    return opStatus;
                }
                opStatus.Message = "return null?";
                opStatus.Status = false;
                Logger.Warn("UpdateFsDashboardConfig: No Data.");
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateFsDashboardConfig: Error", exp);
                return OperationStatus.CreateFromException("UpdateFsDashboardConfig: Error.", exp);
            }
        }

        public async Task<OperationStatus> SaveFsDashboardConfigAsync(Dictionary<string, string> dbConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                var fsDbConfig =
                    dbConfig.Where(s => !s.Value.IsEmpty())
                        .Select(
                            s =>
                                new FsDashboardConfig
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
                DataContext.FsDashboardConfigs.AddOrUpdate(k => k.Name, fsDbConfig);

                await DataContext.SaveChangesAsync();
                opStatus.Message = "Fs Dashboard Config have been saved.";

                //update _fsdashboardconfig;//
                UpdateFsDashboardConfig();

                opStatus.Data = GetFsDashboardConfig();
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveFsDashboardConfigAsync:  Error.".Add(dbConfig.ToJsonNullIgnore(), exp.Message), exp);

                return OperationStatus.CreateFromException("Save Configuration Error. ", exp);
            }
        }
    }
}