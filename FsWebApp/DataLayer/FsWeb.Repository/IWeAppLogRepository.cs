namespace FsWeb.Repository
{
    #region

    using FsWeb.Models;

    #endregion

    public interface IWeAppLogRepository
    {
        WebAppRepositoryConfig GetRepositoryConfig();
    }
}