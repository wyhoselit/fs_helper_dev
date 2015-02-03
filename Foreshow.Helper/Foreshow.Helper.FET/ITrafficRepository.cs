using System.Collections.Generic;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.FET.Model.Traffic;

namespace Foreshow.Helper.FET
{
    public interface ITrafficRepository
    {
        LogFileConfiguration Configuration { get; }

        void UpdateTrafficLog(bool async = true);
        
        List<TrafficGroupIDListView> GetTrafficGroupIdList();
        List<TrafficGroupIDListView> GetTrafficGroupIdList(TrafficFilter trafficFilter);

        List<TrafficGroupView> GetTrafficGroupSummary();
        List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter trafficFilter);

        TrafficNodes GetTrafficNodes();
        TrafficNodes GetTrafficNodes(TrafficFilter trafficFilter);
    }
}