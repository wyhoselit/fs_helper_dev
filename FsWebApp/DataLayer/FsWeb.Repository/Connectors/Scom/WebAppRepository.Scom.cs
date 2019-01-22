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
        //private List<ScomConnectorConfiguration> _allScomConnectorConfigurations = new List<ScomConnectorConfiguration>();
        private readonly ConcurrentDictionary<int, ScomConnectorConfiguration> _allScomConnectorConfigurations =
            new ConcurrentDictionary<int, ScomConnectorConfiguration>();

        public string ScomModule => "SCOM";

        public ScomConnectorConfiguration UpdateAllConfigurationInMemory(ScomConnectorConfiguration config,
            bool fromDb = false, bool resetError = false)
        {
            try
            {
                //lock (_allScomConnectorConfigurations)
                //{
                ScomConnectorConfiguration toUpdate;
                _allScomConnectorConfigurations.TryGetValue(config.Id, out toUpdate);
                if (toUpdate == null)
                {
                    _allScomConnectorConfigurations.GetOrAdd(config.Id, config);
                }
                else
                {
                    if (fromDb)
                    {
                        toUpdate.ScomDbDataSource = config.ScomDbDataSource;
                        toUpdate.ScomDbIntegratedSerurity = config.ScomDbIntegratedSerurity;
                        toUpdate.ScomDbDatabase = config.ScomDbDatabase;
                        toUpdate.ScomDbUsername = config.ScomDbUsername;
                        toUpdate.ScomDbPassword = config.ScomDbPassword;
                        toUpdate.ScomWebUrl = config.ScomWebUrl;
                        toUpdate.CacheDatabaseMinute = config.CacheDatabaseMinute;
                        toUpdate.CacheFolder = config.CacheFolder;
                        toUpdate.Active = config.Active;
                        toUpdate.CollectHealthState = config.CollectHealthState;
                        toUpdate.CollectPerformance = config.CollectPerformance;
                        toUpdate.CollectAlert = config.CollectAlert;

                        if (resetError)
                        {
                            toUpdate.LastUpdateTime = config.LastUpdateTime;
                            Logger.Debug("UpdateAllConfigurationInMemory: Scom - Reset Error.");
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
                Logger.Error("UpdateAllConfigurationInMemory: SCOM Error", exp);
            }
            return _allScomConnectorConfigurations[config.Id] ?? new ScomConnectorConfiguration();
        }

        public OperationStatus SaveScomConnectorConfig(ScomConnectorConfiguration saveConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveScomConnectorConfig: Waiting Read{ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    Logger.Debug($"SaveScomConnectorConfig: {saveConfig.ToJsonNullIgnore()} ");

                    if (saveConfig.Id.IsNotNull() && saveConfig.Id > 0)
                    {
                        opStatus.Message = "Edit Scom Connector for id: " + saveConfig.Id;
                        var existingConfig =
                            DataContext.ScomConnectorConfigurations.FirstOrDefault(i => i.Id == saveConfig.Id);

                        if (existingConfig.IsNull())
                        {
                            return OperationStatus.CreateFromException(
                                "Not Found Existing Config id: ".Add(saveConfig.Id),
                                new NullReferenceException("No Existing Config"));
                        }
                        if (existingConfig.ScomDbPassword != saveConfig.ScomDbPassword)
                        {
                            //password changed and not encrypted.
                            saveConfig.ScomDbPassword = saveConfig.ScomDbPassword.Encrypt();
                        }
                        //lock (CacheLockObject)
                        //{
                        DataContext.Entry(existingConfig).State = EntityState.Detached;
                        DataContext.ScomConnectorConfigurations.Attach(saveConfig);
                        DataContext.Entry(saveConfig).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                        _cacheData.GetOrUpdateRuntimeData(() => DataContext.ScomConnectorConfigurations.ToList(),
                            "AllScomConnectorConfig");
                        //}
                        opStatus.Data = UpdateAllConfigurationInMemory(saveConfig, true, true);


                        if (opStatus.RecordsAffected > 0)
                        {
                            return opStatus;
                        }

                        opStatus.Status = false;
                        opStatus.Message = "No Affect record after Update.";
                        return opStatus;
                    }
                    //is new password need encrypt.
                    saveConfig.ScomDbPassword = saveConfig.ScomDbPassword.Encrypt();
                    //lock (CacheLockObject)
                    //{
                    DataContext.ScomConnectorConfigurations.Add(saveConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    _cacheData.GetOrUpdateRuntimeData(() => DataContext.ScomConnectorConfigurations.ToList(),
                        "AllScomConnectorConfig");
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
                Logger.Error($"SaveScomConnectorConfig Error: {saveConfig.ToJsonNullIgnore()}");
                return OperationStatus.CreateFromException("Save Scom Error.", ex);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }

            if (isbreaked)
            {
                Logger.Error($"SaveScomConnectorConfig: Sleep 10");
                Thread.Sleep(10);
                return SaveScomConnectorConfig(saveConfig);
            }
            return opStatus;
        }

        public List<ScomConnectorConfiguration> GetAllScomConnectorConfigurationsInMemory()
        {
            if (_allScomConnectorConfigurations.Any())
            {
                return _allScomConnectorConfigurations.Select(s => s.Value).ToList();
            }
            return GetAllScomConnectorConfigurations();
        }

        public List<ScomConnectorConfiguration> GetAllScomConnectorConfigurations()
        {
            try
            {
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    Logger.Debug(
                        $"GetAllScomConnectorConfigurations: Return Memory data WaitingReadCount={ReaderWriterLock.WaitingReadCount}");
                    return _allScomConnectorConfigurations.Select(s => s.Value).ToList();
                }
                ReaderWriterLock.EnterReadLock();
                //if (DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                //{
                //todo: property change.

                //var config =  cacheMemory.GetOrSetRuntimeData(() =>
                //{
                if (DataContext.Database.Connection.State != ConnectionState.Open
                    && DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }
                Logger.Debug($"GetAllScomConnectorConfigurations: WaitingRead{ReaderWriterLock.WaitingReadCount}");
                foreach (var c in DataContext.ScomConnectorConfigurations)
                {
                    UpdateAllConfigurationInMemory(c, true);
                }

                return _allScomConnectorConfigurations.Select(s => s.Value).ToList();
            }
            catch (Exception ex)
            {
                // Unexpected connection state. When using a wrapping provider ensure that the StateChange event is implemented on the wrapped DbConnection.

                //             System.InvalidOperationException: Unexpected connection state.When using a wrapping provider ensure that the StateChange event is implemented on the wrapped DbConnection.
                //於 System.Data.Entity.Core.Objects.ObjectContext.EnsureContextIsEnlistedInCurrentTransaction [T](Transaction currentTransaction, Func`1 openConnection, T defaultValue)

                Logger.Error("GetAllScomConnectorConfig Error: ", ex);
                return _allScomConnectorConfigurations.Select(s => s.Value).ToList();
            }
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public ScomConnectorConfiguration GetScomConnectorConfig(int configId)
        {
            try
            {
                //https://lostechies.com/jimmybogard/2014/05/07/projecting-computed-properties-with-linq-and-automapper/
                var query = GetAllScomConnectorConfigurations()
                    .SingleOrDefault(q => q.Id == configId);
                return UpdateAllConfigurationInMemory(query, true);
            }
            catch (Exception ex)
            {
                Logger.Error("Get Scom Config Error: Id = ".Add(configId, ex.Message));
                return null;
            }
        }

        public OperationStatus DeleteScomConfig(ScomConnectorConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"DeleteScomConfig: Waiting Read{ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    var existingConfig = DataContext.ScomConnectorConfigurations.FirstOrDefault(c => c.Id == config.Id);
                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException(
                            "Not Found Id: " + config.Id,
                            new NullReferenceException());
                    }
                    //lock (CacheLockObject)
                    //{
                    DataContext.ScomConnectorConfigurations.Remove(existingConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    //}
                    ScomConnectorConfiguration ignored;
                    _allScomConnectorConfigurations.TryRemove(config.Id, out ignored);
                    //lock (_allScomConnectorConfigurations)
                    //{
                    //    var itemRemove = _allScomConnectorConfigurations.SingleOrDefault(s => s.Id == config.Id);
                    //    if (itemRemove.IsNotNull())
                    //    {
                    //        _allScomConnectorConfigurations.Remove(itemRemove);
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
                Logger.Error($"DeleteScomConfig: Error. {config.ToJsonNullIgnore()}", ex);
                return OperationStatus.CreateFromException("Delete Scom Error.".Add(ex.Message), ex);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"DeleteScomConfig: Sleep 10");
                Thread.Sleep(10);
                return DeleteScomConfig(config);
            }
            return opStatus;
        }

        public OperationStatus DeleteScomConfig(int configId)
        {
            var deleteConfig = GetScomConnectorConfig(configId);
            if (deleteConfig.IsNull())
            {
                return OperationStatus.CreateFromException(
                    "Cannot Get config for id: " + configId,
                    new NullReferenceException("Cannot Get Config for id: " + configId));
            }
            return DeleteScomConfig(deleteConfig);
        }

        public ScomConnectorConfiguration GetConfigurationInMemory(ScomConnectorConfiguration config)
        {
            ScomConnectorConfiguration memConfig;
            _allScomConnectorConfigurations.TryGetValue(config.Id, out memConfig);
            return memConfig
                   ?? config;
        }
    }
}