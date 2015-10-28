#region

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;

#endregion

namespace Foreshow.Helper.FET
{
    public interface ITrafficRepository
    {
        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        /// <value>The configuration.</value>
        LogFileConfiguration Configuration { get; }

        /// <summary>
        ///     Gets the single traffic groupId with Nodes by groupId.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>TrafficGroupIdListView.</returns>
        TrafficGroupIdListView GetTrafficGroupIdSingle(string groupId);

        /// <summary>
        ///     Gets the single traffic groupId with Nodes by TrafficFilter.
        /// </summary>
        /// <param name="trafficFilter">The traffic filter.</param>
        /// <returns>TrafficGroupIdListView.</returns>
        TrafficGroupIdListView GetTrafficGroupIdSingle(TrafficFilter trafficFilter);

        /// <summary>
        ///     Gets  All Traffic groupId with Nodes.
        /// </summary>
        /// <returns>List&lt;TrafficGroupIdListView&gt;.</returns>
        List<TrafficGroupIdListView> GetTrafficGroupIdList();

        /// <summary>
        ///     Gets the traffic group identifier list.
        /// </summary>
        /// <param name="trafficFilter">The traffic filter.</param>
        /// <returns>List&lt;TrafficGroupIdListView&gt;.</returns>
        List<TrafficGroupIdListView> GetTrafficGroupIdList(TrafficFilter trafficFilter);

        /// <summary>
        ///     Gets the traffic group summary single.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>TrafficGroupView.</returns>
        TrafficGroupView GetTrafficGroupSummarySingle(string groupId);

        /// <summary>
        ///     Gets the traffic group summary single.
        /// </summary>
        /// <param name="trafficFilter">The traffic filter.</param>
        /// <returns>TrafficGroupView.</returns>
        TrafficGroupView GetTrafficGroupSummarySingle(TrafficFilter trafficFilter);

        /// <summary>
        ///     Gets the traffic group summary.
        /// </summary>
        /// <returns>List&lt;TrafficGroupView&gt;.</returns>
        List<TrafficGroupView> GetTrafficGroupSummary();

        /// <summary>
        ///     Gets the traffic group summary.
        /// </summary>
        /// <param name="trafficFilter">The traffic filter.</param>
        /// <returns>List&lt;TrafficGroupView&gt;.</returns>
        List<TrafficGroupView> GetTrafficGroupSummary(TrafficFilter trafficFilter);

        /// <summary>
        ///     Gets the traffic nodes.
        /// </summary>
        /// <returns>TrafficNodes.</returns>
        TrafficNodes GetTrafficNodes();

        /// <summary>
        ///     Gets the traffic nodes.
        /// </summary>
        /// <param name="trafficFilter">The traffic filter.</param>
        /// <returns>TrafficNodes.</returns>
        TrafficNodes GetTrafficNodes(TrafficFilter trafficFilter);

        TrafficNodes GetInCompleteNodes();
        TrafficNodes GetInCompleteNodes(TrafficFilter trafficFilter);

        /// <summary>
        ///     Gets the traffic single node.
        /// </summary>
        /// <param name="networkNodeId">The network NodeId.</param>
        /// <returns>First of TrafficNode.</returns>
        TrafficNode GetTrafficNodeSingle(string networkNodeId);

        /// <summary>
        ///     Gets the traffic single node.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>TrafficNode.</returns>
        TrafficNode GetTrafficNodeSingle(TrafficFilter filter);

        string CleanLogFolder();

        [Obsolete]
        Task<TrafficNodes> UpdateTrafficLogsAsync();

        void UpdateTrafficRawLog(bool async = true);

        /// <summary>
        ///     Please Use UpdateRawLog Updates the traffic raw log.
        /// </summary>
        [Obsolete]
        void UpdateTrafficRawLog();

        /// <summary>
        ///     Updates the raw log.
        /// </summary>
        void UpdateRawLog();
    }
}