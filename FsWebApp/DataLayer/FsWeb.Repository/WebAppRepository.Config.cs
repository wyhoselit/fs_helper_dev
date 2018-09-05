using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    #region

    

    #endregion

    public partial class WebAppRepository
    {
        //private bool RepoInit = false;
        public List<FsMenu> SideMenus { get; } = new List<FsMenu>();

        public List<WebAppRepositoryConfig> GetAllRepositoryConfigs()
        {
            try
            {
                ReaderWriterLock.EnterReadLock();
                var query = DataContext.WebAppRepositoryConfig;
                return query.ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllRepositoryConfigs Error: ".Add(exp.Message), exp);
                return new List<WebAppRepositoryConfig>();
            }
            finally
            {
                ReaderWriterLock.ExitReadLock();
            }
        }

        public WebAppRepositoryConfig GetRepositoryConfig()
        {
            try
            {
                var query = GetAllRepositoryConfigs().FirstOrDefault();
                return query;
            }
            catch (Exception exp)
            {
                Logger.Error("GetRepositoryConfig Error: ".Add(exp.Message), exp);
                return new WebAppRepositoryConfig();
            }
        }

        public OperationStatus SaveWebAppRepositoryConfig(WebAppRepositoryConfig webAppRepositoryConfig)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if(ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveWebAppRepositoryConfig: WaitingReadCound = {ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    //we have only one config.
                webAppRepositoryConfig.Id = 1;

                    DataContext.WebAppRepositoryConfig.AddOrUpdate(k => k.Id, webAppRepositoryConfig);
                    //DataContext.SaveChanges();
                    opStatus.RecordsAffected =DataContext.SaveChanges();
                    opStatus.Message = "WebApp Config have been saved.";
                    opStatus.Data = webAppRepositoryConfig;
                    return opStatus;
                }
                
            }
            catch (Exception exp)
            {
                Logger.Error(
                    $"SaveWebAppRepositoryConfig: Error {webAppRepositoryConfig.ToJsonNullIgnore()}.",
                    exp);

                return OperationStatus.CreateFromException("Save Configuration Error. ".Add(exp.Message), exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Debug($"SaveWebAppRepositoryConfig: Sleep 10");
                Thread.Sleep(10);
                return SaveWebAppRepositoryConfig(webAppRepositoryConfig);
            }
            return opStatus;
        }
    }
}