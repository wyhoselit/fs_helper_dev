using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Helpers
{
    public static class NancyConfigHelper
    {
        public static string GetWebAppDbPath
        {
            get
            {
                return Path.Combine(GetRootPath(), "App_Data", "webAppDb.db");
            }
        }
        public static string GetPluginsPath
        {
            get
            {
                return Path.Combine(GetRootPath(), "Plugins");
            }
        }
        public static string GetRootPath()
        {
            // This is similar to the Self/Wcf Host FileSystemRootPathProvider
            var assembly =
                Assembly.GetEntryAssembly() ??
                Assembly.GetExecutingAssembly();

            var assemblyPath =
                Path.GetDirectoryName(assembly.Location) ??
                Environment.CurrentDirectory;

            // We want to move two directories up (to the project root).
            // Nancy does not allow relative paths for static content,
            // so we make sure we have an absolute path using GetFullPath()
            var rootPath =
                Path.GetFullPath(Path.Combine(assemblyPath));
            //Path.Combine(assemblyPath, "..", "..")
            //Logger.Debug("Server Root Path: " + rootPath);
            return rootPath;
        }


    }
}
