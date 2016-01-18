namespace FsWeb.WebApp.Modules.Helper
{
    using System;
    using System.IO;
    using System.Reflection;

    public static class NancyConfigHelper
    {
        public static string GetWebAppDbPath
        {
            get
            {
                var assembly =
                Assembly.GetEntryAssembly() ??
                Assembly.GetExecutingAssembly();

                var assemblyPath =
                    Path.GetDirectoryName(assembly.Location) ??
                    Environment.CurrentDirectory;

                var rootPath = Path.GetFullPath(Path.Combine(assemblyPath));
                return Path.Combine(rootPath, "App_Data", "webAppDb.db");
            }
        }
    }
}
