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
    public class TrafficFilter : TrafficNode
    {
        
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
        /// Gets or sets the time range.
        /// </summary>
        public DateRange TimeRange { get; set; }

        /// <summary>
        /// Gets or sets the cpu loading.
        /// </summary>
        public DoubleRange CpuLoadingRange { get; set; }

        /// <summary>
        /// Gets or sets the memory loading.
        /// </summary>
        public DoubleRange MemoryLoadingRange { get; set; }

        /// <summary>
        /// Gets or sets the interface inbound pps.
        /// </summary>
        public DoubleRange InterfaceInboundPPSRange { get; set; }

        /// <summary>
        /// Gets or sets the interface outbound pps.
        /// </summary>
        public DoubleRange InterfaceOutboundPPSRange { get; set; }

        /// <summary>
        /// Gets or sets the universal inbound error pdu.
        /// </summary>
        public DoubleRange UniversalInboundErrorPDURange { get; set; }

        /// <summary>
        /// Gets or sets the universal outbound error pdu.
        /// </summary>
        public DoubleRange UniversalOutboundErrorPDURange { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput inbound bps.
        /// </summary>
        public DoubleRange UniversalThroughputInboundBPSRange { get; set; }

        /// <summary>
        /// Gets or sets the universal throughput outbound bps.
        /// </summary>
        public DoubleRange UniversalThroughputOutboundBPSRange { get; set; }

        /// <summary>
        /// Gets or sets the juniper util avg cpu.
        /// </summary>
        public DoubleRange JuniperUtilAvgCpuRange { get; set; }

        /// <summary>
        /// Gets or sets the juniper util avg mem.
        /// </summary>
        public DoubleRange JuniperUtilAvgMemRange { get; set; }

        /// <summary>
        /// Gets or sets the juniper flows avg current.
        /// </summary>
        public DoubleRange JuniperFlowsAvgCurrentRange { get; set; }

        /// <summary>
        /// Gets or sets the retrieval date time.
        /// </summary>
        public DateRange RetrievalDateTimeRange { get; set; }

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
            return string.Equals(GroupId, other.GroupId, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(NetworkNodeId, other.NetworkNodeId, StringComparison.OrdinalIgnoreCase)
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
                   && string.Equals(SpecificCiscoRedunMbrMode, other.SpecificCiscoRedunMbrMode, StringComparison.OrdinalIgnoreCase)
                   && Equals(ResourceDisplaySpeed, other.ResourceDisplaySpeed) && Equals(TimeRange, other.TimeRange)
                   && Equals(CpuLoadingRange, other.CpuLoadingRange) && Equals(MemoryLoadingRange, other.MemoryLoadingRange)
                   && Equals(InterfaceInboundPPSRange, other.InterfaceInboundPPSRange)
                   && Equals(InterfaceOutboundPPSRange, other.InterfaceOutboundPPSRange)
                   && Equals(UniversalInboundErrorPDURange, other.UniversalInboundErrorPDURange)
                   && Equals(UniversalOutboundErrorPDURange, other.UniversalOutboundErrorPDURange)
                   && Equals(UniversalThroughputInboundBPSRange, other.UniversalThroughputInboundBPSRange)
                   && Equals(UniversalThroughputOutboundBPSRange, other.UniversalThroughputOutboundBPSRange)
                   && Equals(JuniperUtilAvgCpuRange, other.JuniperUtilAvgCpuRange)
                   && Equals(JuniperUtilAvgMemRange, other.JuniperUtilAvgMemRange)
                   && Equals(JuniperFlowsAvgCurrentRange, other.JuniperFlowsAvgCurrentRange)
                   && Equals(RetrievalDateTimeRange, other.RetrievalDateTimeRange)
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
                var hashCode = GroupId != null ? GroupId.GetHashCode() : 0;
                hashCode = (hashCode * 397) ^ (_groupIds != null ? _groupIds.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (NetworkNodeId != null ? NetworkNodeId.GetHashCode() : 0);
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
                hashCode = (hashCode * 397) ^ (CpuLoadingRange != null ? CpuLoadingRange.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (MemoryLoadingRange != null ? MemoryLoadingRange.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (InterfaceInboundPPSRange != null ? InterfaceInboundPPSRange.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (InterfaceOutboundPPSRange != null ? InterfaceOutboundPPSRange.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (UniversalInboundErrorPDURange != null ? UniversalInboundErrorPDURange.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (UniversalOutboundErrorPDURange != null ? UniversalOutboundErrorPDURange.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (UniversalThroughputInboundBPSRange != null ? UniversalThroughputInboundBPSRange.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (UniversalThroughputOutboundBPSRange != null ? UniversalThroughputOutboundBPSRange.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (JuniperUtilAvgCpuRange != null ? JuniperUtilAvgCpuRange.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (JuniperUtilAvgMemRange != null ? JuniperUtilAvgMemRange.GetHashCode() : 0);
                hashCode = (hashCode * 397)
                           ^ (JuniperFlowsAvgCurrentRange != null ? JuniperFlowsAvgCurrentRange.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (GenericUptime != null ? GenericUptime.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (GenericAdminStatus != null ? GenericAdminStatus.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (SpecificOperStatus != null ? SpecificOperStatus.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (SpecificJuniperReRole != null ? SpecificJuniperReRole.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (SpecificCiscoRedunMbrMode != null ? SpecificCiscoRedunMbrMode.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (RetrievalDateTimeRange != null ? RetrievalDateTimeRange.GetHashCode() : 0);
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
                       && TimeRange.IsNull() && CpuLoadingRange.IsNull() && MemoryLoadingRange.IsNull()
                       && InterfaceInboundPPSRange.IsNull() && InterfaceOutboundPPSRange.IsNull()
                       && UniversalInboundErrorPDURange.IsNull() && UniversalOutboundErrorPDURange.IsNull()
                       && UniversalThroughputInboundBPSRange.IsNull() && UniversalThroughputOutboundBPSRange.IsNull()
                       && JuniperUtilAvgCpuRange.IsNull() && JuniperUtilAvgMemRange.IsNull() && JuniperFlowsAvgCurrentRange.IsNull()
                       && GenericUptime.IsEmpty() && GenericAdminStatus.IsEmpty()
                       && SpecificOperStatus.IsEmpty() && SpecificJuniperReRole.IsEmpty() && SpecificCiscoRedunMbrMode.IsEmpty()
                       && RetrievalDateTimeRange.IsNull() && (GroupIds.IsNull() || !GroupIds.Any())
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