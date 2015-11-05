// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficFilter.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic filter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.Model;

    #endregion

    // Todo: better inheredit from TrafficeNode
    /// <summary>
    /// The traffic filter.
    /// </summary>
    [Serializable]
    public class TrafficFilter
    {
        /// <summary>
        /// The _group id.
        /// </summary>
        private readonly string _groupId = string.Empty;

        /// <summary>
        /// The _network node id.
        /// </summary>
        private readonly string _networkNodeId = string.Empty;

        /// <summary>
        /// The _group ids.
        /// </summary>
        private List<string> _groupIds = new List<string>();

        /// <summary>
        /// The _network node ids.
        /// </summary>
        private List<string> _networkNodeIds = new List<string>();

        /// <summary>
        /// The _split by.
        /// </summary>
        private string _splitBy = " ";

        /// <summary>
        /// Gets or sets the network node id.
        /// </summary>
        public string NetworkNodeId { get; set; }

        /// <summary>
        /// Gets or sets the network node ids.
        /// </summary>
        public List<string> NetworkNodeIds
        {
            get
            {
                return _networkNodeIds;
            }

            set
            {
                _networkNodeIds = value;
            }
        }

        /// <summary>
        /// Gets or sets the group.
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        /// Gets or sets the group id.
        /// </summary>
        public string GroupId { get; set; }

        /// <summary>
        /// Gets or sets the group ids.
        /// </summary>
        public List<string> GroupIds
        {
            get
            {
                return _groupIds;
            }

            set
            {
                _groupIds = value;
            }
        }

        /// <summary>
        /// Gets or sets the resource display speed.
        /// </summary>
        public string ResourceDisplaySpeed { get; set; }

        /// <summary>
        /// Gets or sets the resource ap if status.
        /// </summary>
        public string ResourceAPIfStatus { get; set; }

        /// <summary>
        /// Gets or sets the resource ap if type.
        /// </summary>
        public string ResourceAPIfType { get; set; }

        /// <summary>
        /// Gets or sets the resource sys name.
        /// </summary>
        public string ResourceSysName { get; set; }

        /// <summary>
        /// Gets or sets the resource ap if name.
        /// </summary>
        public string ResourceAPIfName { get; set; }

        /// <summary>
        /// Gets or sets the resource name.
        /// </summary>
        public string ResourceName { get; set; }

        /// <summary>
        /// Gets or sets the resource label.
        /// </summary>
        public string ResourceLabel { get; set; }

        /// <summary>
        /// Gets or sets the time range.
        /// </summary>
        public DateRange TimeRange { get; set; }

        /// <summary>
        /// Gets or sets the cpu loading.
        /// </summary>
        public DoubleRange CpuLoading { get; set; }

        /// <summary>
        /// Gets or sets the memory loading.
        /// </summary>
        public DoubleRange MemoryLoading { get; set; }

        /// <summary>
        /// Gets or sets the interface inbound pps.
        /// </summary>
        public DoubleRange InterfaceInboundPPS { get; set; }

        /// <summary>
        /// Gets or sets the interface outbound pps.
        /// </summary>
        public DoubleRange InterfaceOutboundPPS { get; set; }

        /// <summary>
        /// Gets or sets the universal inbound error pdu.
        /// </summary>
        public DoubleRange UniversalInboundErrorPDU { get; set; }

        /// <summary>
        /// Gets or sets the universal outbound error pdu.
        /// </summary>
        public DoubleRange UniversalOutboundErrorPDU { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput inbound bps.
        /// </summary>
        public DoubleRange UniversalThroughputInboundBPS { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput outbound bps.
        /// </summary>
        public DoubleRange UniversalThroughputOutboundBPS { get; set; }

        /// <summary>
        /// Gets or sets the juniper util avg cpu.
        /// </summary>
        public DoubleRange JuniperUtilAvgCpu { get; set; }

        /// <summary>
        /// Gets or sets the juniper util avg mem.
        /// </summary>
        public DoubleRange JuniperUtilAvgMem { get; set; }

        /// <summary>
        /// Gets or sets the juniper flows avg current.
        /// </summary>
        public DoubleRange JuniperFlowsAvgCurrent { get; set; }

        public string GenericUptime { get; set; }
        public string GenericAdminStatus { get; set; }
        public string SpecificOperStatus { get; set; }
        public string SpecificJuniperReRole { get; set; }

        /// <summary>
        /// Gets or sets the retrieval date time.
        /// </summary>
        public DateRange RetrievalDateTime { get; set; }

        /// <summary>
        /// Gets or sets the split by.
        /// </summary>
        public string SplitBy
        {
            get
            {
                return _splitBy;
            }

            set
            {
                _splitBy = value;
            }
        }

        /// <summary>
        /// The equals.
        /// </summary>
        /// <param name="other">
        /// The other.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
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
                   && string.Equals(GenericUptime, other.GenericUptime, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(GenericAdminStatus, other.GenericAdminStatus, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(SpecificOperStatus, other.SpecificOperStatus, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(SpecificJuniperReRole,other.SpecificJuniperReRole,StringComparison.OrdinalIgnoreCase)
                   && Equals(ResourceDisplaySpeed, other.ResourceDisplaySpeed) && Equals(TimeRange, other.TimeRange)
                   && Equals(CpuLoading, other.CpuLoading) && Equals(MemoryLoading, other.MemoryLoading)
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
                   && NetworkNodeIds.IsEqual(other.NetworkNodeIds, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// The get hash code.
        /// </summary>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public override int GetHashCode()
        {
            // https://msdn.microsoft.com/en-us/library/bsc2ak47%28v=vs.110%29.aspx?f=255&MSPPError=-2147217396
            unchecked
            {
                var hashCode = _groupId != null ? _groupId.GetHashCode() : 0;
                hashCode = (hashCode * 397) ^ (_groupIds != null ? _groupIds.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (_networkNodeId != null ? _networkNodeId.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (_networkNodeIds != null ? _networkNodeIds.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (_splitBy != null ? _splitBy.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (NetworkNodeId != null ? NetworkNodeId.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (Group != null ? Group.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (GroupId != null ? GroupId.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (ResourceDisplaySpeed != null ? ResourceDisplaySpeed.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (ResourceAPIfStatus != null ? ResourceAPIfStatus.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (ResourceAPIfType != null ? ResourceAPIfType.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (ResourceSysName != null ? ResourceSysName.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (ResourceAPIfName != null ? ResourceAPIfName.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (ResourceName != null ? ResourceName.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (ResourceLabel != null ? ResourceLabel.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (TimeRange != null ? TimeRange.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (CpuLoading != null ? CpuLoading.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (MemoryLoading != null ? MemoryLoading.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (InterfaceInboundPPS != null ? InterfaceInboundPPS.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (InterfaceOutboundPPS != null ? InterfaceOutboundPPS.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (UniversalInboundErrorPDU != null ? UniversalInboundErrorPDU.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (UniversalOutboundErrorPDU != null ? UniversalOutboundErrorPDU.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (UniversalThroughputInboundBPS != null ? UniversalThroughputInboundBPS.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (UniversalThroughputOutboundBPS != null ? UniversalThroughputOutboundBPS.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (JuniperUtilAvgCpu != null ? JuniperUtilAvgCpu.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (JuniperUtilAvgMem != null ? JuniperUtilAvgMem.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (JuniperFlowsAvgCurrent != null ? JuniperFlowsAvgCurrent.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (GenericUptime != null ? GenericUptime.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (GenericAdminStatus != null ? GenericAdminStatus.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (SpecificOperStatus != null ? SpecificOperStatus.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (SpecificJuniperReRole != null ? SpecificJuniperReRole.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (RetrievalDateTime != null ? RetrievalDateTime.GetHashCode() : 0);
                return hashCode;
            }
        }

        /// <summary>
        /// The clone.
        /// </summary>
        /// <returns>
        /// The <see cref="TrafficFilter"/>.
        /// </returns>
        public TrafficFilter Clone()
        {
            // http://stackoverflow.com/questions/6569486/creating-a-copy-of-an-object-in-c-sharp
            // http://stackoverflow.com/questions/8568073/make-new-object-from-another-object-without-change-in-new-one-when-i-changed-in
            // return (TrafficFilter) this.MemberwiseClone();
            return this.CreateSerializedCopy();
        }

        /// <summary>
        /// The is empty.
        /// </summary>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool IsEmpty()
        {
            return Equals(new TrafficFilter())
                   || (GroupId.IsEmpty() && NetworkNodeId.IsEmpty() && Group.IsEmpty() && ResourceAPIfStatus.IsEmpty()
                       && ResourceAPIfType.IsEmpty() && ResourceSysName.IsEmpty() && ResourceAPIfName.IsEmpty()
                       && ResourceName.IsEmpty() && ResourceLabel.IsEmpty() && ResourceDisplaySpeed.IsNull()
                       && TimeRange.IsNull() && CpuLoading.IsNull() && MemoryLoading.IsNull()
                       && InterfaceInboundPPS.IsNull() && InterfaceOutboundPPS.IsNull()
                       && UniversalInboundErrorPDU.IsNull() && UniversalOutboundErrorPDU.IsNull()
                       && UniversalThroughputInboundBPS.IsNull() && UniversalThroughputOutboundBPS.IsNull()
                       && JuniperUtilAvgCpu.IsNull() && JuniperUtilAvgMem.IsNull() && JuniperFlowsAvgCurrent.IsNull()
                       && GenericUptime.IsEmpty() && GenericAdminStatus.IsEmpty()
                       && SpecificOperStatus.IsEmpty() && SpecificJuniperReRole.IsEmpty()
                       && RetrievalDateTime.IsNull() && (GroupIds.IsNull() || !GroupIds.Any())
                       && (NetworkNodeIds.IsNull() || !NetworkNodeIds.Any()));
        }

        /// <summary>
        /// The equals.
        /// </summary>
        /// <param name="obj">
        /// The obj.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj.GetType() != GetType())
            {
                return false;
            }

            return Equals((TrafficFilter)obj);
        }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}