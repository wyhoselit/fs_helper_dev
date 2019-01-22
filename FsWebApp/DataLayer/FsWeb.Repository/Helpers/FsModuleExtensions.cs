using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsWeb.Models;

namespace FsWeb.Repository.Helpers
{
    public static class FsModuleExtensions
    {
        public static List<FsModule> AddModule(this List<FsModule> modules, string moduleName, bool isEnabled = true)
        {
            if (modules.IsNull()) modules = new List<FsModule>();
            if (!modules.Exists(
                m => m.ModuleName == moduleName
                ))
            {
                modules.Add(
                    new FsModule
                    {
                        ModuleName = moduleName,
                        IsEnabled = isEnabled
                    }
                    );
            }
            else
            {
                modules.Where(w => w.ModuleName == moduleName).Select(s =>
                {
                    s.IsEnabled = isEnabled;
                    return s;
                }).ToList();
            }

            return modules;
        }
    }
}