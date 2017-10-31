using System.Collections.Generic;
using FsWeb.Models;

namespace FsWeb.Elk.Repository
{
    public partial interface IWebAppElkRepository
    {
        List<FsMenu> SideMenus { get; }
    }
}