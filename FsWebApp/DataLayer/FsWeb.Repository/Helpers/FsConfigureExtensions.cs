namespace FsWeb.Repository.Helpers
{
    using Foreshow.Helper;

    using FSHelper.Nagios.Model;

    using global::FsDashboard.Repository.Models;

    public static class FsConfigureExtensions
    {
        public static NagiosConfiguration ToNagiosConfiguration(this FsNagiosConfiguration fsNagiosConfig)
        {
            if (fsNagiosConfig.IsNull() || !fsNagiosConfig.IsComplete) return null;
            return new NagiosConfiguration(
                fsNagiosConfig.MysqlServer,
                fsNagiosConfig.MysqlPort,
                fsNagiosConfig.MysqlDatabase,
                fsNagiosConfig.MysqlUsername,
                fsNagiosConfig.MysqlPassword.Decrypt())
                       {
                           CacheDatabaseTime = fsNagiosConfig.CacheDatabaseTime,
                           CacheFolder = fsNagiosConfig.CacheFolder
                       };
        }
    }
}
