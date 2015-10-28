#region

using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    //Todo: better inheredit from TrafficeNode
    [Serializable]
    public class TrafficFilter
    {
        private readonly string _groupId = String.Empty;
        private readonly string _networkNodeId = String.Empty;
        private List<string> _groupIds = new List<string>();
        private List<string> _networkNodeIds = new List<string>();
        private string _splitBy = " ";

        public string NetworkNodeId { get; set; }

        public List<string> NetworkNodeIds
        {
            get { return _networkNodeIds; }
            set { _networkNodeIds = value; }
        }


        public string Group { get; set; }

        public string GroupId { get; set; }

        public List<string> GroupIds
        {
            get { return _groupIds; }
            set { _groupIds = value; }
        }

        public string ResourceDisplaySpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public DateRange TimeRange { get; set; }

        public DoubleRange CpuLoading { get; set; }
        public DoubleRange MemoryLoading { get; set; }

        public DoubleRange InterfaceInboundPPS { get; set; }

        public DoubleRange InterfaceOutboundPPS { get; set; }

        public DoubleRange UniversalInboundErrorPDU { get; set; }

        public DoubleRange UniversalOutboundErrorPDU { get; set; }

        public DoubleRange UniversalThroughputInboundBPS { get; set; }

        public DoubleRange UniversalThroughputOutboundBPS { get; set; }

        public DoubleRange JuniperUtilAvgCpu { get; set; }

        public DoubleRange JuniperUtilAvgMem { get; set; }

        public DoubleRange JuniperFlowsAvgCurrent { get; set; }

        public DateRange RetrievalDateTime { get; set; }

        public string SplitBy
        {
            get { return _splitBy; }
            set { _splitBy = value; }
        }

        protected bool Equals(TrafficFilter other)
        {
            return string.Equals(_groupId, other._groupId, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(_networkNodeId, other._networkNodeId, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(_splitBy, other._splitBy, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(NetworkNodeId, other.NetworkNodeId, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(Group, other.Group, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(GroupId, other.GroupId, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ResourceAPIfStatus, other.ResourceAPIfStatus, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ResourceAPIfType, other.ResourceAPIfType, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ResourceSysName, other.ResourceSysName, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ResourceAPIfName, other.ResourceAPIfName, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ResourceName, other.ResourceName, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(ResourceLabel, other.ResourceLabel, StringComparison.OrdinalIgnoreCase)
                   && Equals(ResourceDisplaySpeed, other.ResourceDisplaySpeed)
                   && Equals(TimeRange, other.TimeRange)
                   && Equals(CpuLoading, other.CpuLoading)
                   && Equals(MemoryLoading, other.MemoryLoading)
                   && Equals(InterfaceInboundPPS, other.InterfaceInboundPPS)
                   && Equals(InterfaceOutboundPPS, other.InterfaceOutboundPPS)
                   && Equals(UniversalInboundErrorPDU, other.UniversalInboundErrorPDU)
                   && Equals(UniversalOutboundErrorPDU, other.UniversalOutboundErrorPDU)
                   && Equals(UniversalThroughputInboundBPS, other.UniversalThroughputInboundBPS)
                   && Equals(UniversalThroughputOutboundBPS, other.UniversalThroughputOutboundBPS)
                   && Equals(JuniperUtilAvgCpu, other.JuniperUtilAvgCpu)
                   && Equals(JuniperUtilAvgMem, other.JuniperUtilAvgMem)
                   && Equals(JuniperFlowsAvgCurrent, other.JuniperFlowsAvgCurrent)
                   && Equals(RetrievalDateTime, other.RetrievalDateTime)
                   && GroupIds.IsEqual(other.GroupIds, StringComparer.OrdinalIgnoreCase)
                   && NetworkNodeIds.IsEqual(other.NetworkNodeIds, StringComparer.OrdinalIgnoreCase)
                ;
        }

        public override int GetHashCode()
        {
            //https://msdn.microsoft.com/en-us/library/bsc2ak47%28v=vs.110%29.aspx?f=255&MSPPError=-2147217396
            unchecked
            {
                var hashCode = (_groupId != null ? _groupId.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (_groupIds != null ? _groupIds.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (_networkNodeId != null ? _networkNodeId.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (_networkNodeIds != null ? _networkNodeIds.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (_splitBy != null ? _splitBy.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (NetworkNodeId != null ? NetworkNodeId.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (Group != null ? Group.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (GroupId != null ? GroupId.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (ResourceDisplaySpeed != null ? ResourceDisplaySpeed.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (ResourceAPIfStatus != null ? ResourceAPIfStatus.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (ResourceAPIfType != null ? ResourceAPIfType.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (ResourceSysName != null ? ResourceSysName.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (ResourceAPIfName != null ? ResourceAPIfName.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (ResourceName != null ? ResourceName.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (ResourceLabel != null ? ResourceLabel.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (TimeRange != null ? TimeRange.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (CpuLoading != null ? CpuLoading.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (MemoryLoading != null ? MemoryLoading.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (InterfaceInboundPPS != null ? InterfaceInboundPPS.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (InterfaceOutboundPPS != null ? InterfaceOutboundPPS.GetHashCode() : 0);
                hashCode = (hashCode*397) ^
                           (UniversalInboundErrorPDU != null ? UniversalInboundErrorPDU.GetHashCode() : 0);
                hashCode = (hashCode*397) ^
                           (UniversalOutboundErrorPDU != null ? UniversalOutboundErrorPDU.GetHashCode() : 0);
                hashCode = (hashCode*397) ^
                           (UniversalThroughputInboundBPS != null ? UniversalThroughputInboundBPS.GetHashCode() : 0);
                hashCode = (hashCode*397) ^
                           (UniversalThroughputOutboundBPS != null ? UniversalThroughputOutboundBPS.GetHashCode() : 0);
                hashCode = (hashCode*397) ^
                           (JuniperUtilAvgCpu != null ? JuniperUtilAvgCpu.GetHashCode() : 0);
                hashCode = (hashCode*397) ^
                           (JuniperUtilAvgMem != null ? JuniperUtilAvgMem.GetHashCode() : 0);
                hashCode = (hashCode*397) ^
                           (JuniperFlowsAvgCurrent != null ? JuniperFlowsAvgCurrent.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (RetrievalDateTime != null ? RetrievalDateTime.GetHashCode() : 0);
                return hashCode;
            }
        }

        public TrafficFilter Clone()
        {
//        http://stackoverflow.com/questions/6569486/creating-a-copy-of-an-object-in-c-sharp
//            http://stackoverflow.com/questions/8568073/make-new-object-from-another-object-without-change-in-new-one-when-i-changed-in
//            return (TrafficFilter) this.MemberwiseClone();
            return this.CreateSerializedCopy();
        }

        public bool IsEmpty()
        {
            return
                Equals(new TrafficFilter())
                ||
                (GroupId.IsEmpty()
                 && NetworkNodeId.IsEmpty()
                 && Group.IsEmpty()
                 && ResourceAPIfStatus.IsEmpty()
                 && ResourceAPIfType.IsEmpty()
                 && ResourceSysName.IsEmpty()
                 && ResourceAPIfName.IsEmpty()
                 && ResourceName.IsEmpty()
                 && ResourceLabel.IsEmpty()
                 && ResourceDisplaySpeed.IsNull()
                 && TimeRange.IsNull()
                 && CpuLoading.IsNull()
                 && MemoryLoading.IsNull()
                 && InterfaceInboundPPS.IsNull()
                 && InterfaceOutboundPPS.IsNull()
                 && UniversalInboundErrorPDU.IsNull()
                 && UniversalOutboundErrorPDU.IsNull()
                 && UniversalThroughputInboundBPS.IsNull()
                 && UniversalThroughputOutboundBPS.IsNull()
                 && JuniperUtilAvgCpu.IsNull()
                 && JuniperUtilAvgMem.IsNull()
                 && JuniperFlowsAvgCurrent.IsNull()
                 && RetrievalDateTime.IsNull()
                 && (GroupIds.IsNull()
                     || !GroupIds.Any())
                 && (NetworkNodeIds.IsNull()
                     || !NetworkNodeIds.Any())
                    )
                ;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((TrafficFilter) obj);
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}