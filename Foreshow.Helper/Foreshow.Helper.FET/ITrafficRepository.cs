using Foreshow.Helper.FET.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET
{
    public interface ITrafficRepository
    {
        LogFileConfiguration Configuration { get;  }
        void UpdateTrafficLog(bool async = true);
        List<TrafficGroupView> GetTrafficGroup();
        List<TrafficGroupIDListView> GetTrafficGroupIDList();
        List<TrafficGroupIDListView> GetTrafficGroupSummary();
    }
}
