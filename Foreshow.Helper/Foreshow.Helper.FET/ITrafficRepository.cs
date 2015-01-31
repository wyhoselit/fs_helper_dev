using Foreshow.Helper.FET.Model;
using System.Collections.Generic;

namespace Foreshow.Helper.FET
{
    public interface ITrafficRepository
    {
        LogFileConfiguration Configuration { get; }

        void UpdateTrafficLog(bool async = true);

        List<TrafficGroupView> GetTrafficGroup();

        List<TrafficGroupIDListView> GetTrafficGroupIDList();

        List<TrafficGroupIDListView> GetTrafficGroupSummary();
    }
}