using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Models.ViewModels;
using FsWeb.Repository.Nagios.Helpers;
using FSHelper.Nagios.Model;

namespace FsWeb.Repository
{
    #region

    

    #endregion

    public partial class WebAppRepository
    {
        private List<NagiosConnectorConfiguration> _allNagiosConnectorConfigurations;

        public OperationStatus SaveNagiosConfiguration(NagiosConnectorConfigView nagiosConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                var saveConfig =
                    NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfigView, NagiosConnectorConfiguration>(
                        nagiosConfig);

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

                    // set original entity state to detached
                    DataContext.Entry(existingConfig).State = EntityState.Detached;

                    // attach & save
                    DataContext.NagiosConfigurations.Attach(saveConfig);

                    // set the updated entity state to modified, so it gets updated.
                    DataContext.Entry(saveConfig).State = EntityState.Modified;

                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    opStatus.Data = NagiosAutoMapperConfig.Mapper
                        .Map<NagiosConnectorConfiguration, NagiosConnectorConfigView>(saveConfig);
                    if (opStatus.RecordsAffected > 0)
                    {
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No More Rule Affected on update.";
                    return opStatus;
                }
                saveConfig.MysqlPassword = saveConfig.MysqlPassword.Encrypt();
                DataContext.NagiosConfigurations.Add(saveConfig);
                opStatus.RecordsAffected = DataContext.SaveChanges();
                if (opStatus.RecordsAffected > 0)
                {
                    opStatus.Data = NagiosAutoMapperConfig
                        .Mapper.
                        Map<NagiosConnectorConfiguration,
                            NagiosConnectorConfigView>
                        (saveConfig);
                    return opStatus;
                }
                opStatus.Status = false;
                opStatus.Message = "No Affected record after Add";
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("Save Nagios Config Error: ".Add(nagiosConfig.ToJsonNullIgnore(), exp.Message), exp);
                //return new RepositoryActionResult<ExpenseGroup>(null, RepositoryActionStatus.Error, ex);
                return OperationStatus.CreateFromException("Save Nagios Connector Error. ".Add(exp.Message), exp);
            }
        }

        public List<NagiosConnectorConfiguration> GetAllNagiosConfigs()
        {
            try
            {
                var query = DataContext.NagiosConfigurations;
                _allNagiosConnectorConfigurations = query.ToList();
                return _allNagiosConnectorConfigurations;
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllNagiosConfigs Error: ".Add(exp.Message), exp);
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
                Logger.Error("GetAllRepositoryConfigWithFilters Error: ".Add(exp.Message), exp);
                return new List<NagiosConnectorConfiguration>();
            }
        }

        public NagiosConnectorConfigView GetNagiosConfig(int configId)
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

                return NagiosAutoMapperConfig.Mapper
                    .Map<NagiosConnectorConfiguration, NagiosConnectorConfigView>
                    (query);
            }
            catch (Exception ex)
            {
                Logger.Error("Get Nagios Config Error : Id=".Add(configId, ex.Message), ex);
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

        public OperationStatus DeleteNagiosConfig(NagiosConnectorConfigView nagiosView)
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
                DataContext.NagiosConfigurations.Remove(existingConfig);
                opStatus.RecordsAffected = DataContext.SaveChanges();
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

        public OperationStatus GetNagiosConfigConnectionState(NagiosConnectorConfigView nagiosView)
        {
            var nagiosConfig =
                NagiosAutoMapperConfig.Mapper
                    .Map<NagiosConnectorConfigView, NagiosConfiguration>(nagiosView);

            var engine = new NagiosEngine(nagiosConfig);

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

                var ngConfig =
                    NagiosAutoMapperConfig.Mapper
                        .Map<NagiosConnectorConfiguration, NagiosConfiguration>(config);

                //var config = query;
                var engine = new NagiosEngine(ngConfig);

                var dbStatus = engine.GetDatabaseStatus;
                if (!dbStatus.Status)
                {
                    dbStatus = engine.DbConnectionStatus;
                    //Opera auto Fill Problem.
                    config.CanConnect = dbStatus.Status;

                    if (!dbStatus.Status)
                    {
                        config.NumberOfRetry += 1;
                    }
                }
                else
                {
                    config.CanConnect = true;
                    config.NumberOfRetry = 0;
                    var data = (dynamic) dbStatus.Data;

                    config.NumberOfStatus = data.StatusCount;
                    config.NumberOfPerformance = data.PerformanceCount;
                }
                var saveConfig =
                    NagiosAutoMapperConfig.Mapper
                        .Map<NagiosConnectorConfiguration, NagiosConnectorConfigView>(config);
                SaveNagiosConfiguration(saveConfig);
                return dbStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Nagios config Connection Error. ".Add(exp.Message), exp);
            }
        }
    }
}