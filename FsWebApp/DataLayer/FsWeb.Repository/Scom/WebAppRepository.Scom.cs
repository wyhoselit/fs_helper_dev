namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;

    #endregion

    public partial class WebAppRepository
    {
        private List<ScomConnectorConfiguration> _allScomConnectorConfigurations;

        public OperationStatus SaveScomConnectorConfig(ScomConnectorConfiguration saveConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                //var saveConfig = scomConnectorView;
                //ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfigView, ScomConnectorConfiguration>(
                //    scomConnectorView);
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
                    lock (CacheLockObject)
                    {
                        DataContext.Entry(existingConfig).State = EntityState.Detached;
                        DataContext.ScomConnectorConfigurations.Attach(saveConfig);
                        DataContext.Entry(saveConfig).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                    }
                    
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
                lock (CacheLockObject)
                {
                    this.DataContext.ScomConnectorConfigurations.Add(saveConfig);
                    opStatus.RecordsAffected = this.DataContext.SaveChanges();
                }
                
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
            catch (Exception ex)
            {
                Logger.Error("Save Scom Connector Error".Add(saveConfig.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Save Scom Error.", ex);
            }
        }


        public List<ScomConnectorConfiguration> GetAllScomConnectorConfigurations()
        {
            try
            {
                var query = DataContext.ScomConnectorConfigurations;
                _allScomConnectorConfigurations = query.ToList();
                return _allScomConnectorConfigurations;
            }
            catch (Exception ex)
            {
                // Unexpected connection state. When using a wrapping provider ensure that the StateChange event is implemented on the wrapped DbConnection.

   //             System.InvalidOperationException: Unexpected connection state.When using a wrapping provider ensure that the StateChange event is implemented on the wrapped DbConnection.
   //於 System.Data.Entity.Core.Objects.ObjectContext.EnsureContextIsEnlistedInCurrentTransaction [T](Transaction currentTransaction, Func`1 openConnection, T defaultValue)

                Logger.Error("GetAllScomConnectorConfig Error: ".Add(ex.Message), ex);
                return _allScomConnectorConfigurations;
            }
        }

        public ScomConnectorConfiguration GetScomConnectorConfig(int configId)
        {
            try
            {
                //https://lostechies.com/jimmybogard/2014/05/07/projecting-computed-properties-with-linq-and-automapper/
                var query = DataContext.ScomConnectorConfigurations.SingleOrDefault(q => q.Id == configId);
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
                Logger.Error("Get Scom Config Error: Id = ".Add(configId, ex.Message));
                return null;
            }
        }

        public OperationStatus DeleteScomConfig(ScomConnectorConfiguration scomConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                var existingConfig = DataContext.ScomConnectorConfigurations.FirstOrDefault(c => c.Id == scomConfig.Id);
                if (existingConfig.IsNull())
                {
                    return OperationStatus.CreateFromException(
                        "Not Found Id: " + scomConfig.Id,
                        new NullReferenceException());
                }
                lock (CacheLockObject)
                {
                    DataContext.ScomConnectorConfigurations.Remove(existingConfig);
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
                Logger.Error("Delete Scom Config Error. ".Add(scomConfig.ToJsonNullIgnore()), ex);
                return OperationStatus.CreateFromException("Delete Scom Error.".Add(ex.Message), ex);
            }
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
    }
}