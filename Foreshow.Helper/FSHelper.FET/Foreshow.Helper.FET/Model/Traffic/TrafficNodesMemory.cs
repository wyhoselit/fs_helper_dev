// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficNodesMemory.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic nodes memory.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model.Traffic
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    #endregion

    /// <summary>
    /// The traffic nodes memory.
    /// </summary>
    public class TrafficNodesMemory
    {
        /// <summary>
        /// Gets or sets the traffic filter.
        /// </summary>
        public TrafficFilter TrafficFilter { get; set; }

        /// <summary>
        /// Gets or sets the traffic nodes.
        /// </summary>
        public TrafficNodes TrafficNodes { get; set; }
    }

    /// <summary>
    /// The traffic nodes memories.
    /// </summary>
    public class TrafficNodesMemories : List<TrafficNodesMemory>
    {
        // todo: we need save origin traffic for difference trafficNode.
        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficNodesMemories"/> class.
        /// </summary>
        public TrafficNodesMemories()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficNodesMemories"/> class.
        /// </summary>
        /// <param name="nodesMemory">
        /// The nodes memory.
        /// </param>
        public TrafficNodesMemories(params TrafficNodesMemory[] nodesMemory)
        {
            foreach (var trafficNodesMemory in nodesMemory)
            {
                SaveMemory(trafficNodesMemory);
            }
        }

        /// <summary>
        /// The get nodes.
        /// </summary>
        /// <param name="trafficFilter">
        /// The traffic filter.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public TrafficNodes GetNodes(TrafficFilter trafficFilter)
        {
            var memoryNodes = GetMemory(trafficFilter);
            if (memoryNodes.TrafficNodes == null)
            {
                return new TrafficNodes();
            }

            return memoryNodes.TrafficNodes;
        }

        /// <summary>
        /// The get memory.
        /// </summary>
        /// <param name="trafficFiler">
        /// The traffic filer.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodesMemory"/>.
        /// </returns>
        public TrafficNodesMemory GetMemory(TrafficFilter trafficFiler)
        {
            return
                this.Where(f => f.TrafficFilter.Equals(trafficFiler)).DefaultIfEmpty(new TrafficNodesMemory()).First();
        }

        /// <summary>
        /// The save memory.
        /// </summary>
        /// <param name="trafficNodesMemory">
        /// The traffic nodes memory.
        /// </param>
        public void SaveMemory(TrafficNodesMemory trafficNodesMemory)
        {
            var current = GetMemory(trafficNodesMemory.TrafficFilter);
            Remove(current);
            Add(trafficNodesMemory);
        }

        /// <summary>
        /// The save memory.
        /// </summary>
        /// <param name="trafficFilter">
        /// The traffic filter.
        /// </param>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        public void SaveMemory(TrafficFilter trafficFilter, TrafficNodes trafficNodes)
        {
            SaveMemory(new TrafficNodesMemory { TrafficFilter = trafficFilter, TrafficNodes = trafficNodes });
        }
    }
}