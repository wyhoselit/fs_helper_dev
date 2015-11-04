using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Nagios.Model;
using log4net;

namespace FSHelper.Nagios.Repository.Helper
{
    public static class NagiosExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public static NagiosServices ToNagiosServices(this List<NagiosService> nagiosServicesList)
        {
            return new NagiosServices(nagiosServicesList);
        }
    }
}
