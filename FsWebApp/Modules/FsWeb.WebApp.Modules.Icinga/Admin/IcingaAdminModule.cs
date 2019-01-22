using System.Reflection;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;
using Nancy;

namespace FsWeb.WebApp.Modules.Icinga.Admin
{
    public class IcingaAdminModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static IcingaAdminModule()
        {
            _menuAdded = false;
        }

        public IcingaAdminModule(IWebAppRepository webAppRepo)
            : base("/admin/config/icinga")
        {
            if (!_menuAdded)
            {
                webAppRepo.FsModules.AddModule(webAppRepo.IcingaModule);
                webAppRepo.SideMenus.AddMenu("Connector", "Icinga Connector", "/Admin/config/icinga");

                _menuAdded = true;
            }

            Get["/"] = _ =>
            {
                Logger.Debug($"IcingaAdminModule: Get/ return icingaConfig");
                return Negotiate
                    .WithView("icingaConfig")
                    ;
            };
        }
    }
}