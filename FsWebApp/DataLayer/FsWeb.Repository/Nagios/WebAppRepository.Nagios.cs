using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository.Nagios.Helpers;

namespace FsWeb.Repository
{

    #region

    #endregion

    public partial class WebAppRepository
    {
        private readonly List<NagiosConnectorConfiguration> _allNagiosConnectorConfigurations =
            new List<NagiosConnectorConfiguration>();

        public NagiosConnectorConfiguration UpdateAllConfigurationInMemory(NagiosConnectorConfiguration config)
        {
            try
            {
                //if(!_allNagiosConnectorConfigurations.Any())
                //{
                //    //empty
                //    var query = DbContext.NagiosConfigurations.ToList();
                //    if (query.IsNotNull())
                //    {
                //        _allNagiosConnectorConfigurations.AddRange(query);
                //    }
                //}
                if (_allNagiosConnectorConfigurations.Any(s => s.Id == config.Id))
                {
                    lock (_allNagiosConnectorConfigurations)
                    {
                        //modify
                        _allNagiosConnectorConfigurations.Where(w => w.Id == config.Id).
                            Select(s =>
                            {
                                s.CopyPropertiesFrom(config);
                                return s;
                            });
                    }
                }
                else
                {
                    lock (_allNagiosConnectorConfigurations)
                    {
                        _allNagiosConnectorConfigurations.Add(config);
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllConfiguration: Nagios Error", exp);
            }
            return _allNagiosConnectorConfigurations
                .SingleOrDefault(s => s.Id == config.Id)
                   ?? new NagiosConnectorConfiguration();
        }

        public OperationStatus SaveNagiosConfiguration(NagiosConnectorConfiguration saveConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                Logger.Debug("nagiosConfig Save:".Add(saveConfig.ToJsonNullIgnore()));
                if (saveConfig.Id.IsNotNull() && saveConfig.Id > 0)
                {
                    opStatus.Message = "Edit Nagios Connector for id:" + saveConfig.Id;
                    //edit
                    var existingConfig = DataContext.NagiosConfigurations
                        .FirstOrDefault(c => c.Id == saveConfig.Id);

                    if (existingConfig == null)
                    {
                        return
                            OperationStatus.CreateFromException("Not Found Existing Config for id: ".Add(saveConfig.Id),
                                new NullReferenceException("No Existing Config."));
                    }

                    if (existingConfig.MysqlPassword != saveConfig.MysqlPassword)
                    {
                        //password changed.
                        saveConfig.MysqlPassword = saveConfig.MysqlPassword.Encrypt();
                    }
                    // change the original entity status to detached; otherwise, we get an error on attach
                    // as the entity is already in the dbSet

                    lock (CacheLockObject)
                    {
                        // set original entity state to detached
                        DataContext.Entry(existingConfig).State = EntityState.Detached;

                        // attach & save
                        DataContext.NagiosConfigurations.Attach(saveConfig);

                        // set the updated entity state to modified, so it gets updated.
                        DataContext.Entry(saveConfig).State = EntityState.Modified;

                        opStatus.RecordsAffected = DataContext.SaveChanges();
                    }

                    opStatus.Data = UpdateAllConfigurationInMemory(saveConfig);
                    if (opStatus.RecordsAffected > 0)
                    {
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No More Rule Affected on update.";
                    return opStatus;
                }
                saveConfig.MysqlPassword = saveConfig.MysqlPassword.Encrypt();
                lock (CacheLockObject)
                {
                    DataContext.NagiosConfigurations.Add(saveConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                }
                if (opStatus.RecordsAffected > 0)
                {
                    opStatus.Data = UpdateAllConfigurationInMemory(saveConfig);
                    return opStatus;
                }
                opStatus.Status = false;
                opStatus.Message = "No Affected record after Add";
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("Save Nagios Config Error: ".Add(saveConfig.ToJsonNullIgnore(), exp.Message), exp);
                //return new RepositoryActionResult<ExpenseGroup>(null, RepositoryActionStatus.Error, ex);
                return OperationStatus.CreateFromException("Save Nagios Connector Error. ", exp);
            }
        }

        public List<NagiosConnectorConfiguration> GetAllNagiosConfigs()
        {
            try
            {
                if (DataContext.Database.Connection.State != ConnectionState.Open
                     && DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }
                if (DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                {
                    var query = DataContext.NagiosConfigurations;
                    query.ToList()
                        .ForEach(x => { UpdateAllConfigurationInMemory(x); }
                        );
                }
                return _allNagiosConnectorConfigurations;
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllNagiosConfigs Error: ", exp);
                return _allNagiosConnectorConfigurations;
            }
        }

        public List<NagiosConnectorConfiguration> GetAllNagiosConfigsWithFilters()
        {
            try
            {
                var query = DataContext.NagiosConfigurations
                    //.Include;
                    ;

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
                var query = DataContext.NagiosConfigurations
                    .SingleOrDefault(q => q.Id == configId);

                return UpdateAllConfigurationInMemory(query);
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
            try
            {
                var existingConfig = DataContext.NagiosConfigurations
                    .FirstOrDefault(i => i.Id == nagiosView.Id);

                if (existingConfig.IsNull())
                {
                    return OperationStatus.CreateFromException(
                        "Not Found Id " + nagiosView.Id,
                        new NullReferenceException("Cannot found id" + nagiosView.Id));
                }
                lock (CacheLockObject)
                {
                    DataContext.NagiosConfigurations.Remove(existingConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                }
                lock (_allNagiosConnectorConfigurations)
                {
                    var itemRemove = _allNagiosConnectorConfigurations.SingleOrDefault(s => s.Id == existingConfig.Id);
                    if (itemRemove.IsNotNull())
                    {
                        _allNagiosConnectorConfigurations.Remove(itemRemove);
                    }
                }

                opStatus.Data = existingConfig;
                if (opStatus.RecordsAffected <= 0)
                {
                    opStatus.Status = false;
                    opStatus.Message = "No Data Deleted.";
                }

                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("DeleteNagiosConfig Error.".Add(nagiosView.ToJsonNullIgnore(), exp.Message), exp);
                return OperationStatus.CreateFromException("Delete Nagios Error. ".Add(exp.Message), exp);
            }
        }

        public OperationStatus GetNagiosConfigConnectionState(NagiosConnectorConfiguration nagiosConfig)
        {
            var engine = new NagiosEngine(nagiosConfig.ToNagiosConfiguration());

            return engine.DbConnectionStatus;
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

                var config = DataContext.NagiosConfigurations
                    .SingleOrDefault(q => q.Id == configId);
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

                //var config = query;
                var engine = new NagiosEngine(config.ToNagiosConfiguration());

                var dbStatus = engine.GetDatabaseStatus;
                if (!dbStatus.Status)
                {
                    dbStatus = engine.DbConnectionStatus;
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
                UpdateAllConfigurationInMemory(configStatus);
                return dbStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Nagios config Connection Error. ".Add(exp.Message), exp);
            }
        }

        public NagiosConnectorConfiguration GetConfigurationInMemory(NagiosConnectorConfiguration config)
        {
            return _allNagiosConnectorConfigurations
                .SingleOrDefault(w => w.Id == config.Id)
                   ?? config;
        }
    }
}