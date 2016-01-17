namespace FsWeb.Repository
{
    using System.Data.Entity;
    using System.Reflection;

    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;

    using log4net;

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class WebAppDbContext :DbContext
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public WebAppDbContext()
            : base(WebAppRepository.GetSQLiteConnection, true)
        {
            
        }

        public DbSet<WebAppRepositoryConfig> WebAppRepositoryConfig { get; set; };

    }
}
