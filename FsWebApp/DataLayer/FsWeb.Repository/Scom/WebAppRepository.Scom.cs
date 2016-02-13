namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository.Scom.Helpers;

    #endregion

    public partial class WebAppRepository
    {
        public OperationStatus SaveScomConnectorConfig(ScomConnectorConfigView scomConnectorView)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                var saveConfig =
                    ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfigView, ScomConnectorConfiguration>(
                        scomConnectorView);
                Logger.Debug("Scom Config Save: ".Add(saveConfig.ToJsonNullIgnore()));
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

                    DataContext.Entry(existingConfig).State = EntityState.Detached;
                    DataContext.ScomConnectorConfigurations.Attach(saveConfig);
                    DataContext.Entry(saveConfig).State = EntityState.Modified;
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    opStatus.Data =
                        ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(saveConfig);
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

                this.DataContext.ScomConnectorConfigurations.Add(saveConfig);
                opStatus.RecordsAffected = this.DataContext.SaveChanges();
                opStatus.Data =
                    ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(saveConfig);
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
                Logger.Error("Save Scom Connector Error".Add(scomConnectorView.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Save Scom Error.", ex);
            }
        }

        public List<ScomConnectorConfiguration> GetAllScomConnectorConfigurations()
        {
            try
            {
                var query = DataContext.ScomConnectorConfigurations;
                return query.ToList();
            }
            catch (Exception ex)
            {
                Logger.Error("GetAllScomConnectorConfig Error: ".Add(ex.Message), ex);
                return new List<ScomConnectorConfiguration>();
            }
        }

        public ScomConnectorConfigView GetScomConnectorView(int configId)
        {
            try
            {
                //https://lostechies.com/jimmybogard/2014/05/07/projecting-computed-properties-with-linq-and-automapper/
                var query = DataContext.ScomConnectorConfigurations.SingleOrDefault(q => q.Id == configId);
                return ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(query);
                //var data =
                //    DataContext.ScomConnectorConfigurations
                //    .ProjectTo<ScomConnectorConfiguration, ScomConnectorConfigView>()
                //    .SingleOrDefault(i => i.Id == configId);
                //return data;
            }
            catch (Exception ex)
            {
                Logger.Error("Get Scom Config Error: Id = ".Add(configId, ex.Message));
                return null;
            }
        }

        public OperationStatus DeleteScomConfig(ScomConnectorConfigView scomView)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                var existingConfig = DataContext.ScomConnectorConfigurations.FirstOrDefault(c => c.Id == scomView.Id);
                if(existingConfig.IsNull()){
                    return  OperationStatus
                    .CreateFromException("Not Found Id: "+scomView.Id,
                    new NullReferenceException());
                }
                

                DataContext.ScomConnectorConfigurations.Remove(existingConfig);
                opStatus.RecordsAffected= DataContext.SaveChanges();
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
                Logger.Error("Delete Scom Config Error. ".Add(scomView.ToJsonNullIgnore()), ex);
                return OperationStatus.CreateFromException("Delete Scom Error.".Add(ex.Message), ex);
            }
        }

        public OperationStatus DeleteScomConfig(int configId)
        {
            var deleteConfig = GetScomConnectorView(configId);
            if (deleteConfig.IsNull()) {
                return OperationStatus.CreateFromException("Cannot Get config for id: " + configId,
                  new NullReferenceException("Cannot Get Config for id: " + configId)
                  );
            }
                return DeleteScomConfig(deleteConfig);

        }
    }
}