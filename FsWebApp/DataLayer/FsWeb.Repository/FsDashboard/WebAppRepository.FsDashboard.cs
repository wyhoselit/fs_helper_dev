using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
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
        //private static Dictionary<string, string> _fsDashboardConfig = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        //cacheMemory.GetRuntimeData<Dictionary<string, string>> ("FsDashboardConfig");

        public Dictionary<string, string> GetFsDashboardConfigFromSqLite()
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                ReaderWriterLock.EnterReadLock();

                if (DataContext.Database.Connection.State != ConnectionState.Open
                      && DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }

                var config =
                    new Dictionary<string, string>(
                        DataContext.FsDashboardConfigs
                            .ToList()
                            .ToDictionary(k => k.Name, k => k.Value),
                        StringComparer.OrdinalIgnoreCase);
                opStatus.RecordsAffected = DataContext.SaveChanges();
                if (config.IsNotNull() && config.Any())
                {
                    //update version.
                    config["version"] = WebAppRepository.Version.ToString();

                    cacheMemory.GetOrUpdateRuntimeData(() => config, "FsDashboardConfig");

                    opStatus.Message = "FsDashboardConfig Update;";
                    return config;
                }

                opStatus.Message = "return null?";
                opStatus.Status = false;
                Logger.Warn("GetFsDashboardConfigFromSqLite: No Data.");
                return null;
            }
            catch (Exception exp)
            {
                Logger.Error("GetFsDashboardConfigFromSqLite: Error", exp);
                return null;
            }
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public Dictionary<string, string> GetFsDashboardConfig()
        {
            try
            {
                var fsDashboardConfig = cacheMemory.GetOrSetRuntimeData(GetFsDashboardConfigFromSqLite, "FsDashboardConfig");
                //cacheMemory.GetRuntimeData <Dictionary<string, string> > ("FsDashboardConfig");

                if (fsDashboardConfig.IsNotNull() && fsDashboardConfig.Any())
                {
                    return fsDashboardConfig;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetFsDashboardConfig: Error", exp);
            }
            // still null.
            var config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            Logger.Error("GetFsDashboardConfig: config problem. set default value.");
            //Logger.ErrorFormat("GetFsDashboardConfig: _fsdashboardConfig: {0}", fsDashboardConfig?.ToJson());

            config.Add("cachepath", Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), ".Cache"));
            config.Add("cachefilename", "FsDashboard");
            config["version"] = WebAppRepository.Version.ToString();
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
        [Obsolete("GetFsDashboardConfig()")]
        public Dictionary<string, string> GetFsDashboardConfigCache()
        {
            return GetFsDashboardConfig();
        }
        [Obsolete("GetFsDashboardConfigObject()")]
        public ExpandoObject GetFsDashboardConfigObjectCache()
        {
            return GetFsDashboardConfig().ToExpando();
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
            var opStatus = new OperationStatus { Status = true };
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveFsDashboardConfig: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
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
                    //lock (CacheLockObject)
                    //{
                    opStatus.RecordsAffected = DataContext.SaveChanges();

                    opStatus.Message = "Fs Dashboard Config have been saved.";
                    // update fsdashboardcache;
                    UpdateFsDashboardConfig();

                    opStatus.Data = GetFsDashboardConfig();
                    //}

                    return opStatus;
                }

            }
            catch (Exception exp)
            {
                Logger.Error($"SaveFsDashboardConfig: Error {dbConfig.ToJsonNullIgnore()}", exp);

                return OperationStatus.CreateFromException("Save Configuration Error. ", exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"SaveFsDashboardConfig: Sleep 10");
                Thread.Sleep(10);
                return SaveFsDashboardConfig(dbConfig);
            }
            return opStatus;
        }



        public OperationStatus UpdateFsDashboardConfig()
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                ReaderWriterLock.EnterReadLock();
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

                    cacheMemory.GetOrUpdateRuntimeData(() => config, "FsDashboardConfig");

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
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public async Task<OperationStatus> SaveFsDashboardConfigAsync(Dictionary<string, string> dbConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveFsDashboardConfigAsync: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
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

            }
            catch (Exception exp)
            {
                Logger.Error($"SaveFsDashboardConfigAsync:  Error.{dbConfig.ToJsonNullIgnore()}", exp);

                return OperationStatus.CreateFromException("Save Configuration Error. ", exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"SaveFsDashboardConfigAsync: Sleep 10");
                Thread.Sleep(10);
                return await SaveFsDashboardConfigAsync(dbConfig);
            }
            return opStatus;
        }
    }
}