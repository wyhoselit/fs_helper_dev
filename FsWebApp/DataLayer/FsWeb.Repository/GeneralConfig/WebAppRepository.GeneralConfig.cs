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
        private readonly ConcurrentDictionary<int, GeneralConnectorConfiguation> _allGeneralConnectorConfiguations =
            new ConcurrentDictionary<int, GeneralConnectorConfiguation>();

        public GeneralConnectorConfiguation UpdateAllConfigurationInMemory(GeneralConnectorConfiguation config,
            bool fromDb = false,
            bool resetError = false)
        {
            try
            {
                //Logger.Debug($"UpdateAllConfigurationInMemory General: {config.ToJsonNullIgnore()}");

                //_allGeneralConnectorConfiguations[config.Id] = config;
                GeneralConnectorConfiguation toUpdate;
                _allGeneralConnectorConfiguations.TryGetValue(config.Id, out toUpdate);
                if (toUpdate == null)
                {
                    //_allGeneralConnectorConfiguations.GetOrAdd(config.Id, config);
                    _allGeneralConnectorConfiguations[config.Id] = config;
                }
                else
                {
                    if (fromDb)
                    {
                        toUpdate.Config = config.Config;
                        toUpdate.Active = config.Active;
                        toUpdate.CacheDataMinute = config.CacheDataMinute;
                        toUpdate.CollectHealthState = config.CollectHealthState;
                        toUpdate.CollectPerformance = config.CollectPerformance;
                        if (resetError)
                        {
                            toUpdate.LastUpdateTime = config.LastUpdateTime;
                            Logger.Debug("UpdateAllConfigurationInMemory: General - Reset Error.");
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
                Logger.Error("UpdateAllConfigurationInMemory: GeneralConfig Error", exp);
            }
            return _allGeneralConnectorConfiguations[config.Id] ?? new GeneralConnectorConfiguation();
        }

        public OperationStatus SaveGeneralConnectorConfig(GeneralConnectorConfiguation config)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveGeneralConnectorConfig: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    Logger.Debug($"SaveGeneralConnectorConfig Save: {config.ToJsonNullIgnore()}");
                    if (config.Id.IsNotNull() && config.Id > 0)
                    {
                        //update
                        opStatus.Message = $"Edit General Connector for id : {config.Id}";
                        var existingConfig =
                            DataContext.GeneralConnectorConfiguations
                                .FirstOrDefault(
                                    i => i.Id == config.Id
                                         && i.Type == config.Type);
                        if (existingConfig.IsNull())
                        {
                            return
                                OperationStatus.CreateFromException(
                                    $"Cannot Found Existing Config id: {config.Id} with type: {config.Type}",
                                    new NullReferenceException($"No Existing Config"));
                        }
                        DataContext.Entry(existingConfig).State = EntityState.Detached;
                        DataContext.GeneralConnectorConfiguations.Attach(config);
                        DataContext.Entry(config).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                        opStatus.Data = UpdateAllConfigurationInMemory(config, true, true);

                        opStatus.Data = config;
                        if (opStatus.RecordsAffected > 0)
                        {
                            Logger.Debug(
                                $"SaveGeneralConnectorConfig: {config.ToJsonNullIgnore()} vs {opStatus.Data.ToJsonNullIgnore()}");
                            return opStatus;
                        }
                        opStatus.Status = false;
                        opStatus.Message = "No Affect recored after update.";
                        Logger.Warn(
                            $"SaveGeneralConnectorConfig: NO Affect record After update?\n {config.ToJsonNullIgnore()}");
                    }
                    DataContext.GeneralConnectorConfiguations.Add(config);
                    opStatus.RecordsAffected = DataContext.SaveChanges();

                    opStatus.Data = UpdateAllConfigurationInMemory(config, true, true);
                    if (opStatus.RecordsAffected > 0)
                    {
                        Logger.Debug(
                            $"SaveGeneralConnectorConfig: {config.ToJsonNullIgnore()} vs {opStatus.Data.ToJsonNullIgnore()}");
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No Affect record after Update.";
                    Logger.Warn(
                        $"SaveGeneralConnectorConfig: NO Affect record After update?\n {config.ToJsonNullIgnore()}");
                    return opStatus;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"SaveGeneralConnectorConfig: Error: {config.ToJsonNullIgnore()}");
                return OperationStatus.CreateFromException("Save General Config Error", exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"SaveGeneralConnectorConfig: Sleep 10");
                Thread.Sleep(10);
                return SaveGeneralConnectorConfig(config);
            }
            return opStatus;
        }

        public List<GeneralConnectorConfiguation> GetAllGeneralConnectorConfiguations()
        {
            try
            {
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    Logger.Debug(
                        $"GetAllGeneralConnectorConfiguations: Return Memory data WaitingReadCount={ReaderWriterLock.WaitingReadCount}");
                    return _allGeneralConnectorConfiguations.Select(s => s.Value).ToList();
                }
                ReaderWriterLock.EnterReadLock();
                if (DataContext.Database.Connection.State != ConnectionState.Open &&
                    DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }
                foreach (var c in DataContext.GeneralConnectorConfiguations.ToList())
                {
                    UpdateAllConfigurationInMemory(c, true);
                }
                return _allGeneralConnectorConfiguations.Select(s => s.Value).ToList();
            }
            catch (Exception exp)
            {
                Logger.Error($"GetAllGeneralConnectorConfiguations: Error {exp.Message}", exp);
                return _allGeneralConnectorConfiguations.Select(s => s.Value).ToList();
            }
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public OperationStatus DeleteGeneralConfiguration(GeneralConnectorConfiguation config)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"DeleteGeneralConfiguration: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    var existingConfig =
                        DataContext.GeneralConnectorConfiguations.FirstOrDefault(
                            c => c.Id == config.Id && c.Type == config.Type);
                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException(
                            $"Not Found Id: {config.Id} with type: {config.Type}",
                            new NullReferenceException($"Id Not Found: {config.Id} with type: {config.Type}"));
                    }
                    DataContext.GeneralConnectorConfiguations.Remove(existingConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    //CleanCache();
                    GeneralConnectorConfiguation remove;
                    if (!_allGeneralConnectorConfiguations.TryRemove(config.Id, out remove))
                    {
                        //clear _allGene
                    }

                    opStatus.Data = DataContext.GeneralConnectorConfiguations
                        .Where(c => c.Type == config.Type);

                    if (opStatus.RecordsAffected <= 0)
                    {
                        opStatus.Status = false;
                        opStatus.Message = $"No Data Deleted. Id:{config.Id} with type: {config.Type}";
                    }
                    return opStatus;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"DeleteGeneralConfiguration Error: {config.ToJsonNullIgnore()} ", ex);
                return OperationStatus.CreateFromException("DeleteDcmsSetting Error.", ex);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"DeleteGeneralConfiguration: Sleep 10");
                Thread.Sleep(10);
                return DeleteGeneralConfiguration(config);
            }
            return opStatus;
        }
    }
}