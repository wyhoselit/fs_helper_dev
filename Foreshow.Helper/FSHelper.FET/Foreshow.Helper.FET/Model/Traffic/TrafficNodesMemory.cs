#region

using System.Collections.Generic;
using System.Linq;

#endregion

namespace Foreshow.Helper.FET.Model.Traffic
{
    public class TrafficNodesMemory
    {
        public TrafficFilter TrafficFilter { get; set; }
        public TrafficNodes TrafficNodes { get; set; }
    }

    public class TrafficNodesMemories : List<TrafficNodesMemory>
    {
        //todo: we need save origin traffic for difference trafficNode.
        public TrafficNodesMemories()
        {
        }

        public TrafficNodesMemories(params TrafficNodesMemory[] nodesMemory)
        {
            foreach (var trafficNodesMemory in nodesMemory)
            {
                SaveMemory(trafficNodesMemory);
            }
        }

        public TrafficNodes GetNodes(TrafficFilter trafficFilter)
        {
            var memoryNodes = GetMemory(trafficFilter);
            if (memoryNodes.TrafficNodes == null) return new TrafficNodes();
            return memoryNodes.TrafficNodes;
        }

        public TrafficNodesMemory GetMemory(TrafficFilter trafficFiler)
        {
            return this.Where(
                f => f.TrafficFilter.Equals(trafficFiler))
                .DefaultIfEmpty(new TrafficNodesMemory())
                .First()
                ;
        }

        public void SaveMemory(TrafficNodesMemory trafficNodesMemory)
        {
            var current = GetMemory(trafficNodesMemory.TrafficFilter);
            Remove(current);
            Add(trafficNodesMemory);
        }

        public void SaveMemory(TrafficFilter trafficFilter, TrafficNodes trafficNodes)
        {
            SaveMemory(
                new TrafficNodesMemory
                {
                    TrafficFilter = trafficFilter,
                    TrafficNodes = trafficNodes
                }
                );
        }
    }
}