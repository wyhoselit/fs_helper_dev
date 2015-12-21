namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_Computer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_OrganizationalUnit { get; set; }

        [StringLength(256)]
        public string Post_OrganizationalUnit { get; set; }

        [StringLength(256)]
        public string Pre_ActiveDirectoryObjectSid { get; set; }

        [StringLength(256)]
        public string Post_ActiveDirectoryObjectSid { get; set; }

        public int? Pre_PhysicalProcessors { get; set; }

        public int? Post_PhysicalProcessors { get; set; }

        [StringLength(256)]
        public string Pre_NetworkName { get; set; }

        [StringLength(256)]
        public string Post_NetworkName { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress { get; set; }

        [StringLength(256)]
        public string Post_IPAddress { get; set; }

        [StringLength(256)]
        public string Pre_ForestDnsName { get; set; }

        [StringLength(256)]
        public string Post_ForestDnsName { get; set; }

        [StringLength(256)]
        public string Pre_NetbiosComputerName { get; set; }

        [StringLength(256)]
        public string Post_NetbiosComputerName { get; set; }

        [StringLength(256)]
        public string Pre_VirtualMachineName { get; set; }

        [StringLength(256)]
        public string Post_VirtualMachineName { get; set; }

        public DateTime? Pre_LastInventoryDate { get; set; }

        public DateTime? Post_LastInventoryDate { get; set; }

        [StringLength(256)]
        public string Pre_HostServerName { get; set; }

        [StringLength(256)]
        public string Post_HostServerName { get; set; }

        public bool? Pre_IsVirtualMachine { get; set; }

        public bool? Post_IsVirtualMachine { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_NetbiosDomainName { get; set; }

        [StringLength(256)]
        public string Post_NetbiosDomainName { get; set; }

        public int? Pre_LogicalProcessors { get; set; }

        public int? Post_LogicalProcessors { get; set; }

        [StringLength(256)]
        public string Pre_DNSName { get; set; }

        [StringLength(256)]
        public string Post_DNSName { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DomainDnsName { get; set; }

        [StringLength(256)]
        public string Post_DomainDnsName { get; set; }

        [StringLength(256)]
        public string Pre_ActiveDirectorySite { get; set; }

        [StringLength(256)]
        public string Post_ActiveDirectorySite { get; set; }

        [StringLength(256)]
        public string Pre_PrincipalName { get; set; }

        [StringLength(256)]
        public string Post_PrincipalName { get; set; }

        public int? Pre_OffsetInMinuteFromGreenwichTime { get; set; }

        public int? Post_OffsetInMinuteFromGreenwichTime { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
