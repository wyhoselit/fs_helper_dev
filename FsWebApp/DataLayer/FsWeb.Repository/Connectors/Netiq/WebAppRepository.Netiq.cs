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

    #region

    #endregion

    public partial class WebAppRepository
    {
        //private readonly List<NetiqConnectorConfiguration> _allNetiqConnectorConfigurations =
        //    new List<NetiqConnectorConfiguration>();
        private readonly ConcurrentDictionary<int, NetiqConnectorConfiguration> _allNetiqConnectorConfigurations =
            new ConcurrentDictionary<int, NetiqConnectorConfiguration>();

        public string NetiqModule => "NETIQ";

        public NetiqConnectorConfiguration UpdateAllConfigurationInMemory(NetiqConnectorConfiguration config,
            bool fromDb = false, bool resetError = false)
        {
            try
            {
                //if (!_allNetiqConnectorConfigurations.Any())
                //{
                //    //empty all from db;
                //    var query = DbContext.NetiqConnectorConfigurations.ToList();
                //    if (query.IsNotNull())
                //    {
                //        _allNetiqConnectorConfigurations.AddRange(query);
                //    }
                //}
                //lock (_allNetiqConnectorConfigurations)
                //{
                //Logger.Debug($"UpdateAllConfigurationInMemory: Netiq fromDb : {fromDb}");

                //http://stackoverflow.com/questions/14729239/i-have-list-of-objects-how-update-only-single-item-using-linq-in-c-which-has-p
                NetiqConnectorConfiguration toUpdate;

                _allNetiqConnectorConfigurations.TryGetValue(config.Id, out toUpdate);
                //.SingleOrDefault(s => s.Id == config.Id);
                if (toUpdate == null)
                {
                    //Logger.Debug($"UpdateAllConfigurationInMemory: A{config.ToJson()}");
                    _allNetiqConnectorConfigurations.GetOrAdd(config.Id, config);
                }
                else
                {
                    //Logger.Debug($"UpdateAllConfigurationInMemory: Before update: {toUpdate.ToJson()}");
                    //Logger.Debug($"UpdateAllConfigurationInMemory: toupdate: {config.ToJson()}");
                    //modify
                    if (fromDb)
                    {
                        toUpdate.NetiqDbDataSource = config.NetiqDbDataSource;
                        toUpdate.NetiqDbDatabase = config.NetiqDbDatabase;
                        toUpdate.NetiqDbIntegratedSerurity = config.NetiqDbIntegratedSerurity;
                        toUpdate.NetiqDbUsername = config.NetiqDbUsername;
                        toUpdate.NetiqDbPassword = config.NetiqDbPassword;
                        toUpdate.Active = config.Active;
                        toUpdate.CacheDatabaseMinute = config.CacheDatabaseMinute;
                        toUpdate.OutdateHours = config.OutdateHours;
                        toUpdate.CollectHealthState = config.CollectHealthState;
                        toUpdate.CollectPerformance = config.CollectPerformance;
                        toUpdate.CollectAlert = config.CollectAlert;
                        if (resetError)
                        {
                            toUpdate.LastUpdateTime = config.LastUpdateTime;
                            Logger.Debug("UpdateAllConfigurationInMemory: NetIQ - Reset Error.");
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
                //}
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllConfigurationInMemory: NetIQ Error", exp);
            }

            //Logger.Debug(
            //                 $"UpdateAllConfigurationInMemory: After update: {_allNetiqConnectorConfigurations.SingleOrDefault(s => s.Id == config.Id).ToJson()}");

            return _allNetiqConnectorConfigurations[config.Id] ?? new NetiqConnectorConfiguration();
            //.SingleOrDefault(s => s.Id == config.Id) ?? new NetiqConnectorConfiguration();
        }

        public OperationStatus SaveNetiqConnectorConfig(NetiqConnectorConfiguration saveConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveNetiqConnectorConfig: Waiting Read{ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    Logger.Debug($"SaveNetiqConnectorConfig: Netiq Config Save: {saveConfig.ToJsonNullIgnore()}");
                    if (saveConfig.Id.IsNotNull() && saveConfig.Id > 0)
                    {
                        opStatus.Message = "Edit Netiq Connector for id: " + saveConfig.Id;
                        var existingConfig =
                            DataContext.NetiqConnectorConfigurations.FirstOrDefault(i => i.Id == saveConfig.Id);
                        if (existingConfig.IsNull())
                        {
                            return OperationStatus.CreateFromException(
                                "Not Found Existing Config id: ".Add(saveConfig.Id),
                                new NullReferenceException("No Existing Config"));
                        }
                        if (existingConfig.NetiqDbPassword != saveConfig.NetiqDbPassword)
                        {
                            //password changed and not encrypted.
                            saveConfig.NetiqDbPassword = saveConfig.NetiqDbPassword.Encrypt();
                        }
                        //lock (CacheLockObject)
                        //{
                        DataContext.Entry(existingConfig).State = EntityState.Detached;
                        DataContext.NetiqConnectorConfigurations.Attach(saveConfig);
                        DataContext.Entry(saveConfig).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                        _cacheData.GetOrUpdateRuntimeData(() => DataContext.NetiqConnectorConfigurations.ToList(),
                            "AllNetiqConnectorConfig");
                        //}

                        opStatus.Data = UpdateAllConfigurationInMemory(saveConfig, true, true);

                        if (opStatus.RecordsAffected > 0)
                        {
                            return opStatus;
                        }

                        opStatus.Status = false;
                        opStatus.Message = "No more Rule Affected on update";
                        return opStatus;
                    }
                    //is new password need encrypt.
                    saveConfig.NetiqDbPassword = saveConfig.NetiqDbPassword.Encrypt();
                    //lock (CacheLockObject)
                    //{
                    DataContext.NetiqConnectorConfigurations.Add(saveConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    _cacheData.GetOrUpdateRuntimeData(() => DataContext.NetiqConnectorConfigurations.ToList(),
                        "AllNetiqConnectorConfig");
                    //}

                    opStatus.Data = UpdateAllConfigurationInMemory(saveConfig, true, true);
                    if (opStatus.RecordsAffected > 0)
                    {
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No Affect record after Add";
                    return opStatus;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"SaveNetiqConnectorConfig: Error: {saveConfig.ToJsonNullIgnore()}", ex);
                return OperationStatus.CreateFromException("Save Netiq Error.", ex);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Error($"SaveNetiqConnectorConfig: Sleep 10");
                Thread.Sleep(10);
                return SaveNetiqConnectorConfig(saveConfig);
            }
            return opStatus;
        }

        public List<NetiqConnectorConfiguration> GetAllNetiqConnectorConfigurations()
        {
            try
            {
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    Logger.Debug(
                        $"GetAllNetiqConnectorConfigurations: Return Memory data WaitingReadCount={ReaderWriterLock.WaitingReadCount}");
                    return _allNetiqConnectorConfigurations.Select(s => s.Value).ToList();
                }
                ReaderWriterLock.EnterReadLock();
                //if (DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                //{
                //todo: property change.
                //var query =
                //    cacheMemory.GetOrSetRuntimeData(() =>
                //    {
                if (DataContext.Database.Connection.State != ConnectionState.Open
                    && DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }
                //var config = ;

                //SaveDbChanges(false);
                //return data;
                //},
                //    "AllNetiqConnectorConfig");
                foreach (var c in DataContext.NetiqConnectorConfigurations)
                {
                    UpdateAllConfigurationInMemory(c, true);
                }

                //}


                //_allNetiqConnectorConfigurations = query.ToList();
                return _allNetiqConnectorConfigurations.Select(s => s.Value).ToList();
            }
            catch (Exception ex)
            {
                //todo known bugs: 
                //The underlying provider failed on Open.

                //System.Data.Entity.Core.EntityException: The underlying provider failed on Open. --->System.InvalidOperationException: Connection was closed, statement was terminated
                //  at System.Data.SQLite.SQLiteDataReader.CheckClosed()
                Logger.Error($"GetAllNetiqConnectorConfigurations Error: {ex.Message}", ex);
                return _allNetiqConnectorConfigurations.Select(s => s.Value).ToList();
            }
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public List<NetiqConnectorConfiguration> GetAllNetiqConnectorConfigurationsInMemory()
        {
            if (_allNetiqConnectorConfigurations.Any())
            {
                _allZabbixConfigurations.Select(s => s.Value).ToList();
            }
            return GetAllNetiqConnectorConfigurations();
        }

        public NetiqConnectorConfiguration GetNetiqConfigurationConfig(int configId)
        {
            try
            {
                //https://lostechies.com/jimmybogard/2014/05/07/projecting-computed-properties-with-linq-and-automapper/
                var query = GetAllNetiqConnectorConfigurations()
                    .SingleOrDefault(q => q.Id == configId);
                return UpdateAllConfigurationInMemory(query, true);
            }
            catch (Exception ex)
            {
                Logger.Error("Get Netiq Config Error: Id = ".Add(configId, ex.Message));
                return null;
            }
        }

        public OperationStatus DeleteNetiqConfig(NetiqConnectorConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"DeleteNetiqConfig: Waiting Read{ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    var existingConfig = DataContext.NetiqConnectorConfigurations.FirstOrDefault(c => c.Id == config.Id);
                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException(
                            "Not Found Id: " + config.Id,
                            new NullReferenceException());
                    }
                    //lock (CacheLockObject)
                    //{
                    DataContext.NetiqConnectorConfigurations.Remove(existingConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    //}
                    NetiqConnectorConfiguration ignored;
                    _allNetiqConnectorConfigurations.TryRemove(config.Id, out ignored);
                    //lock (_allNetiqConnectorConfigurations)
                    //{
                    //    var itemRemove = _allNetiqConnectorConfigurations.SingleOrDefault(s => s.Id == config.Id);
                    //    if (itemRemove.IsNotNull())
                    //    {
                    //        _allNetiqConnectorConfigurations.Remove(itemRemove);
                    //    }
                    //}
                    opStatus.Data = existingConfig;
                    if (opStatus.RecordsAffected <= 0)
                    {
                        opStatus.Status = false;
                        opStatus.Message = "No Data Deleted.";
                    }
                    return opStatus;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("DeleteNetiqConfig Error. ".Add(config.ToJsonNullIgnore()), ex);
                return OperationStatus.CreateFromException("Delete Netiq Error.".Add(ex.Message), ex);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"DeleteNetiqConfig: Sleep 10");
                Thread.Sleep(10);
                return DeleteNetiqConfig(config);
            }
            return opStatus;
        }

        public OperationStatus DeleteNetiqConfig(int configId)
        {
            var deleteConfig = GetNetiqConfigurationConfig(configId);
            if (deleteConfig.IsNull())
            {
                return OperationStatus.CreateFromException(
                    "Cannot Get config for id: " + configId,
                    new NullReferenceException("Cannot Get Config for id: " + configId));
            }
            return DeleteNetiqConfig(deleteConfig);
        }

        public NetiqConnectorConfiguration GetConfigurationInMemory(NetiqConnectorConfiguration config)
        {
            NetiqConnectorConfiguration memConfig;

            _allNetiqConnectorConfigurations.TryGetValue(config.Id, out memConfig);

            return memConfig
                   ?? config;
        }
    }
}