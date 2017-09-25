using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        public Dictionary<string, string> GetFsDashboardConfigScope()
        {
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.CreateReadOnly())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    var isDirty = false;
                    var config =
                        new Dictionary<string, string>(
                            dbContext.FsDashboardConfigs.ToDictionary(k => k.Name, k => k.Value),
                            StringComparer.OrdinalIgnoreCase);
                    var check = new[]
                    {
                    "OnlineColor", "CriticalColor", "WarningColor", "UnknownColor", "InformationColor",
                    "OffLineColor", "MaintenanceColor", "NotAvailableColor", "ItemForeground",
                    "WidgetBackground", "WidgetForeground", "UseSqLiteCache", "AutoUpdateCache", "AutoUpdateRateSec"
                };
                    foreach (var s in check)
                    {
                        if (!config.ContainsKey(s))
                        {
                            isDirty = true;
                            if (s.Match("UseSqLiteCache"))
                            {

                                config.Add(s.ToLower(), false.ToString());
                                continue;
                            }
                            if (s.Match("AutoUpdateCache"))
                            {
                                config.Add(s.ToLower(), true.ToString());
                                continue;
                            }
                            if (s.Match("AutoUpdateRateSec"))
                            {
                                config.Add(s.ToLower(), "60");
                                continue;
                            }
                            config.Add(s.ToLower(), Color.Gray.HtmlColor());
                        }
                    }
                    if (isDirty)
                    {
                        SaveFsDashboardConfigScope(config);
                    }
                    return config;
                }
            }
            catch (Exception)
            {
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        public OperationStatus SaveFsDashboardConfigScope(Dictionary<string, object> dbConfig)
        {
            return SaveFsDashboardConfigScope(dbConfig.ToDictionary(p => p.Key, p => p.Value.ToString()));
        }


        public OperationStatus SaveFsDashboardConfigScope(Dictionary<string, string> dbConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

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
                    dbContext.FsDashboardConfigs.AddOrUpdate(k => k.Name, fsDbConfig);

                    dbContextScope.SaveChanges();
                    opStatus.Message = "Fs Dashboard Config have been saved.";
                    opStatus.Data = GetFsDashboardConfigScope();
                }
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveFsDashboardConfig Error.".Add(dbConfig.ToJsonNullIgnore(), exp.Message), exp);

                return OperationStatus.CreateFromException("Save Configuration Error. ", exp);
            }
        }


        public async Task<OperationStatus> SaveFsDashboardConfigScopeAsync(Dictionary<string, string> dbConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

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
                    dbContext.FsDashboardConfigs.AddOrUpdate(k => k.Name, fsDbConfig);

                    await dbContextScope.SaveChangesAsync();
                    opStatus.Message = "Fs Dashboard Config have been saved.";
                    opStatus.Data = GetFsDashboardConfigScope();
                }
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveFsDashboardConfig Error.".Add(dbConfig.ToJsonNullIgnore(), exp.Message), exp);

                return OperationStatus.CreateFromException("Save Configuration Error. ", exp);
            }
        }

    }
}
