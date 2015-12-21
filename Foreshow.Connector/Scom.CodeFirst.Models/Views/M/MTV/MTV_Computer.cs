namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MTV_Computer
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string ActiveDirectoryObjectSid { get; set; }

        [StringLength(256)]
        public string ActiveDirectorySite { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string DNSName { get; set; }

        [StringLength(256)]
        public string DomainDnsName { get; set; }

        [StringLength(256)]
        public string ForestDnsName { get; set; }

        [StringLength(256)]
        public string HostServerName { get; set; }

        [StringLength(256)]
        public string IPAddress { get; set; }

        public bool? IsVirtualMachine { get; set; }

        public DateTime? LastInventoryDate { get; set; }

        public int? LogicalProcessors { get; set; }

        [StringLength(256)]
        public string NetbiosComputerName { get; set; }

        [StringLength(256)]
        public string NetbiosDomainName { get; set; }

        [StringLength(256)]
        public string NetworkName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? OffsetInMinuteFromGreenwichTime { get; set; }

        [StringLength(256)]
        public string OrganizationalUnit { get; set; }

        public int? PhysicalProcessors { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string PrincipalName { get; set; }

        [StringLength(256)]
        public string VirtualMachineName { get; set; }

        public bool? IsVirtualNode_B880813A_A3C6_D422_463E_E5739F81BDCA { get; set; }

        public bool? HasSMASHDevice_C11E60C1_EAD9_0491_A274_86B937C23DA2 { get; set; }

        [StringLength(256)]
        public string SmashDeviceState_F8ED1029_7A9B_5AB4_05AE_73CB04501BD7 { get; set; }

        [StringLength(256)]
        public string UUID_7B942AFC_EC82_56EA_7CD5_8207C79342A1 { get; set; }

        [StringLength(256)]
        public string InstallDirectory_E2B8C073_9B17_6C3F_7B57_D4C10C9CA56D { get; set; }

        public bool? EnableNetBIOS_6A92EC29_89D6_4519_1444_A3BC303EFB8C { get; set; }

        [StringLength(256)]
        public string GroupName_88434F40_1728_D52D_B5CC_3CDF3776BC3F { get; set; }

        [StringLength(256)]
        public string Network_2ED127B6_6D37_1B0D_1BFE_372E8684E73A { get; set; }

        public bool? ProxyingEnabled_9C238728_9341_7F77_8AF9_C9218C44069A { get; set; }

        [StringLength(256)]
        public string SubnetMask_D9D0A1A5_BCBF_33B5_37CE_A0825F51FF88 { get; set; }

        [StringLength(256)]
        public string InstallType_5DB9F8C8_6206_8822_86C1_3DB1FC6E77DD { get; set; }

        [StringLength(256)]
        public string InstallType_3C1BB00E_3184_F081_1E1F_1B41A54D11BB { get; set; }
    }
}
