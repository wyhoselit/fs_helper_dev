using System.Collections.Generic;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{

    #region

    #endregion

    public partial interface IWebAppRepository
    {
        List<FsModule> FsModules { get; }

        WebAppRepositoryConfig Configuration { get; }
        List<FsMenu> SideMenus { get; }
        ICache CacheData { get; }
        List<WebAppRepositoryConfig> GetAllRepositoryConfigs();
        WebAppRepositoryConfig GetRepositoryConfig();
        OperationStatus SaveWebAppRepositoryConfig(WebAppRepositoryConfig webAppConfig);
        OperationStatus SaveDbChanges(bool submitChanges = true);
        List<WebAppRepositoryConfig> GetAllRepositoryConfigsScope();
        WebAppRepositoryConfig GetRepositoryConfigScope();
        OperationStatus SaveWebAppRepositoryConfigScope(WebAppRepositoryConfig webAppRepositoryConfig);
    }
}