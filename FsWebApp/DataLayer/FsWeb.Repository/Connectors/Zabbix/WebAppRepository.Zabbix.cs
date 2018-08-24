using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        private readonly ConcurrentDictionary<int, ZabbixConnectorConfiguration> _allZabbixConfigurations =
            new ConcurrentDictionary<int, ZabbixConnectorConfiguration>();
        private readonly string _zabbixAllMemoryId = "AllZabbixConnectorConfig";
        public ZabbixConnectorConfiguration UpdateAllConfigurationInMemory(ZabbixConnectorConfiguration config, bool fromDb = false,
            bool resetError = false)
        {
            try
            {
                ZabbixConnectorConfiguration toUpdate;
                _allZabbixConfigurations.TryGetValue(config.Id, out toUpdate);
                if (toUpdate == null)
                {
                    _allZabbixConfigurations.GetOrAdd(config.Id, config);
                }
                else
                {
                    if (fromDb)
                    {
                        toUpdate.MysqlServer = config.MysqlServer;
                        toUpdate.MysqlPort = config.MysqlPort;
                        toUpdate.MysqlDatabase = config.MysqlDatabase;
                        toUpdate.MysqlUsername = config.MysqlUsername;
                        toUpdate.MysqlPassword = config.MysqlPassword;
                        toUpdate.CacheDatabaseMinute = config.CacheDatabaseMinute;
                        toUpdate.Active = toUpdate.Active;
                        toUpdate.CollectHealthState = config.CollectHealthState;
                        if (resetError)
                        {
                            toUpdate.LastUpdateTime = config.LastUpdateTime;
                            Logger.Debug("UpdateAllConfigurationInMemory: Reset Error");
                            toUpdate.NumberOfRetry = 0;
                            toUpdate.Message = string.Empty;
                            toUpdate.ExceptionMessage = string.Empty;
                        }
                    }
                    else
                    {
                        toUpdate.CopyPropertiesFrom(config);
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllConfigurationInMemory: Error",exp);
            }

            return _allZabbixConfigurations[config.Id] ?? new ZabbixConnectorConfiguration();
        }

        public OperationStatus SaveZabbixConnectorConfig(ZabbixConnectorConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                Logger.Debug($"Zabbix Config Save: {config.ToJsonNullIgnore()}");
                if(config.Id.IsNotNull() && config.Id > 0)
                {
                    opStatus.Message = $"Edit Zaabix Connector for id : {config.Id}";
                    var existingConfig = DataContext.ZabbixConfigurations.FirstOrDefault(i => i.Id == config.Id);
                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException($"Cannot Found Existing Config id: {config.Id}",new NullReferenceException($"No Existing Config"));
                    }
                    if(existingConfig.MysqlPassword != config.MysqlPassword)
                    {
                        config.MysqlPassword = config.MysqlPassword.Encrypt();
                    }
                    lock (CacheLockObject)
                    {
                        DataContext.Entry(existingConfig).State = EntityState.Detached;
                        DataContext.ZabbixConfigurations.Attach(config);
                        DataContext.Entry(config).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                        cacheMemory.GetOrUpdateRuntimeData(() => DataContext.ZabbixConfigurations.ToList(), _zabbixAllMemoryId);
                    }

                    opStatus.Data = UpdateAllConfigurationInMemory(config, fromDb: true, resetError: true);

                    if (opStatus.RecordsAffected > 0)
                    {
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No Affect record after Update.";
                    Logger.Warn($"SaveZabbixConnectorConfig: NO Affect record After update?\n {config.ToJsonNullIgnore()}");
                    return opStatus;
                }
                config.MysqlPassword = config.MysqlPassword.Encrypt();
                lock (CacheLockObject)
                {
                    DataContext.ZabbixConfigurations.Add(config);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    cacheMemory.GetOrUpdateRuntimeData(() => DataContext.ZabbixConfigurations.ToList(), _zabbixAllMemoryId);
                }
                opStatus.Data = UpdateAllConfigurationInMemory(config, fromDb: true, resetError: true);
                if(opStatus.RecordsAffected > 0)
                {
                    return opStatus;
                }
                opStatus.Status = false;
                opStatus.Message = "No Affect record after Update.";
                Logger.Warn($"SaveZabbixConnectorConfig: NO Affect record After update?\n {config.ToJsonNullIgnore()}");
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error($"SaveZabbixConnectorConfig: Error: {config.ToJsonNullIgnore()}");
                return OperationStatus.CreateFromException("Save Zabbix Error", exp);
            }
        }

        public List<ZabbixConnectorConfiguration> GetAllZabbixConnectorConfigurations()
        {
            try
            {
                if(DataContext.Database.Connection.State != ConnectionState.Open
                    && DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }
                var config = cacheMemory.GetOrSetRuntimeData(() => DataContext.ZabbixConfigurations.ToList(), _zabbixAllMemoryId);
                config.ForEach(x => UpdateAllConfigurationInMemory(x, true));

                return _allZabbixConfigurations.Select(s => s.Value).ToList();
            }
            catch (Exception ex)
            {
                Logger.Error($"GetAllZabbixConnectorConfigurations: Error {ex.Message}", ex);
                return _allZabbixConfigurations.Select(s => s.Value).ToList();
            }
        }

        public ZabbixConnectorConfiguration GetZabbixConnectorConfig(int configId)
        {
            try
            {
                var query = cacheMemory.GetOrSetRuntimeData(() => DataContext.ZabbixConfigurations.ToList(), _zabbixAllMemoryId)
                    .SingleOrDefault(q => q.Id == configId);
                return UpdateAllConfigurationInMemory(query, true);
            }
            catch (Exception ex)
            {
                Logger.Error($"Get Zabbix Config Error: Id = {configId}",ex);
                return null;
            }
            
        }

        public OperationStatus DeleteZabbixConfig(ZabbixConnectorConfiguration config)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                var dbConfig = DataContext.ZabbixConfigurations.FirstOrDefault(c => c.Id == config.Id);
                if (dbConfig.IsNull())
                {
                    return OperationStatus.CreateFromException($"Cannot Found Id: {config.Id}", new ArgumentNullException($"No Id:{config.Id}"));
                }
                lock (CacheLockObject)
                {
                    DataContext.ZabbixConfigurations.Remove(dbConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                }
                ZabbixConnectorConfiguration ignored;
                _allZabbixConfigurations.TryRemove(config.Id, out ignored);
                opStatus.Data = dbConfig;
                if(opStatus.RecordsAffected <= 0)
                {
                    opStatus.Status = false;
                    opStatus.Message = $"{config.Id} not deleted.";
                    Logger.Warn($"DeleteZabbixConfig Error: {opStatus.Message}");
                }
                return opStatus; 
            }
            catch (Exception ex)
            {
                Logger.Error($"DeleteZabbixConfig Error: {config.ToJsonNullIgnore()}",ex);
                return OperationStatus.CreateFromException($"Delete {config.Id} Error: {ex.Message}", ex);
            }
        }

        public OperationStatus DeleteZabbixConfig(int configId)
        {
            var deleteCOnfig = GetZabbixConnectorConfig(configId);
            if (deleteCOnfig.IsNull())
            {
                Logger.Warn($"DeleteZabbixConfig: Cannot found {configId}");
                return OperationStatus.CreateFromException($"Cannot get config:{configId}", new NullReferenceException($"No id with {configId}"));
            }
            return DeleteZabbixConfig(deleteCOnfig);
        }
    }
}