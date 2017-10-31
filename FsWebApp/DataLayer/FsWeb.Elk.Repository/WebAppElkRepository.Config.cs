using System.Collections.Generic;
using FsWeb.Models;

namespace FsWeb.Elk.Repository
{
    public partial class WebAppElkRepository
    {
        public List<FsMenu> SideMenus { get; } = new List<FsMenu>();
    }
}