using System.Collections.Generic;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET
{
    public interface ITrafficRepository
    {
        LogFileConfiguration Configuration { get; }

        void UpdateTrafficLog(bool async = true);

        List<TrafficGroupView> GetTrafficGroup();

        List<TrafficGroupIDListView> GetTrafficGroupIdList();
        List<TrafficGroupIDListView> GetTrafficGroupIdList(TrafficFilter trafficFilter);

        List<TrafficGroupIDListView> GetTrafficGroupSummary();
    }
}