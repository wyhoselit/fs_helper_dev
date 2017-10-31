using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsWeb.Models;

namespace FsWeb.Repository.Helpers
{
    public static class WebAppMenusExtensions
    {
        public static List<FsMenu> AddMenu(this List<FsMenu> menus,
            string category, 
            string name, 
            string url, 
            int order = 100, 
            bool active = true,
            string cssIcon = "",
            string auth = "")
        {
            if(menus.IsNull()) menus = new List<FsMenu>();
            if(!menus.Exists(
                m => m.Category == category &&
                          m.Name == name &&
                          m.Url == url
                ))
            {
                menus.Add(
                new FsMenu
                {
                    Category = category,
                    CssIcon = cssIcon,
                    Name = name,
                    Url = url,
                    Active = true,
                    Order = order,
                    Auth = auth
                }
                );
            }
            
            return menus;
        }

        public static List<FsMenu> GetMenuCategory(this List<FsMenu> menus)
        {
            return menus
                .Where(w => w.Active)
                .Distinct()
                .OrderBy(o => o.Order)
                .ThenBy(o => o.Category)
                .GroupBy(g => g.Category).Select(
                c =>
                    new FsMenu
                    {
                        Category = c.Key,
                        CssIcon = c.First().CssIcon,
                        Url = c.First().Url,
                        Menu = c.OrderBy(o => o.Order).ThenBy(o => o.Name).ToList()
                    }
                )
                .ToList();
        }
    }
}