#region

using System;
using System.Collections.Generic;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class TrafficGroupView
    {
        private List<string> _networkNoteList = new List<string>();

        public string Group { get; set; }

        public string GroupId { get; set; }

        public DateTime Time { get; set; }
        public double CpuLoading { get; set; }
        public double MemoryLoading { get; set; }
        public double InterfaceInboundPPS { get; set; }

        public double InterfaceOutboundPPS { get; set; }

        public double UniversalInboundErrorPDU { get; set; }

        public double UniversalOutboundErrorPDU { get; set; }

        public double UniversalThroughputInboundBPS { get; set; }

        public double UniversalThroughputOutboundBPS { get; set; }

        public double JuniperUtilAvgCpu { get; set; }

        public double JuniperUtilAvgMem { get; set; }

        public double JuniperFlowsAvgCurrent { get; set; }

        public SummaryAnalysis SummaryAnalysis { get; set; }

        public List<string> NetworkNodeList
        {
            get { return _networkNoteList; }
            set { _networkNoteList = value; }
        }

        /// <summary>
        ///     Returns a Traffic Group View String.
        /// </summary>
        /// <returns>
        ///     A <see cref="System.String" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var info = "TrafficGroupView Information:".Add(
                "Group: {0}".FormatString(Group),
                "GroupId: {0}".FormatString(GroupId),
                "Number of Nodes: {0}".FormatString(NetworkNodeList.Count),
                "Time: {0}".FormatString(Time.ToString("yyyy-MM-dd HH:mm:ss")),
                "CPU/Memory: {0}/{1}".FormatString(CpuLoading, MemoryLoading),
                "InterfaceIn/OutboundPPS: {0}/{1}".FormatString(InterfaceInboundPPS, InterfaceOutboundPPS),
                "UniversalIn/OutboundErrorPDU: {0}/{1}".FormatString(UniversalInboundErrorPDU, UniversalOutboundErrorPDU),
                "UniversalThroughputIn/OutboundBPS: {0}/{1}".FormatString(UniversalThroughputInboundBPS,
                    UniversalThroughputOutboundBPS),
                "Juniper Util CPU/Memory: {0}/{1}".FormatString(JuniperUtilAvgCpu, JuniperUtilAvgMem),
                "Juniper Flows Current Avg: " + JuniperFlowsAvgCurrent
                );
            return info;
        }
    }
}