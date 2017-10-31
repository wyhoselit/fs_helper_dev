using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Elk.Repository
{
    public partial class WebAppElkRepository
    {
        private static readonly string _allElkConfigsId = "AllElkConfigurations";

        public OperationStatus DeleteElkConfiguration(int configId)
        {
            var deleteConfig = GetElkConfiguration(configId);
            if (deleteConfig.IsNull())
            {
                return OperationStatus.CreateFromException($"Cannot to found id: {configId}",
                    new NullReferenceException($"Cannot Get Config id: {configId}"));
            }
            return DeleteElkConfiguration(deleteConfig);
        }

        public OperationStatus DeleteElkConfiguration(ElkConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    //var dbContext = WebAppDbContext;
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();
                    var existingConfig = dbContext.ElkConfigurations.FirstOrDefault(c => c.Id == config.Id);
                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException($"Not Found Id: {config.Id}",
                            new NullReferenceException());
                    }
                    dbContext.ElkConfigurations.Remove(existingConfig);
                    opStatus.RecordsAffected = dbContext.SaveChanges();
                    if (opStatus.RecordsAffected <= 0)
                    {
                        opStatus.Status = false;
                        opStatus.Message = "No Data Deleted.";
                        return opStatus;
                    }

                    opStatus.Data =
                        _cacheMemory.GetOrUpdateRuntimeData(() => { return dbContext.ElkConfigurations.ToList(); },
                            _allElkConfigsId);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"DeleteElkConfig Error: {config.ToJson()}", ex);
                return OperationStatus.CreateFromException($"Delete Elk Error: {ex.Message}", ex);
            }

            return opStatus;
        }

        public ElkConfiguration GetElkConfiguration(int configId)
        {
            return GetAllElkConfigurations()
                .SingleOrDefault(q => q.Id == configId);
        }

        public List<ElkConfiguration> GetAllElkConfigurations()
        {
            var configs = new List<ElkConfiguration>();
            try
            {
                configs = _cacheMemory.GetOrSetRuntimeData(() =>
                {
                    using (var dbContextScope = _configuration.DbContextScopeFactory.CreateReadOnly())
                    {
                        var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();
                        return dbContext.ElkConfigurations.ToList();
                    }
                },
                    _allElkConfigsId
                    );
            }
            catch (Exception ex)
            {
                Logger.Error($"GetAllElkConfigurations Error:", ex);
            }
            return configs;
        }

        public OperationStatus SaveElkConfiguration(ElkConfiguration saveConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    //var dbContext = WebAppDbContext;
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();
                    //Logger.Debug($"SaveElkConfiguration: ");

                    if (saveConfig.Id.IsNotNull() && saveConfig.Id > 0)
                    {
                        opStatus.Message = "Edit ElkConfig for id: " + saveConfig.Id;
                        var existingConfig =
                            dbContext.ElkConfigurations.FirstOrDefault(i => i.Id == saveConfig.Id);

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
                        dbContext.Entry(existingConfig).State = EntityState.Detached;
                        dbContext.ElkConfigurations.Attach(saveConfig);
                        dbContext.Entry(saveConfig).State = EntityState.Modified;
                        opStatus.RecordsAffected = dbContext.SaveChanges();
                        opStatus.Data = _cacheMemory.GetOrUpdateRuntimeData(() => dbContext.ElkConfigurations.ToList(),
                            "AllElkConfigurations");

                        if (opStatus.RecordsAffected > 0)
                        {
                            opStatus.Message = $"Edit ELKConfig with id: {saveConfig.Id} successed." ;
                            return opStatus;
                        }

                        opStatus.Status = false;
                        opStatus.Message = "No Affect record after Update.";
                        return opStatus;
                    }
                    //is new password need encrypt.
                    saveConfig.Password = saveConfig.Password.Encrypt();
                    dbContext.ElkConfigurations.Add(saveConfig);

                    opStatus.RecordsAffected = dbContext.SaveChanges();
                    opStatus.Data = _cacheMemory.GetOrUpdateRuntimeData(() => dbContext.ElkConfigurations.ToList()
                        , _allElkConfigsId);

                    if (opStatus.RecordsAffected > 0)
                    {
                        opStatus.Message = $"Added ELKConfig with id: {saveConfig.Id} successed.";
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No Affect record after Add";
                    return opStatus;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"SaveElkConfiguration Error: {saveConfig.ToJsonNullIgnore()}", ex);
                return OperationStatus.CreateFromException("Save Elk Config Error.", ex);
            }
        }
    }
}
