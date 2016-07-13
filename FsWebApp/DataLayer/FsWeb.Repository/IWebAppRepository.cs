namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    using FsWeb.Models;

    #endregion

    public partial interface IWebAppRepository
    {
        List<WebAppRepositoryConfig> GetAllRepositoryConfigs();

        WebAppRepositoryConfig GetRepositoryConfig();

        WebAppRepositoryConfig Configuration { get; }

        OperationStatus SaveWebAppRepositoryConfig(WebAppRepositoryConfig webAppConfig);
        OperationStatus SaveDbChanges();

        List<WebAppRepositoryConfig> GetAllRepositoryConfigsScope();
        WebAppRepositoryConfig GetRepositoryConfigScope();
        OperationStatus SaveWebAppRepositoryConfigScope(WebAppRepositoryConfig webAppRepositoryConfig);
    }
}