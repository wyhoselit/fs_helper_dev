using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Windows;
using log4net;
using Nancy;
using Nancy.Bootstrapper;

namespace FsWeb.WebApp.Helpers
{
    public static class NancyModuleHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        
        public static IEnumerable<ModuleRegistration> GetModulesFromPlugins()
        {
            var modules = new List<ModuleRegistration>();
            try
            {
                var fileHelper = new FileHelper();
                var assemblyFiles = fileHelper.GetAllFiles(NancyConfigHelper.GetPluginsPath.GetFileName(), ".dll");

                foreach (var assemblyFile in assemblyFiles)
                {
                    Logger.Debug($"GetModulesFromPlugins: {assemblyFile}");
                    var moduleAssembly = Assembly.LoadFrom(assemblyFile);
                    AppDomainAssemblyTypeScanner.AddAssembliesToScan(moduleAssembly);
                    modules.AddRange(moduleAssembly.GetExportedTypes()
                        .Where(c => c.IsSubclassOf(typeof (NancyModule)) || c.IsAssignableFrom(typeof (NancyModule)))
                        .Select(m => new ModuleRegistration(m)));
                }

                return modules;
            }
            catch (Exception exp)
            {
                Logger.Error("GetModulesFromPlugins: Error", exp);
                return modules;
            }
        }
    }
}