using FsDashboard.Model.ViewModel;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        FsConnectorStateView GetFsConnectorStateView();
    }
}