using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET
{
    public interface ITrafficRepository
    {
        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <value>The configuration.</value>
        LogFileConfiguration Configuration { get; }

        /// <summary>
        /// Gets the traffic group identifier list.
        /// </summary>
        /// <returns>List&lt;TrafficGroupIdListView&gt;.</returns>
        List<TrafficGroupIdListView> GetTrafficGroupIdList();
        /// <summary>
        /// Gets the traffic group identifier list.
        /// </summary>
        /// <param name="trafficFilter">The traffic filter.</param>
        /// <returns>List&lt;TrafficGroupIdListView&gt;.</returns>
        List<TrafficGroupIdListView> GetTrafficGroupIdList(TrafficFilter trafficFilter);

        /// <summary>
        /// Gets the traffic group summary.
        /// </summary>
        /// <returns>List&lt;TrafficGroupView&gt;.</returns>
        List<TrafficGroupView> GetTrafficGroupSummary();
        /// <summary>
        /// Gets the traffic group summary.
        /// </summary>
        /// <param name="trafficFilter">The traffic filter.</param>
        /// <returns>List&lt;TrafficGroupView&gt;.</returns>
        List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter trafficFilter);

        /// <summary>
        /// Gets the traffic nodes.
        /// </summary>
        /// <returns>TrafficNodes.</returns>
        TrafficNodes GetTrafficNodes();
        /// <summary>
        /// Gets the traffic nodes.
        /// </summary>
        /// <param name="trafficFilter">The traffic filter.</param>
        /// <returns>TrafficNodes.</returns>
        TrafficNodes GetTrafficNodes(TrafficFilter trafficFilter);

        /// <summary>
        /// Gets the traffic single node.
        /// </summary>
        /// <param name="networkNodeId">The network NodeId.</param>
        /// <returns>First of TrafficNode.</returns>
        TrafficNode GetTrafficSingleNode(string networkNodeId);
        /// <summary>
        /// Gets the traffic single node.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>TrafficNode.</returns>
        TrafficNode GetTrafficSingleNode(TrafficFilter filter);
    }
}