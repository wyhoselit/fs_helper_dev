namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Repository.Models;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers;
    using FsWeb.Repository.Helpers.FsDashboard;

    using log4net;

    #endregion

    public class FsDashboardRepository : IFsDashboardRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static IWebAppRepository _webAppRepo;

        private FsDashboardEngine _dashboardEngine;

        public FsDashboardRepository(IWebAppRepository webAppRepo)
        {
            if (webAppRepo.IsNull())
            {
                throw new ArgumentNullException("configuration null?");
            }
            _webAppRepo = webAppRepo;
            _dashboardEngine = new FsDashboardEngine(_webAppRepo);

        }


    }
}