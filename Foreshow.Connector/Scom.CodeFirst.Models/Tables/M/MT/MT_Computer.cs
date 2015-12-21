namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_Computer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string OrganizationalUnit { get; set; }

        [StringLength(256)]
        public string ActiveDirectoryObjectSid { get; set; }

        public int? PhysicalProcessors { get; set; }

        [StringLength(256)]
        public string NetworkName { get; set; }

        [StringLength(256)]
        public string IPAddress { get; set; }

        [StringLength(256)]
        public string ForestDnsName { get; set; }

        [StringLength(256)]
        public string NetbiosComputerName { get; set; }

        [StringLength(256)]
        public string VirtualMachineName { get; set; }

        public DateTime? LastInventoryDate { get; set; }

        [StringLength(256)]
        public string HostServerName { get; set; }

        public bool? IsVirtualMachine { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string NetbiosDomainName { get; set; }

        public int? LogicalProcessors { get; set; }

        [StringLength(256)]
        public string DNSName { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string DomainDnsName { get; set; }

        [StringLength(256)]
        public string ActiveDirectorySite { get; set; }

        [Required]
        [StringLength(256)]
        public string PrincipalName { get; set; }

        public int? OffsetInMinuteFromGreenwichTime { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
