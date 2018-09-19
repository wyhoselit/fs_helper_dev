using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Twm.Repository.Model;

namespace FsHelper.Twm.Repository
{
    public partial class TwmRepository
    {
        private List<TwmDcmsSetting> _allTwmDcmsSettings = new List<TwmDcmsSetting>();

        private bool _dirty = false;
        //public void RefreshApiSetting()
        //{

        //}

        public List<TwmDcmsSetting> GetAllDcmsSettings()
        {
            try
            {
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    Logger.Debug($"GetAllDcmsSettings: Return Memory data WaitingReadCount={ReaderWriterLock.WaitingReadCount}");
                    return _allTwmDcmsSettings;
                }
                ReaderWriterLock.EnterReadLock();
                if (DataContext.Database.Connection.State != ConnectionState.Open
                      && DataContext.Database.Connection.State != ConnectionState.Connecting)
                {
                    DataContext.Database.Connection.Open();
                }
                var query = DataContext.TwmDcmsSettings;
                _allTwmDcmsSettings = query
                    .ToList();
                return _allTwmDcmsSettings;
            }
            catch (Exception exp)
            {
                Logger.Error($"GetAllDcmsSettings Error", exp);
                return _allTwmDcmsSettings;
            }
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public OperationStatus UpdateDcmsSetting(TwmDcmsSetting setting)
        {
            var opStatus = new OperationStatus { Status = true };
            var isbreaked = false;

            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"UpdateDcmsSetting: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
                {

                    var existConfig = DataContext.TwmDcmsSettings.FirstOrDefault(i => i.Id == setting.Id);
                    if (existConfig.IsNotNull())
                    {
                        _dirty = true;
                        DataContext.Entry(existConfig).State = EntityState.Detached;
                        DataContext.TwmDcmsSettings.Attach(setting);
                        DataContext.Entry(setting).State = EntityState.Modified;
                        DataContext.SaveChanges();
                    }
                    else
                    {
                        opStatus.Status = false;
                        opStatus.Message = "Not Exiting Setting.";
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"UpdateDcmsSetting Error: {setting.ToJson()}", exp);
                return OperationStatus.CreateFromException("Save Configuration Error", exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"UpdateDcmsSetting: Sleep 10");
                Thread.Sleep(10);
                return UpdateDcmsSetting(setting);
            }
            return opStatus;
        }


        public OperationStatus SaveDcmsSetting(TwmDcmsSetting dcmsSetting)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;

            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveZabbixConnectorConfig: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    if (dcmsSetting.Id.IsNotNull() && dcmsSetting.Id > 0)
                    {
                        opStatus.Message = $"Edit SaveDcmsSetting of id: {dcmsSetting.Id}";
                        var existConfig = DataContext.TwmDcmsSettings.FirstOrDefault(i => i.Id == dcmsSetting.Id);
                        if (existConfig.IsNull())
                        {
                            return OperationStatus.CreateFromException($"Cannot found existing id: {dcmsSetting.Id}",
                                new NullReferenceException("No Existing Id."));
                        }
                            DataContext.Entry(existConfig).State = EntityState.Detached;
                            DataContext.TwmDcmsSettings.Attach(dcmsSetting);
                            DataContext.Entry(dcmsSetting).State = EntityState.Modified;
                            opStatus.RecordsAffected = DataContext.SaveChanges();
                        
                    }
                    else
                    {
                        // new setting 
                        
                            DataContext.TwmDcmsSettings.Add(dcmsSetting);
                            opStatus.RecordsAffected = DataContext.SaveChanges();
                            CleanCache();
                        
                    }

                    opStatus.Data = dcmsSetting;
                    if (opStatus.RecordsAffected > 0)
                    {
                        return opStatus;
                    }
                    opStatus.Status = false;
                    opStatus.Message = "No Affect record after save";
                    return opStatus;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"SaveDcmsSetting Error: {dcmsSetting.ToJson()}", exp);
                return OperationStatus.CreateFromException("Save Configuration Error", exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }

            if (isbreaked)
            {
                Logger.Debug($"UpdateDcmsSetting: Sleep 10");
                Thread.Sleep(10);
                return UpdateDcmsSetting(dcmsSetting);
            }
            return opStatus;
        }

        

        public TwmDcmsSetting GetDcmsSetting(int id)
        {
            return GetAllDcmsSettings().First(s => s.Id == id);
        }

        public OperationStatus DeleteDcmsSetting(TwmDcmsSetting dcmsSetting)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"DeleteDcmsSetting: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
                {

                    var existingConfig = DataContext.TwmDcmsSettings.FirstOrDefault(c => c.Id == dcmsSetting.Id);
                    if (existingConfig.IsNull())
                    {
                        return OperationStatus.CreateFromException(
                            $"Not Found Id: {dcmsSetting.Id}",
                            new NullReferenceException($"Id Not Found: {dcmsSetting.Id}"));
                    }
                    DataContext.TwmDcmsSettings.Remove(existingConfig);
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    CleanCache();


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
                Logger.Error("DeleteDcmsSetting Error. ".Add(dcmsSetting.ToJsonNullIgnore()), ex);
                return OperationStatus.CreateFromException("DeleteDcmsSetting Error.", ex);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"DeleteDcmsSetting: Sleep 10");
                Thread.Sleep(10);
                return DeleteDcmsSetting(dcmsSetting);
            }
            return opStatus;
        }

        public OperationStatus DeleteDcmsSetting(int id)
        {
            var deleteSetting = GetDcmsSetting(id);
            if (deleteSetting.IsNull())
            {
                return OperationStatus.CreateFromException(
                    $"Cannot Found config id: {id}", new NullReferenceException($"Cannot Found config id: {id}")
                    );
            }
            return DeleteDcmsSetting(deleteSetting);
        }
    }
}