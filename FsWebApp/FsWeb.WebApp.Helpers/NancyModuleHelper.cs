using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Windows;
using log4net;
using Nancy;
using Nancy.Bootstrapper;
using Nancy.TinyIoc;

namespace FsWeb.WebApp.Helpers
{
    public static class NancyModuleHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static List<Assembly> _pluginsAssemblies;

        public static IEnumerable<TypeRegistration> GetPluginRegistrations()
        {

            var typeRegistration = new List<TypeRegistration>();
            try
            {
                //var implementors = new List<IRegistrations>();
                var plugins = LoadPluginsAssemblies();
                if (plugins == null) return typeRegistration;
                foreach (var plugin in plugins.Distinct())
                {
                    try
                    {
                        plugin.GetTypes()
                            .Where(t => t != typeof (IRegistrations) && typeof (IRegistrations).IsAssignableFrom(t))
                            .ToList()
                            .ForEach(x =>
                            {
                                //implementors.Add((IRegistrations) Activator.CreateInstance(x));
                                var reg = (IRegistrations) Activator.CreateInstance(x);

                                typeRegistration.AddRange(reg.TypeRegistrations
                                    .ToList());
                                
                                    
                            }
                            )
                            ;
                    }
                    catch (Exception exp)
                    {
                        Logger.Error("AddTypeRegistrations Error:", exp);
                        continue;
                    }
                }
                return typeRegistration;
                //http://stackoverflow.com/questions/25941065/finding-objects-that-implement-interface-from-loaded-assembly-how-to-compare-ty
                //http://stackoverflow.com/questions/32247469/nancy-ioc-per-request-auto-registration
                //http://stackoverflow.com/questions/24476964/configure-nancyfx-dependency-injection-at-runtime

                //foreach (var assemblyClass in assemblyClasses)
                //{
                //    var t = assemblyClass.GetInterfaces();
                //    fore
                //}

                //    currentAssembly.GetTypes()
                //.Where(t => t != typeof(T) && typeof(T).IsAssignableFrom(t))
                //.ToList()
                //.ForEach(x => implementors.Add((T)Activator.CreateInstance(x)));

                //    var assemblyClasses = currentAssembly
                //        .GetTypes()
                //        .Where(t => t.IsClass);
                //    foreach (var assemblyClass in assemblyClasses)
                //    {
                //        var interfaces = assemblyClass.GetInterfaces();
                //        if (interfaces.Count() == 1)
                //        {
                //            Logger.Debug($"RegisterPlugins: Register {interfaces[0]} :class {assemblyClass}");
                //            container.Register(interfaces[0], assemblyClass);
                //        }
                //    }


                //foreach (var registrationse in implementors)
                //{
                //    registrationse.TypeRegistrations
                //        .ToList()
                //        .ForEach(x =>
                //        container.Register(x.RegistrationType)
                //        );
                //}
            }
            catch (Exception exp)
            {
                Logger.Error("RegisterPlugins Error:", exp);
                return typeRegistration;
            }
        }

        public static List<Assembly> LoadPluginsAssemblies()
        {
            if (_pluginsAssemblies.IsNotNull() && _pluginsAssemblies.Any()) return _pluginsAssemblies;

            _pluginsAssemblies = new List<Assembly>();
            try
            {
                var fileHelper = new FileHelper();
                var assemblyFiles = fileHelper.GetAllFiles(NancyConfigHelper.GetPluginsPath.GetFileName(), ".dll");
                foreach (var assemblyFile in assemblyFiles)
                {
                    try
                    {
                        var moduleAssembly = Assembly.LoadFrom(assemblyFile);
                        AppDomainAssemblyTypeScanner.AddAssembliesToScan(moduleAssembly);
                        _pluginsAssemblies.Add(moduleAssembly);
                    }
                    catch (Exception exp)
                    {
                        Logger.Error($"LoadPluginsAssemblies: cannot Load {assemblyFile}");
                    }
                }
                return _pluginsAssemblies;
            }
            catch (Exception exp)
            {
                Logger.Error($"LoadPluginsAssemblies Error", exp);
            }
            return _pluginsAssemblies;
        }

        public static IEnumerable<ModuleRegistration> GetModulesFromPlugins()
        {
            var modules = new List<ModuleRegistration>();
            try
            {
                var plugins = LoadPluginsAssemblies();
                if (plugins == null) return modules;

                foreach (var assembly in plugins)
                {
                    Logger.Debug($"GetModulesFromPlugins: {assembly.FullName}");

                    modules.AddRange(assembly.GetExportedTypes()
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