using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper
{
    using System.Reflection;

    using log4net;

    public static class FsHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static IEnumerable<T> EnumGetValues<T>()
        {
            return Enum.GetValues(typeof(T)).Cast<T>();
        } 

    }
}
