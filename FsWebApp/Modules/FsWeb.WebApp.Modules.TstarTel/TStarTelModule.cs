using Nancy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;

namespace FsWeb.WebApp.Modules.TstarTel
{
    public class TStarTelModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        static TStarTelModule()
        {
            _menuAdded = false;
        }

        public TStarTelModule(IWebAppRepository webAppRepo)
            : base("/tstartel")
        {
            if (!_menuAdded)
            {
                //Logger.Debug("TStarTelModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("TstarTel", "Sdata", "/sdata/tstartel");
                _menuAdded = true;
            }
            Get["/"] = _ =>
            {
                //twmRepo.GetRepoConfig();
                return Negotiate
                    .WithView("index")
                    ;
            };
        }
    }
}
