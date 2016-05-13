using Foreshow.Helper.Repository.Entity;

namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;
    using System.Data.SQLite;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Timers;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository;

    using FsWeb.Models;

    using log4net;

    #endregion

    public partial class WebAppRepository 
    {
        
        public List<WebAppRepositoryConfig> GetAllRepositoryConfigs()
        {
            try
            {
                var query = DataContext.WebAppRepositoryConfig;
                return query.ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllRepositoryConfigs Error: ".Add(exp.Message), exp);
                return new List<WebAppRepositoryConfig>();
            }
        }

        public WebAppRepositoryConfig GetRepositoryConfig()
        {
            try
            {
                var query = DataContext.WebAppRepositoryConfig.FirstOrDefault();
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
            var opStatus = new OperationStatus { Status = true };
            try
            {
                //we have only one config.
                webAppRepositoryConfig.Id = 1;

                DataContext.WebAppRepositoryConfig.AddOrUpdate(k => k.Id, webAppRepositoryConfig);
                DataContext.SaveChanges();
                opStatus.Message = "WebApp Config have been saved.";
                opStatus.Data = webAppRepositoryConfig;
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error(
                    "SaveWebAppRepositoryConfig Error.".Add(webAppRepositoryConfig.ToJsonNullIgnore(), exp.Message),
                    exp);

                return OperationStatus.CreateFromException("Save Configuration Error. ".Add(exp.Message), exp);
            }
        }
    }
}