using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FSPSHelper
{
    public partial class RestHelper
    {
        public readonly ConcurrentDictionary<string, string> _restHelperCache = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
        public readonly ConcurrentDictionary<string,bool> _restHelperRunningList = new ConcurrentDictionary<string, bool>(StringComparer.Ordinal);

        public void CacheUrlClena()
        {
            _restHelperCache.Clear();
        }

    }
}
