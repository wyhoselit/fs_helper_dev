using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Models
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class MenuItemAttribute : Attribute
    {
        public MenuItemAttribute()
        {
            IsClickable = true;
        }
        public bool IsClickable { get; set; }
        public string Title { get; set; }
        public string Action { get; set; }
        public string CssIcon { get; set; }
        public int Order { get; set; }
        public Type ParentController { get; set; }
    }
}
