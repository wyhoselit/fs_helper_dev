using System.Reflection;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;
using Nancy;

namespace FsWeb.WebApp.Modules.Zabbix.Admin
{
    public class ZabbixAdminModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static ZabbixAdminModule()
        {
            _menuAdded = false;
        }

        public ZabbixAdminModule(IWebAppRepository webAppRepo)
            : base("/admin/config/zabbix")
        {
            if (!_menuAdded)
            {
                webAppRepo.FsModules.AddModule(webAppRepo.ZabbixModule);
                Logger.Debug("ZabbixModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("Connector", "Zabbix Connector", "/Admin/config/zabbix");
                _menuAdded = true;
            }

            Get["/"] = _ =>
            {
                Logger.Debug($"ZabbixAdminModule: Get/ return zabbixConfig");
                return Negotiate
                    .WithView("zabbixConfig")
                    ;
            };
        }
    }
}