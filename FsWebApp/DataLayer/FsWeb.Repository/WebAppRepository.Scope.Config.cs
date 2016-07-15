using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        public List<WebAppRepositoryConfig> GetAllRepositoryConfigsScope()
        {
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.CreateReadOnly())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();

                    var query = dbContext.WebAppRepositoryConfig;
                    return query.ToList();
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllRepositoryConfigsScope Error: ".Add(exp.Message), exp);
                return new List<WebAppRepositoryConfig>();
            }
        }

        public WebAppRepositoryConfig GetRepositoryConfigScope()
        {
            try
            {
                return GetAllRepositoryConfigsScope().First();
            }
            catch (Exception exp)
            {
                Logger.Error("GetRepositoryConfig Error: ".Add(exp.Message), exp);
                return new WebAppRepositoryConfig();
            }
        }


        public OperationStatus SaveWebAppRepositoryConfigScope(WebAppRepositoryConfig webAppRepositoryConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<WebAppDbContext>();


                    //we have only one config.
                    webAppRepositoryConfig.Id = 1;

                    dbContext.WebAppRepositoryConfig.AddOrUpdate(k => k.Id, webAppRepositoryConfig);
                    dbContextScope.SaveChanges();
                    opStatus.Message = "WebApp Config have been saved.";
                    opStatus.Data = webAppRepositoryConfig;
                }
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