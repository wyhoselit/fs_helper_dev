using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Helper
{
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;

    using log4net;

    public static class ScomExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string GetConfigId(this ScomConfiguration config)
        {
            return "{0}:{1}".FormatString(
                config.ScomDb.DataSource,
                config.ScomDb.Database
                );
        }
    }
}
