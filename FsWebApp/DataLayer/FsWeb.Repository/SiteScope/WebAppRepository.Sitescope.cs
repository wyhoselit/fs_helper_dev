using System;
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
        private readonly List<SitescopeConnectorConfiguration> _allSitescopeConnectorConfigurations =
            new List<SitescopeConnectorConfiguration>();

        public SitescopeConnectorConfiguration UpdateAllConfigurationInMemory(SitescopeConnectorConfiguration config)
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

                if (_allSitescopeConnectorConfigurations.Any(s => s.Id == config.Id))
                {
                    lock (_allSitescopeConnectorConfigurations)
                    {
                        //modify
                        _allSitescopeConnectorConfigurations.Where(w => w.Id == config.Id).
                            Select(s =>
                            {
                                s.CopyPropertiesFrom(config);
                                return s;
                            });
                    }
                }
                else
                {
                    lock (_allSitescopeConnectorConfigurations)
                    {
                        _allSitescopeConnectorConfigurations.Add(config);
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllConfiguration: NetIQ Error", exp);
            }
            return _allSitescopeConnectorConfigurations
                .SingleOrDefault(s => s.Id == config.Id) ?? new SitescopeConnectorConfiguration();
        }

        public OperationStatus SaveSitescopeConnectorConfig(SitescopeConnectorConfiguration saveConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                Logger.Debug("Sitescope Config Save: ".Add(saveConfig.ToJsonNullIgnore()));
                if (saveConfig.Id.IsNotNull() && saveConfig.Id > 0)
                {
                    opStatus.Message = "Edit Sitescope Connector for id: " + saveConfig.Id;
                    var existingConfig =
                        DataContext.SitescopeConnectorConfigurations.FirstOrDefault(i => i.Id == saveConfig.Id);

                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException(
                            "Not Found Existing Config id: ".Add(saveConfig.Id),
                            new NullReferenceException("No Existing Config"));
                    }
                    if (existingConfig.Password != saveConfig.Password)
                    {
                        //password changed and not encrypted.
                        saveConfig.Password = saveConfig.Password.Encrypt();
                    }
                    lock (CacheLockObject)
                    {
                        DataContext.Entry(existingConfig).State = EntityState.Detached;
                        DataContext.SitescopeConnectorConfigurations.Attach(saveConfig);
                        DataContext.Entry(saveConfig).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                    }

                    opStatus.Data = UpdateAllConfigurationInMemory(saveConfig);

                    //ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(saveConfig);
                    if (opStatus.RecordsAffected > 0)
                    {
                        return opStatus;
                    }

                    opStatus.Status = false;
                    opStatus.Message = "No more Rule Affected on update";
                    return opStatus;
                }
                //is new password need encrypt.
                saveConfig.Password = saveConfig.Password.Encrypt();
                lock (CacheLockObject)
                {
                    DataContext.SitescopeConnectorConfigurations.Add(saveConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                }

                opStatus.Data = UpdateAllConfigurationInMemory(saveConfig);
                //ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(saveConfig);
                if (opStatus.RecordsAffected > 0)
                {
                    return opStatus;
                }
                opStatus.Status = false;
                opStatus.Message = "No Affect record after Add";
                return opStatus;
            }
            catch (Exception ex)
            {
                Logger.Error("Save Sitescope Connector Error".Add(saveConfig.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Save Sitescope Error.", ex);
            }
        }

        public List<SitescopeConnectorConfiguration> GetAllSitescopeConnectorConfigurations()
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
                    //todo: property change.
                    var query = DataContext.SitescopeConnectorConfigurations;

                    query.ToList()
                        .ForEach(x => { UpdateAllConfigurationInMemory(x); }
                        );
                }

                return _allSitescopeConnectorConfigurations;
            }
            catch (Exception ex)
            {
                //todo: known bugs
//                Error: Unexpected connection state.When using a wrapping provider ensure that the StateChange event is implemented on the wrapped DbConnection.

//System.InvalidOperationException: Unexpected connection state. When using a wrapping provider ensure that the StateChange event is implemented on the wrapped DbConnection.
//   at System.Data.Entity.Core.Objects.ObjectContext.EnsureContextIsEnlistedInCurrentTransaction [T](Transaction currentTransaction, Func`1 openConnection, T defaultValue)
                Logger.Error("GetAllSitescopeConnectorConfigurations Error: ".Add(ex.Message), ex);
                return _allSitescopeConnectorConfigurations;
            }
        }

        public SitescopeConnectorConfiguration GetSitescopeConnectorConfig(int configId)
        {
            try
            {
                //https://lostechies.com/jimmybogard/2014/05/07/projecting-computed-properties-with-linq-and-automapper/
                var query = DataContext.SitescopeConnectorConfigurations.SingleOrDefault(q => q.Id == configId);
                return UpdateAllConfigurationInMemory(query);
            }
            catch (Exception ex)
            {
                Logger.Error("GetSitescopeConnectorConfig Error: Id = ".Add(configId, ex.Message));
                return null;
            }
        }

        public OperationStatus DeleteSitescopeConfig(SitescopeConnectorConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                var existingConfig = DataContext.SitescopeConnectorConfigurations.FirstOrDefault(c => c.Id == config.Id);
                if (existingConfig.IsNull())
                {
                    return OperationStatus.CreateFromException(
                        "Not Found Id: " + config.Id,
                        new NullReferenceException());
                }
                lock (CacheLockObject)
                {
                    DataContext.SitescopeConnectorConfigurations.Remove(existingConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                }
                lock (_allSitescopeConnectorConfigurations)
                {
                    var itemRemove = _allSitescopeConnectorConfigurations.SingleOrDefault(s => s.Id == config.Id);
                    if (itemRemove.IsNotNull())
                    {
                        _allSitescopeConnectorConfigurations.Remove(itemRemove);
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
            catch (Exception ex)
            {
                Logger.Error("DeleteSitescopeConfig Error. ".Add(config.ToJsonNullIgnore()), ex);
                return OperationStatus.CreateFromException("DeleteSitescopeConfig Error.".Add(ex.Message), ex);
            }
        }

        public OperationStatus DeleteSitescopeConfig(int configId)
        {
            var deleteConfig = GetSitescopeConnectorConfig(configId);
            if (deleteConfig.IsNull())
            {
                return OperationStatus.CreateFromException(
                    "Cannot Get config for id: " + configId,
                    new NullReferenceException("Cannot Get Config for id: " + configId));
            }
            return DeleteSitescopeConfig(deleteConfig);
        }

        public SitescopeConnectorConfiguration GetConfigurationInMemory(SitescopeConnectorConfiguration config)
        {
            return _allSitescopeConnectorConfigurations
                .SingleOrDefault(w => w.Id == config.Id)
                   ?? config;
        }
    }
}