using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Repository.Scom.Helpers
{
    using Foreshow.Helper;

    using FsWeb.Models;

    public static class ScomExtensions
    {

        public static string ConfigId(this ScomConnectorConfiguration config)
        {
            return "{0}{1}{2}".FormatString(
                config.ScomDbDataSource, 
                config.ScomDbDatabase, 
                config.ScomDbIntegratedSerurity ? "Integrated" : config.ScomDbUsername );
        }
    }
}
