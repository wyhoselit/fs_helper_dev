using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Models;
using log4net;
using Nancy;

namespace FsWeb.WebApp.Helpers
{
   public  class NancyMenuHelper
    {
        //http://www.codeproject.com/Articles/1130643/Auto-Generate-Menu-from-Controllers-in-ASP-NET-MVC
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public static List<Menu> CreateMenu()
        {
            var menus = new List<Menu>();

            var currentAssembly = Assembly.GetAssembly(typeof(NancyMenuHelper));
            var allModules = currentAssembly.GetTypes().Where(t => t.IsSubclassOf(typeof(NancyModule))).ToList();
            var menuModules = allModules.Where(t => t.GetCustomAttribute<MenuItemAttribute>() != null ||
                                                             t.GetMethods().Any(m => m.GetCustomAttribute<MenuItemAttribute>() != null))
                                                             .ToList();
            var submenuModules = new List<Menu>();
            menuModules.ForEach(module =>
            {
                var navigation = module.GetCustomAttribute<MenuItemAttribute>();
                if (navigation == null) //navigation is set only against actions
                {
                    module.GetMethods().ToList().ForEach(method =>
                    {
                        navigation = method.GetCustomAttribute<MenuItemAttribute>();
                        if (navigation == null) return;
                        //if (!UserHasAccess(method.GetCustomAttribute<AuthorizedRoleAttribute>())) return;
                        Menu actionMenu = CreateAreaMenuItemFromAction(module, method, navigation);
                        menus.Add(actionMenu);
                    });
                    return;
                }

                //if (!UserHasAccess(module.GetCustomAttribute<AuthorizedRoleAttribute>())) return;
                Menu menu = CreateAreaMenuItemFromModule(module, navigation);
                if (navigation.ParentController != null)
                {
                    if (navigation.ParentController.IsSubclassOf(typeof(NancyModule)))
                    {
                        menu.ParentControllerFullName = navigation.ParentController.FullName;
                        submenuModules.Add(menu);
                    }
                }
                menus.Add(menu);
            });
            menus = menus.Except(submenuModules).ToList();
            submenuModules.ForEach(sm =>
            {
                var parentMenu = menus.FirstOrDefault(m => m.ControllerFullName == sm.ParentControllerFullName);
                parentMenu?.SubMenus.Add(new SubMenu() { Name = sm.Name, Url = sm.Url });
            });
            return menus.OrderBy(m => m.Order).ToList();
        }


        private static Menu CreateAreaMenuItemFromModule(Type module, MenuItemAttribute menuItemAttribute)
        {
            string area = GetAreaNameForModule(module);
            var moduleName = module.Name.Replace("Module", "");
            var menu = new Menu()
            {
                Name = menuItemAttribute.Title ?? moduleName,
                ControllerFullName = module.FullName,
                Order = menuItemAttribute.Order,
                CssIcon = menuItemAttribute.CssIcon
            };

            if (menuItemAttribute.IsClickable)
            {
                menu.Url = CreateActionPath(area, moduleName, menuItemAttribute.Action ?? "Index");
            }
            var submenus = new List<SubMenu>(); //The actions under the controller becomes submenu
            module.GetMethods().ToList().ForEach(method =>
            {
                menuItemAttribute = method.GetCustomAttribute<MenuItemAttribute>();
                if (menuItemAttribute == null) return;
                //if (!UserHasAccess(method.GetCustomAttribute<AuthorizedRoleAttribute>())) return;
                var submenu = new SubMenu()
                {

                    Name = menuItemAttribute.Title ?? method.Name,
                    Order = menuItemAttribute.Order,
                    CssIcon = menuItemAttribute.CssIcon

                };
                if (menuItemAttribute.IsClickable)
                {
                    submenu.Url = CreateActionPath(area, moduleName, method.Name);
                }
                submenus.Add(submenu);
            });
            menu.SubMenus = submenus.OrderBy(m => m.Order).ToList();
            return menu;
        }

        private static string CreateActionPath(string area, string module, string action)
        {
            if (string.IsNullOrWhiteSpace(area))
                return $"~/{module}/{action}";
            return $"~/{area}/{module}/{action}";
        }
        //private static bool UserHasAccess(AuthorizedRoleAttribute authorizedRoleAttribute)
        //{
        //    if (authorizedRoleAttribute == null) return true;
        //    //write the right logic here. you may call a backend service to verify
        //    return authorizedRoleAttribute.Role == "Admin";
        //}

        private static Menu CreateAreaMenuItemFromAction(Type module, MethodInfo method, MenuItemAttribute menuItemAttribute)
        {

            string area = GetAreaNameForModule(module);

            var menu = new Menu()
            {
                Name = menuItemAttribute.Title ?? method.Name,
                ControllerFullName = module.FullName,
                Order = menuItemAttribute.Order,
                CssIcon = menuItemAttribute.CssIcon
            };
            if (menuItemAttribute.IsClickable)
            {
                menu.Url = CreateActionPath(area, module.Name.Replace("Controller", ""), method.Name);
            }
            return menu;
        }


        private static string GetAreaNameForModule(Type module)
        {
            var area = "";
            if (string.IsNullOrWhiteSpace(module.Namespace)) return area;
            if (module.Namespace.Contains("Areas"))
            {
                var parts = module.Namespace.Split('.').ToList();
                area = parts[parts.FindLastIndex(n => n.Equals("Areas")) + 1];
            }
            return area;
        }
    }
}
