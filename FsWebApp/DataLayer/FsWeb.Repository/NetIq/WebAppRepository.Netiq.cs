namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;

    #endregion

    public partial class WebAppRepository
    {
        

        public OperationStatus SaveNetiqConnectorConfig(NetiqConnectorConfiguration config)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
               
                Logger.Debug("Scom Config Save: ".Add(config.ToJsonNullIgnore()));
                if (config.Id.IsNotNull() && config.Id > 0)
                {
                    opStatus.Message = "Edit Netiq Connector for id: " + config.Id;
                    var existingConfig =
                        DataContext.NetiqConnectorConfigurations.FirstOrDefault(i => i.Id == config.Id);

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
                    lock (CacheLockObject)
                    {
                        DataContext.Entry(existingConfig).State = EntityState.Detached;
                        DataContext.NetiqConnectorConfigurations.Attach(config);
                        DataContext.Entry(config).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                    }
                    
                    opStatus.Data = config;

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
                config.NetiqDbPassword = config.NetiqDbPassword.Encrypt();
                lock (CacheLockObject)
                {
                    this.DataContext.NetiqConnectorConfigurations.Add(config);
                    opStatus.RecordsAffected = this.DataContext.SaveChanges();
                }
                opStatus.Data = config;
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
                
                Logger.Error("Save NetIQ Connector Error".Add(config.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Save Netiq Error.", ex);
            }
        }

        public List<NetiqConnectorConfiguration> GetAllNetiqConnectorConfigurations()
        {
            try
            {
                var query = DataContext.NetiqConnectorConfigurations;
                return query.ToList();
            }
            catch (Exception ex)
            {
                Logger.Error("GetAllScomConnectorConfig Error: ".Add(ex.Message), ex);
                return new List<NetiqConnectorConfiguration>();
            }
        }

        public NetiqConnectorConfiguration GetNetiqConfigurationConfig(int configId)
        {
            try
            {
                //https://lostechies.com/jimmybogard/2014/05/07/projecting-computed-properties-with-linq-and-automapper/
                var query = DataContext.NetiqConnectorConfigurations.SingleOrDefault(q => q.Id == configId);
                return query;
                //return ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(query);
                //var data =
                //    DataContext.ScomConnectorConfigurations
                //    .ProjectTo<ScomConnectorConfiguration, ScomConnectorConfigView>()
                //    .SingleOrDefault(i => i.Id == configId);
                //return data;
            }
            catch (Exception ex)
            {
                Logger.Error("Get Netiq Config Error: Id = ".Add(configId, ex.Message));
                return null;
            }
        }

        public OperationStatus DeleteNetiqConfig(NetiqConnectorConfiguration config)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                var existingConfig = DataContext.NetiqConnectorConfigurations.FirstOrDefault(c => c.Id == config.Id);
                if (existingConfig.IsNull())
                {
                    return OperationStatus.CreateFromException(
                        "Not Found Id: " + config.Id,
                        new NullReferenceException());
                }
                lock (CacheLockObject)
                {
                    DataContext.NetiqConnectorConfigurations.Remove(existingConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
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
                Logger.Error("Delete Scom Config Error. ".Add(config.ToJsonNullIgnore()), ex);
                return OperationStatus.CreateFromException("Delete Netiq Error.".Add(ex.Message), ex);
            }
        }

        public OperationStatus DeleteNetiqConfig(int configId)
        {
            var deleteConfig = this.GetNetiqConfigurationConfig(configId);
            if (deleteConfig.IsNull())
            {
                return OperationStatus.CreateFromException(
                    "Cannot Get config for id: " + configId,
                    new NullReferenceException("Cannot Get Config for id: " + configId));
            }
            return this.DeleteNetiqConfig(deleteConfig);
        }
    }
}