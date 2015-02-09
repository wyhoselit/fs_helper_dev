using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET
{
    public interface ITrafficRepository
    {
        LogFileConfiguration Configuration { get; }

        List<TrafficGroupIdListView> GetTrafficGroupIdList();
        List<TrafficGroupIdListView> GetTrafficGroupIdList(TrafficFilter trafficFilter);

        List<TrafficGroupView> GetTrafficGroupSummary();
        List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter trafficFilter);

        TrafficNodes GetTrafficNodes();
        TrafficNodes GetTrafficNodes(TrafficFilter trafficFilter);

        TrafficNode GetTrafficSingleNode();
        TrafficNode GetTrafficSingleNode(TrafficFilter filter);
    }
}