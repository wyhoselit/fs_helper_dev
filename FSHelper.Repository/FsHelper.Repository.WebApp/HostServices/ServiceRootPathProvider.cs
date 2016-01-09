using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FsHelper.Repository.WebApp
{
    using Nancy;
    using Nancy.Hosting.Self;
    using System.IO;
    using System.Reflection;

    using log4net;

    public class ServiceRootPathProvider : IRootPathProvider
    {
        private readonly IRootPathProvider _provider = new FileSystemRootPathProvider();
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public string GetRootPath()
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
            Logger.Debug("Server Root Path: " + rootPath);
            return rootPath;
           }
    }
}
