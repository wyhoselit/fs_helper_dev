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
using FsWeb.Models.ViewModels;
using FsWeb.Repository.Nagios.Helpers;
using FSHelper.Nagios.Repository;

namespace FsWeb.Repository
{

    #region

    #endregion

    public partial class WebAppRepository
    {
        //private readonly List<NagiosConnectorConfiguration> _allNagiosConnectorConfigurations = new List<NagiosConnectorConfiguration>();
        private readonly ConcurrentDictionary<int, NagiosConnectorConfiguration> _allNagiosConnectorConfigurations =
            new ConcurrentDictionary<int, NagiosConnectorConfiguration>();

        public string NagiosModule => "NAGIOS";

        public NagiosConnectorConfiguration UpdateAllConfigurationInMemory(NagiosConnectorConfiguration config,
            bool fromDb = false, bool resetError = false)
        {
            try
            {
                //lock (_allNagiosConnectorConfigurations)
                //{
                NagiosConnectorConfiguration toUpdate = new NagiosConnectorConfigView();

                _allNagiosConnectorConfigurations.TryGetValue(config.Id, out toUpdate);

                //.SingleOrDefault(s => s.Id == config.Id);
                if (toUpdate == null)
                {
                    _allNagiosConnectorConfigurations.GetOrAdd(config.Id, config);
                }
                else
                {
                    if (fromDb)
                    {
                        toUpdate.MysqlServer = config.MysqlServer;
                        toUpdate.MysqlPort = config.MysqlPort;
                        toUpdate.MysqlDatabase = config.MysqlDatabase;
                        toUpdate.MysqlPassword = config.MysqlPassword;
                        toUpdate.Active = config.Active;
                        toUpdate.CacheDatabaseMinute = config.CacheDatabaseMinute;
                        toUpdate.CollectHealthState = config.CollectHealthState;
                        toUpdate.CollectPerformance = config.CollectPerformance;
                        if (resetError)
                        {
                            toUpdate.LastUpdateTime = config.LastUpdateTime;
                            Logger.Debug("UpdateAllConfigurationInMemory: Nagios - Reset Error.");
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
                Logger.Error("UpdateAllConfigurationInMemory: Nagios Error", exp);
            }
            return _allNagiosConnectorConfigurations[config.Id]
                   ?? new NagiosConnectorConfiguration();
        }

        public OperationStatus SaveNagiosConfiguration(NagiosConnectorConfiguration saveConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();

                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveNagiosConfiguration: Waiting Read{ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    Logger.Debug($"SaveNagiosConfiguration Save {saveConfig.ToJsonNullIgnore()}");
                    if (saveConfig.Id.IsNotNull() && saveConfig.Id > 0)
                    {
                        opStatus.Message = "Edit Nagios Connector for id:" + saveConfig.Id;
                        //edit
                        var existingConfig = DataContext.NagiosConfigurations
                            .FirstOrDefault(c => c.Id == saveConfig.Id);

                        if (existingConfig == null)
                        {
                            return
                                OperationStatus.CreateFromException(
                                    "Not Found Existing Config for id: ".Add(saveConfig.Id),
                                    new NullReferenceException("No Existing Config."));
                        }

                        if (existingConfig.MysqlPassword != saveConfig.MysqlPassword)
                        {
                            //password changed.
                            saveConfig.MysqlPassword = saveConfig.MysqlPassword.Encrypt();
                        }
                        // change the original entity status to detached; otherwise, we get an error on attach
                        // as the entity is already in the dbSet

                        //lock (CacheLockObject)
                        //{
                        // set original entity state to detached
                        DataContext.Entry(existingConfig).State = EntityState.Detached;

                        // attach & save
                        DataContext.NagiosConfigurations.Attach(saveConfig);

                        // set the updated entity state to modified, so it gets updated.
                        DataContext.Entry(saveConfig).State = EntityState.Modified;

                        opStatus.RecordsAffected = DataContext.SaveChanges();
                        //}
                        opStatus.Data = UpdateAllConfigurationInMemory(saveConfig, true, true);
                        if (opStatus.RecordsAffected > 0)
                        {
                            return opStatus;
                        }
                        opStatus.Status = false;
                        opStatus.Message = "No More Rule Affected on update.";
                        return opStatus;
                    }
                    saveConfig.MysqlPassword = saveConfig.MysqlPassword.Encrypt();
                    //lock (CacheLockObject)
                    //{
                    DataContext.NagiosConfigurations.Add(saveConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    //}
                    if (opStatus.RecordsAffected > 0)
                    {
                        //reset error
                        saveConfig.NumberOfRetry = 0;
                        saveConfig.Message = "";
                        saveConfig.ExceptionMessage = "";
                        opStatus.Data = UpdateAllConfigurationInMemory(saveConfig, true, true);
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No Affected record after Add";
                    return opStatus;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"SaveNagiosConfiguration Error: {saveConfig.ToJsonNullIgnore()}", exp);
                //return new RepositoryActionResult<ExpenseGroup>(null, RepositoryActionStatus.Error, ex);
                return OperationStatus.CreateFromException("Save Nagios Connector Error. ", exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Error($"SaveNagiosConfiguration: Sleep 10");
                Thread.Sleep(10);
                return SaveNagiosConfiguration(saveConfig);
            }
            return opStatus;
        }

        public List<NagiosConnectorConfiguration> GetAllNagiosConfigs()
        {
            try
            {
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    Logger.Debug(
                        $"GetAllNagiosConfigs: Return Memory data WaitingReadCount={ReaderWriterLock.WaitingReadCount}");
                    return _allNagiosConnectorConfigurations.Select(s => s.Value).ToList();
                }

                ReaderWriterLock.EnterReadLock();
                if (DataContext.Database.Connection.State != ConnectionState.Open
                    && DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }
                //if (DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                //{
                var query = DataContext.NagiosConfigurations;
                query.ToList()
                    .ForEach(x =>
                    {
                        //update only db data.
                        UpdateAllConfigurationInMemory(x, true);
                    }
                    );
                //SaveDbChanges(false);
                //}
                return _allNagiosConnectorConfigurations.Select(s => s.Value).ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllNagiosConfigs Error: ", exp);
                return _allNagiosConnectorConfigurations.Select(s => s.Value).ToList();
            }
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public List<NagiosConnectorConfiguration> GetAllNagiosConfigsInMemory()
        {
            if (_allNagiosConnectorConfigurations.Any())
            {
                return _allNagiosConnectorConfigurations.Select(s => s.Value).ToList();
            }
            return GetAllNagiosConfigs();
        }

        public List<NagiosConnectorConfiguration> GetAllNagiosConfigsWithFilters()
        {
            try
            {
                var query = GetAllNagiosConfigs();

                return query.ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllRepositoryConfigWithFilters Error: ", exp);
                return new List<NagiosConnectorConfiguration>();
            }
        }

        public NagiosConnectorConfiguration GetNagiosConfig(int configId)
        {
            try
            {
                //var query = DataContext.NagiosConfigurations
                //    .Where(q => q.Id == configId)
                //    .ProjectTo<NagiosConnectorConfigView>(NagiosAutoMapperConfig.Config)
                //    .SingleOrDefault();
                //return query;
                var query = GetAllNagiosConfigs()
                    .SingleOrDefault(q => q.Id == configId);

                return UpdateAllConfigurationInMemory(query, true);
            }
            catch (Exception ex)
            {
                Logger.Error($"Get Nagios Config Error : Id={configId}, {ex.Message}", ex);
                return null;
            }
        }

        public OperationStatus DeleteNagiosConfig(int configId)
        {
            var deleteConfig = GetNagiosConfig(configId);
            if (deleteConfig.IsNull())
            {
                return OperationStatus.CreateFromException("Cannot Get config for id:" + configId,
                    new NullReferenceException("Get Config id not found: Id " + configId));
            }
            return DeleteNagiosConfig(deleteConfig);
        }

        public OperationStatus DeleteNagiosConfig(NagiosConnectorConfiguration nagiosView)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"DeleteNagiosConfig: Waiting Read{ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    var existingConfig = DataContext.NagiosConfigurations
                        .FirstOrDefault(i => i.Id == nagiosView.Id);

                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException(
                            "Not Found Id " + nagiosView.Id,
                            new NullReferenceException("Cannot found id" + nagiosView.Id));
                    }
                    //lock (CacheLockObject)
                    //{
                    DataContext.NagiosConfigurations.Remove(existingConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    //}
                    //lock (_allNagiosConnectorConfigurations)
                    //{
                    //var itemRemove = _allNagiosConnectorConfigurations.SingleOrDefault(s => s.Id == existingConfig.Id);
                    //if (itemRemove.IsNotNull())
                    //{
                    NagiosConnectorConfiguration ignored;
                    _allNagiosConnectorConfigurations.TryRemove(existingConfig.Id, out ignored);
                    //}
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
            catch (Exception exp)
            {
                Logger.Error($"DeleteNagiosConfig Error: {nagiosView.ToJsonNullIgnore()}", exp);
                return OperationStatus.CreateFromException("Delete Nagios Error. ".Add(exp.Message), exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"DeleteNetiqConfig: Sleep 10");
                Thread.Sleep(10);
                DeleteNagiosConfig(nagiosView);
            }
            return opStatus;
        }

        public OperationStatus GetNagiosConfigConnectionState(NagiosConnectorConfiguration config)
        {
            var repo = new NagiosRepository(config.ToNagiosConfiguration());
            var result = repo.DbConnectionStatus;
            repo.Dispose();
            return result;
        }

        public OperationStatus GetNagiosConfigConnectionState(int configId)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                if (configId.IsNull() || configId < 1)
                {
                    opStatus.Status = false;
                    opStatus.Message = "Invalid Config Id: " + configId;
                    return opStatus;
                }
                var config = GetAllNagiosConfigs().SingleOrDefault(s => s.Id == configId);

                if (config.IsNull())
                {
                    return OperationStatus.CreateFromException("Cannot get Data for id:" + configId,
                        new NullReferenceException("Cannot found data in db."));
                }
                var configStatus =
                    GetConfigurationInMemory(new NagiosConnectorConfiguration
                    {
                        Id = config.Id
                    });

                using (var repo = new NagiosRepository(config.ToNagiosConfiguration()))
                {
                    var dbStatus = repo.GetDatabaseStatus;
                    if (!dbStatus.Status)
                    {
                        dbStatus = repo.DbConnectionStatus;
                        //Opera auto Fill Problem.
                        configStatus.CanConnect = dbStatus.Status;

                        if (!dbStatus.Status)
                        {
                            configStatus.NumberOfRetry += 1;
                        }
                    }
                    else
                    {
                        configStatus.CanConnect = true;
                        configStatus.NumberOfRetry = 0;
                        var data = (dynamic) dbStatus.Data;

                        configStatus.NumberOfStatus = data.StatusCount;
                        configStatus.NumberOfPerformance = data.PerformanceCount;
                    }
                    repo.Dispose();
                    UpdateAllConfigurationInMemory(configStatus, true);
                    return dbStatus;
                }
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("GetNagiosConfigConnectionState: Error. ", exp);
            }
        }

        public NagiosConnectorConfiguration GetConfigurationInMemory(NagiosConnectorConfiguration config)
        {
            NagiosConnectorConfiguration memConfig;
            _allNagiosConnectorConfigurations.TryGetValue(config.Id, out memConfig);
            return memConfig
                   ?? config;
        }
    }
}