using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Models
{
    public class Menu
    {
        public Menu()
        {
            SubMenus = new List<SubMenu>();
        }

        public Menu(string category, string name, string url)
        {
            Category = category;
            Name = name;
            Url = url;
        }
        public string Name { get; set; }
        public string CssIcon { get; set; }
        public string Url { get; set; }
        public List<SubMenu> SubMenus { get; set; }
        public string Category { get; set; }
        public int Order { get; set; }
    }
}
