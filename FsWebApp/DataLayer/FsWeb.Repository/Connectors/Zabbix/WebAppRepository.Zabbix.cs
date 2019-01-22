using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading;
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
        public string ZabbixModule => "ZABBIX";

        public ZabbixConnectorConfiguration UpdateAllConfigurationInMemory(ZabbixConnectorConfiguration config,
            bool fromDb = false,
            bool resetError = false)
        {
            try
            {
                ZabbixConnectorConfiguration toUpdate;
                _allZabbixConfigurations.TryGetValue(config.Id, out toUpdate);
                if (toUpdate == null)
                {
                    //Logger.Debug($"UpdateAllConfigurationInMemory: {_allZabbixConfigurations.ToJson()}");
                    //Logger.Warn("UpdateAllConfigurationInMemory: toUpdate null?");
                    _allZabbixConfigurations.GetOrAdd(config.Id, config);
                }
                else
                {
                    //Logger.Debug($"UpdateAllConfigurationInMemory: toUpdate={toUpdate.ToJson()}");

                    if (fromDb)
                    {
                        toUpdate.MysqlServer = config.MysqlServer;
                        toUpdate.MysqlPort = config.MysqlPort;
                        toUpdate.MysqlDatabase = config.MysqlDatabase;
                        toUpdate.MysqlUsername = config.MysqlUsername;
                        toUpdate.MysqlPassword = config.MysqlPassword;
                        toUpdate.CacheDatabaseMinute = config.CacheDatabaseMinute;
                        toUpdate.Active = config.Active;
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
                Logger.Error("UpdateAllConfigurationInMemory: Zabbix Error", exp);
            }

            return _allZabbixConfigurations[config.Id] ?? new ZabbixConnectorConfiguration();
        }

        public OperationStatus SaveZabbixConnectorConfig(ZabbixConnectorConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveZabbixConnectorConfig: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    Logger.Debug($"SaveZabbixConnectorConfig Save: {config.ToJsonNullIgnore()}");
                    if (config.Id.IsNotNull() && config.Id > 0)
                    {
                        opStatus.Message = $"Edit Zabbix Connector for id : {config.Id}";
                        var existingConfig = DataContext.ZabbixConfigurations.FirstOrDefault(i => i.Id == config.Id);
                        if (existingConfig.IsNull())
                        {
                            return OperationStatus.CreateFromException($"Cannot Found Existing Config id: {config.Id}",
                                new NullReferenceException($"No Existing Config"));
                        }
                        if (existingConfig.MysqlPassword != config.MysqlPassword)
                        {
                            config.MysqlPassword = config.MysqlPassword.Encrypt();
                        }
                        //lock (CacheLockObject)
                        //{
                        DataContext.Entry(existingConfig).State = EntityState.Detached;
                        DataContext.ZabbixConfigurations.Attach(config);
                        DataContext.Entry(config).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                        _cacheData.GetOrUpdateRuntimeData(() => DataContext.ZabbixConfigurations.ToList(),
                            _zabbixAllMemoryId);
                        //}

                        opStatus.Data = UpdateAllConfigurationInMemory(config, true, true);

                        if (opStatus.RecordsAffected > 0)
                        {
                            Logger.Debug(
                                $"SaveZabbixConnectorConfig: {config.ToJsonNullIgnore()} vs {opStatus.Data.ToJsonNullIgnore()}");
                            return opStatus;
                        }
                        opStatus.Status = false;
                        opStatus.Message = "No Affect record after Update.";
                        Logger.Warn(
                            $"SaveZabbixConnectorConfig: NO Affect record After update?\n {config.ToJsonNullIgnore()}");
                        return opStatus;
                    }
                    config.MysqlPassword = config.MysqlPassword.Encrypt();
                    //lock (CacheLockObject)
                    //{
                    DataContext.ZabbixConfigurations.Add(config);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    _cacheData.GetOrUpdateRuntimeData(() => DataContext.ZabbixConfigurations.ToList(),
                        _zabbixAllMemoryId);
                    //}
                    opStatus.Data = UpdateAllConfigurationInMemory(config, true, true);
                    if (opStatus.RecordsAffected > 0)
                    {
                        Logger.Debug(
                            $"SaveZabbixConnectorConfig: {config.ToJsonNullIgnore()} vs {opStatus.Data.ToJsonNullIgnore()}");
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No Affect record after Update.";
                    Logger.Warn(
                        $"SaveZabbixConnectorConfig: NO Affect record After update?\n {config.ToJsonNullIgnore()}");
                    return opStatus;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"SaveZabbixConnectorConfig: Error: {config.ToJsonNullIgnore()}");
                return OperationStatus.CreateFromException("Save Zabbix Error", exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"SaveZabbixConnectorConfig: Sleep 10");
                Thread.Sleep(10);
                return SaveZabbixConnectorConfig(config);
            }
            return opStatus;
        }

        public List<ZabbixConnectorConfiguration> GetAllZabbixConnectorConfigurations()
        {
            try
            {
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    Logger.Debug(
                        $"GetAllZabbixConnectorConfigurations: Return Memory data WaitingReadCount={ReaderWriterLock.WaitingReadCount}");
                    return _allZabbixConfigurations.Select(s => s.Value).ToList();
                }
                ReaderWriterLock.EnterReadLock();
                //var config = cacheMemory.GetOrSetRuntimeData(() =>
                //{
                if (DataContext.Database.Connection.State != ConnectionState.Open
                    && DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }
                foreach (var c in DataContext.ZabbixConfigurations)
                {
                    UpdateAllConfigurationInMemory(c, true);
                }

                //var config= DataContext.ZabbixConfigurations.ToList();
                //    //SaveDbChanges(false);
                //    //return data;
                ////}, _zabbixAllMemoryId);
                //config.ForEach(x => UpdateAllConfigurationInMemory(x, true));

                return _allZabbixConfigurations.Select(s => s.Value).ToList();
            }
            catch (Exception ex)
            {
                Logger.Error($"GetAllZabbixConnectorConfigurations: Error {ex.Message}", ex);
                return _allZabbixConfigurations.Select(s => s.Value).ToList();
            }
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public List<ZabbixConnectorConfiguration> GetAllZabbixConnectorConfigurationsInMemory()
        {
            if (_allZabbixConfigurations.Any())
            {
                return _allZabbixConfigurations.Select(s => s.Value).ToList();
            }
            return GetAllZabbixConnectorConfigurations();
        }

        public ZabbixConnectorConfiguration GetZabbixConnectorConfig(int configId)
        {
            try
            {
                var query = GetAllZabbixConnectorConfigurations()
                    .SingleOrDefault(q => q.Id == configId);
                return UpdateAllConfigurationInMemory(query, true);
            }
            catch (Exception ex)
            {
                Logger.Error($"Get Zabbix Config Error: Id = {configId}", ex);
                return null;
            }
        }

        public OperationStatus DeleteZabbixConfig(ZabbixConnectorConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"DeleteZabbixConfig: waiting Read {ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    var dbConfig = DataContext.ZabbixConfigurations.FirstOrDefault(c => c.Id == config.Id);
                    if (dbConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException($"Cannot Found Id: {config.Id}",
                            new ArgumentNullException($"No Id:{config.Id}"));
                    }
                    //lock (CacheLockObject)
                    //{
                    DataContext.ZabbixConfigurations.Remove(dbConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    //}
                    ZabbixConnectorConfiguration ignored;
                    _allZabbixConfigurations.TryRemove(config.Id, out ignored);
                    opStatus.Data = dbConfig;
                    if (opStatus.RecordsAffected <= 0)
                    {
                        opStatus.Status = false;
                        opStatus.Message = $"{config.Id} not deleted.";
                        Logger.Warn($"DeleteZabbixConfig Error: {opStatus.Message}");
                    }
                    return opStatus;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"DeleteZabbixConfig Error: {config.ToJsonNullIgnore()}", ex);
                return OperationStatus.CreateFromException($"Delete {config.Id} Error: {ex.Message}", ex);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"DeleteZabbixConfig: Sleep 10");
                Thread.Sleep(10);
                return DeleteZabbixConfig(config);
            }
            return opStatus;
        }

        public OperationStatus DeleteZabbixConfig(int configId)
        {
            var deleteCOnfig = GetZabbixConnectorConfig(configId);
            if (deleteCOnfig.IsNull())
            {
                Logger.Warn($"DeleteZabbixConfig: Cannot found {configId}");
                return OperationStatus.CreateFromException($"Cannot get config:{configId}",
                    new NullReferenceException($"No id with {configId}"));
            }
            return DeleteZabbixConfig(deleteCOnfig);
        }
    }
}