using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Dynamic;
using System.Linq;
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
        public Dictionary<string, string> GetFsDashboardConfig()
        {
            var config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var isDirty = false;
            try
            {
                                //Using a different DBContext for each thread solve the problem.
                                config =
                    new Dictionary<string, string>(
                        DataContext.FsDashboardConfigs
                        .ToList()
                        .ToDictionary(k => k.Name, k => k.Value),
                        StringComparer.OrdinalIgnoreCase);
                _fsdashboardConfig = config;
            }
            catch (Exception exp)
            {
                config = _fsdashboardConfig;
                //todo: known bugs
                //Crash???
                //                描述: 處理序已終止，因為有未處理的例外狀況。 
                //例外狀況資訊: System.AccessViolationException
                //   於 System.Data.SQLite.UnsafeNativeMethods.sqlite3_busy_timeout(IntPtr, Int32)
                //             於 System.Linq.Enumerable.ToList[[System.__Canon, mscorlib, Version = 4.0.0.0, Culture = neutral, PublicKeyToken = b77a5c561934e089]](System.Collections.Generic.IEnumerable`1 < System.__Canon >)
                //於 FsWeb.Repository.WebAppRepository.GetFsDashboardConfig()

                //http://stackoverflow.com/questions/24286158/entity-framework-with-sqlite-error-an-error-occurred-while-reading-from-the-sto
                // An error occurred while executing the command definition. See the inner exception for details. ---> System.Data.SQLite.SQLiteException: library routine called out of sequence
                //null connection or database handle
                //The problem was caused by multiple thread that query the db using the same DBContext.
                //             System.InvalidOperationException: Unexpected connection state.When using a wrapping provider ensure that the StateChange event is implemented on the wrapped DbConnection.
                //於 System.Data.Entity.Core.Objects.ObjectContext.EnsureContextIsEnlistedInCurrentTransaction [T](Transaction currentTransaction, Func`1 openConnection, T defaultValue)
                //          System.Data.Entity.Core.EntityCommandExecutionException: An error occurred while executing the command definition.See the inner exception for details. --->System.Data.SQLite.SQLiteException: library routine called out of sequence
                //null connection or database handle

                //   於 System.Data.SQLite.SQLite3.Prepare(SQLiteConnection cnn, String strSql, SQLiteStatement previous, UInt32 timeoutMS, String & strRemain)


                Logger.Error("GetFsDashboardConfig Error", exp);
            }
            
            if(config == null || !config.Any())
            {
                Logger.Error("GetFsDashboardConfig: config problem. set default value.");
                Logger.ErrorFormat("GetFsDashboardConfig: _fsdashboardConfig: {0}", _fsdashboardConfig?.ToJson());

                if(config == null ) config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); 

                var check = new[]
                {
                    "OnlineColor", "CriticalColor", "WarningColor", "UnknownColor", "InformationColor",
                    "OffLineColor", "MaintenanceColor", "NotAvailableColor", "ItemForeground",
                    "WidgetBackground", "WidgetForeground", "AutoUpdateCache", "AutoUpdateRateSec"
                };
                foreach (var s in check)
                {
                    if (!config.ContainsKey(s))
                    {
                        Logger.WarnFormat("GetFsDashboardConfig: {0} not found", s);
                        isDirty = true;
                        if (s.Match("AutoUpdateCache"))
                        {
                            config.Add(s.ToLower(), false.ToString());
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
            }
                return config;

        }

        public Dictionary<string, string> GetFsDashboardConfigCache()
        {
            try
            {
                return cacheMemory.GetOrSet(
               () => { return GetFsDashboardConfig(); },
               GetType().FullName + ".FSDashboardConfig",
               TimeSpan.FromSeconds(10));
            }
            catch (Exception exp)
            {

                Logger.Error("GetFsDashboardConfigCache: Error ", exp);
                Logger.ErrorFormat("GetFsDashboardConfigCache: Return _fsdashboardConfig: {0}", _fsdashboardConfig?.ToJson());

                return _fsdashboardConfig;
            }
           
        }

        public ExpandoObject GetFsDashboardConfigObjectCache()
        {
            return cacheMemory.GetOrSet(
                () => { return GetFsDashboardConfig().ToExpando(); },
                GetType().FullName + ".FSDashboardConfig",
                TimeSpan.FromSeconds(10));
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
                opStatus.Data = GetFsDashboardConfig();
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