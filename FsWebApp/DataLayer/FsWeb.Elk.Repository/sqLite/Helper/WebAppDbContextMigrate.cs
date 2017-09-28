namespace FsWeb.Elk.Repository.sqLite.Helper
{
    public class WebAppDbContextMigrate
    {
        public static void DbMigrate()
        {
            //lock (CacheLockObject)
            //{
            //    //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
            //    //Logger.Debug("DbMigrate: Called");

            //    var currentVersion = 0;
            //    var schemaInfo = DataContext.SchemaInfoes;
            //    if (schemaInfo.Any())
            //    {
            //        currentVersion = schemaInfo.Max(x => x.Version);
            //    }
            //    var sqliteHelper = new WebAppContextHelper();
            //    Logger.Debug($"Required Database Version: {WebAppContextHelper.RequiredDatabaseVersion}");
            //    while (currentVersion < WebAppContextHelper.RequiredDatabaseVersion)
            //    {
            //        Logger.DebugFormat("DbMigrate: Run current Ver: {0}", currentVersion);
            //        currentVersion++;
            //        foreach (var migration in sqliteHelper.Migrations[currentVersion])
            //        {
            //            try
            //            {
            //                Logger.DebugFormat("DbMigrate: Run Migration: {0}", migration);
            //                DataContext.Database.ExecuteSqlCommand(migration);
            //            }
            //            catch (Exception exp)
            //            {
            //                Logger.Warn("DbMigrate: Run Migration: Error", exp);
            //            }
            //        }
            //        DataContext.SchemaInfoes.Add(new SchemaInfo { Version = currentVersion });
            //        DataContext.SaveChanges();
            //    }

            //    //var tables = DataContext.Database.SqlQuery<string>("SELECT name FROM sqlite_master WHERE type = 'table'");
            //    //Logger.Debug($"All Tables: {tables.ToJson()}");

            //}
        }
    }
}
