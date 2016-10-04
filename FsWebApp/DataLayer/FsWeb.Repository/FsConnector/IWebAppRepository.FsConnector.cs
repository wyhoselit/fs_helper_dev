using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        FsConnectorStateView GetFsConnectorStateView();
    }
}
