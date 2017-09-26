namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;
    using System.Dynamic;
    using System.Threading.Tasks;

    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    #endregion

    public partial interface IWebAppRepository
    {
        OperationStatus SaveElkConfiguration(ElkConfiguration saveConfig);
    }
}