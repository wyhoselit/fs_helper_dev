using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        public OperationStatus SaveNetiqConnectorConfigScope(NetiqConnectorConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};

            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    Logger.Debug("Netiq Config Save: ".Add(config.ToJsonNullIgnore()));
                    if (config.Id.IsNotNull() && config.Id > 0)
                    {
                        opStatus.Message = "Edit Netiq Connector for id: " + config.Id;
                        var existingConfig =
                            dbContext.NetiqConnectorConfigurations.FirstOrDefault(i => i.Id == config.Id);

                        if (existingConfig.IsNull())
                        {
                            return OperationStatus.CreateFromException(
                                "Not Found Existing Config id: ".Add(config.Id),
                                new NullReferenceException("No Existing Config"));
                        }
                        if (existingConfig.NetiqDbPassword != config.NetiqDbPassword)
                        {
                            //password changed and not encrypted.
                            config.NetiqDbPassword = config.NetiqDbPassword.Encrypt();
                        }
                        
                            dbContext.Entry(existingConfig).State = EntityState.Detached;
                            dbContext.NetiqConnectorConfigurations.Attach(config);
                            dbContext.Entry(config).State = EntityState.Modified;
                        
                        opStatus.RecordsAffected = dbContextScope.SaveChanges();
                        opStatus.Data = config;

                        if (opStatus.RecordsAffected > 0)
                        {
                            return opStatus;
                        }

                        opStatus.Status = false;
                        opStatus.Message = "No more Rule Affected on update";

                        return opStatus;
                    }


                    //is new password need encrypt.
                    config.NetiqDbPassword = config.NetiqDbPassword.Encrypt();
                    
                        dbContext.NetiqConnectorConfigurations.Add(config);                    //}
                    opStatus.Data = config;

                    opStatus.RecordsAffected = dbContextScope.SaveChanges();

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
                Logger.Error("SaveNetiqConnectorConfigScope: Save NetIQ Connector Error\n ".Add(config.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("SaveNetiqConnectorConfigScope: Save Netiq Error.", ex);
            }
        }

        public List<NetiqConnectorConfiguration> GetAllNetiqConnectorConfigurationsScope()
        {
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.CreateReadOnly())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    var query = dbContext.NetiqConnectorConfigurations;
                    query.ToList()
                    .ForEach(x =>
                    {
                        UpdateAllConfigurationInMemory(x,true);
                    }
                    );
                    
                    return _allNetiqConnectorConfigurations.Select(s => s.Value).ToList();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("GetAllNetiqConnectorConfigurationsScope Error: ".Add(ex.Message), ex);
                return _allNetiqConnectorConfigurations.Select(s => s.Value).ToList();
            }
        }

        public NetiqConnectorConfiguration GetNetiqConfigurationConfigScope(int configId)
        {
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.CreateReadOnly())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    //https://lostechies.com/jimmybogard/2014/05/07/projecting-computed-properties-with-linq-and-automapper/
                    var query = dbContext.NetiqConnectorConfigurations.SingleOrDefault(q => q.Id == configId);
                    return query;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("GetNetiqConfigurationConfigScope: Get Netiq Config Error: Id = ".Add(configId, ex.Message));
                return null;
            }
        }

        public OperationStatus DeleteNetiqConfigScope(NetiqConnectorConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    var existingConfig = dbContext.NetiqConnectorConfigurations.FirstOrDefault(c => c.Id == config.Id);
                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException(
                            "Not Found Id: " + config.Id,
                            new NullReferenceException());
                    }
                    
                        dbContext.NetiqConnectorConfigurations.Remove(existingConfig);
                    

                    opStatus.RecordsAffected = dbContextScope.SaveChanges();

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
                Logger.Error("Delete NetIQ Config Error. ".Add(config.ToJsonNullIgnore()), ex);
                return OperationStatus.CreateFromException("Delete Netiq Error.".Add(ex.Message), ex);
            }
        }

        public OperationStatus DeleteNetiqConfigScope(int configId)
        {
            var deleteConfig = GetNetiqConfigurationConfigScope(configId);
            if (deleteConfig.IsNull())
            {
                return OperationStatus.CreateFromException(
                    "Cannot Get config for id: " + configId,
                    new NullReferenceException("Cannot Get Config for id: " + configId));
            }
            return DeleteNetiqConfig(deleteConfig);
        }
    }
}