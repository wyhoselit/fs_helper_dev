using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET
{
    public interface ITrafficRepository
    {
        LogFileConfiguration Configuration { get; }

        void UpdateTrafficLogsAsync();
        
        List<TrafficGroupIDListView> GetTrafficGroupIdList();
        List<TrafficGroupIDListView> GetTrafficGroupIdList(TrafficFilter trafficFilter);

        List<TrafficGroupView> GetTrafficGroupSummary();
        List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter trafficFilter);

        TrafficNodes GetTrafficNodes();
        TrafficNodes GetTrafficNodes(TrafficFilter trafficFilter);
    }
}