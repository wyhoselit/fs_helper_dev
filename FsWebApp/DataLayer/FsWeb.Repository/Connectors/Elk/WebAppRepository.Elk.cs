using System;
using System.Data.Entity;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        public OperationStatus SaveElkConfiguration(ElkConfiguration saveConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                //Logger.Debug($"SaveElkConfiguration: ");

                if (saveConfig.Id.IsNotNull() && saveConfig.Id > 0)
                {
                    opStatus.Message = "Edit Scom Connector for id: " + saveConfig.Id;
                    var existingConfig =
                        DataContext.ElkConfigurations.FirstOrDefault(i => i.Id == saveConfig.Id);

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
                        DataContext.ElkConfigurations.Attach(saveConfig);
                        DataContext.Entry(saveConfig).State = EntityState.Modified;
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                        opStatus.Data = cacheMemory.GetOrUpdateRuntimeData(
                            () => DataContext.ElkConfigurations.ToList(), "AllElkConfigurations");
                    }

                    if (opStatus.RecordsAffected > 0)
                    {
                        return opStatus;
                    }

                    opStatus.Status = false;
                    opStatus.Message = "No Affect record after Update.";
                    return opStatus;
                }
                //is new password need encrypt.
                saveConfig.Password = saveConfig.Password.Encrypt();
                lock (CacheLockObject)
                {
                    DataContext.ElkConfigurations.Add(saveConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    opStatus.Data = cacheMemory.GetOrUpdateRuntimeData(() => DataContext.ElkConfigurations.ToList(),
                        "AllElkConfigurations");
                }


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
                Logger.Error($"SaveElkConfiguration Error: {saveConfig.ToJsonNullIgnore()}", ex);
                return OperationStatus.CreateFromException("Save Elk Config Error.", ex);
            }
        }
    }
}
