using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using log4net;

namespace FsWeb.Elk.Repository.sqLite.Helper
{
    public class WebAppDbContextHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public static int RequiredDatabaseVersion = 1;
        public Dictionary<int, IList<string>> Migrations { get; set; }

        public WebAppDbContextHelper()
        {
            Migrations = new Dictionary<int, IList<string>>();
            RequiredDatabaseVersion = Migrations.Max(k => k.Key);
        }
    }
}
