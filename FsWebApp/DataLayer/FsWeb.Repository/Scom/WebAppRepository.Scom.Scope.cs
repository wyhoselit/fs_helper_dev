using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {

        public OperationStatus SaveScomConnectorConfigScope(ScomConnectorConfiguration saveConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    //var saveConfig = scomConnectorView;
                    //ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfigView, ScomConnectorConfiguration>(
                    //    scomConnectorView);
                    Logger.Debug("Scom Config Save: ".Add(saveConfig.ToJsonNullIgnore()));
                    if (saveConfig.Id.IsNotNull() && saveConfig.Id > 0)
                    {
                        opStatus.Message = "Edit Scom Connector for id: " + saveConfig.Id;
                        var existingConfig =
                            dbContext.ScomConnectorConfigurations.FirstOrDefault(i => i.Id == saveConfig.Id);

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
                        
                            dbContext.Entry(existingConfig).State = EntityState.Detached;
                            dbContext.ScomConnectorConfigurations.Attach(saveConfig);
                            dbContext.Entry(saveConfig).State = EntityState.Modified;
                       

                        opStatus.RecordsAffected = dbContextScope.SaveChanges();
                        opStatus.Data = saveConfig;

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
                    saveConfig.ScomDbPassword = saveConfig.ScomDbPassword.Encrypt();
                    
                        dbContext.ScomConnectorConfigurations.Add(saveConfig);


                    opStatus.RecordsAffected = dbContextScope.SaveChanges();
                    opStatus.Data = saveConfig;
                    //ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(saveConfig);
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
                Logger.Error("Save Scom Connector Error".Add(saveConfig.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Save Scom Error.", ex);
            }
        }


        public List<ScomConnectorConfiguration> GetAllScomConnectorConfigurationsScope()
        {
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.CreateReadOnly())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    var query = dbContext.ScomConnectorConfigurations;
                    return query.ToList();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("GetAllScomConnectorConfig Error: ".Add(ex.Message), ex);
                return new List<ScomConnectorConfiguration>();
            }
        }

        public ScomConnectorConfiguration GetScomConnectorConfigScope(int configId)
        {
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.CreateReadOnly())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    //https://lostechies.com/jimmybogard/2014/05/07/projecting-computed-properties-with-linq-and-automapper/
                    var query = dbContext.ScomConnectorConfigurations.SingleOrDefault(q => q.Id == configId);
                    return query;
                    //return ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(query);
                    //var data =
                    //    DataContext.ScomConnectorConfigurations
                    //    .ProjectTo<ScomConnectorConfiguration, ScomConnectorConfigView>()
                    //    .SingleOrDefault(i => i.Id == configId);
                    //return data;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Get Scom Config Error: Id = ".Add(configId, ex.Message));
                return null;
            }
        }

        public OperationStatus DeleteScomConfigScope(ScomConnectorConfiguration scomConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();


                    var existingConfig = dbContext.ScomConnectorConfigurations.FirstOrDefault(c => c.Id == scomConfig.Id);
                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException(
                            "Not Found Id: " + scomConfig.Id,
                            new NullReferenceException());
                    }
                  
                        dbContext.ScomConnectorConfigurations.Remove(existingConfig);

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
                Logger.Error("Delete Scom Config Error. ".Add(scomConfig.ToJsonNullIgnore()), ex);
                return OperationStatus.CreateFromException("Delete Scom Error.".Add(ex.Message), ex);
            }
        }

        public OperationStatus DeleteScomConfigScope(int configId)
        {
            var deleteConfig = GetScomConnectorConfigScope(configId);
            if (deleteConfig.IsNull())
            {
                return OperationStatus.CreateFromException(
                    "Cannot Get config for id: " + configId,
                    new NullReferenceException("Cannot Get Config for id: " + configId));
            }
            return DeleteScomConfigScope(deleteConfig);
        }

    }
}
