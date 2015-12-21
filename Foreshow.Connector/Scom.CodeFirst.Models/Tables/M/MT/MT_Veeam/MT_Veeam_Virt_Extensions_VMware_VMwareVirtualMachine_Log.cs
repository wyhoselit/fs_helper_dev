namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMwareVirtualMachine_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_GuestOSDNSName_C4F3CB3D_A789_53D5_71B2_403D861E8C36 { get; set; }

        [StringLength(256)]
        public string Post_GuestOSDNSName_C4F3CB3D_A789_53D5_71B2_403D861E8C36 { get; set; }

        public int? Pre_memoryConfigMaximum_9E2D860E_77BB_323B_D896_9729F6DD5E4D { get; set; }

        public int? Post_memoryConfigMaximum_9E2D860E_77BB_323B_D896_9729F6DD5E4D { get; set; }

        [StringLength(256)]
        public string Pre_virtPlatform_6310A595_2A48_8229_E003_7C73528F1ACF { get; set; }

        [StringLength(256)]
        public string Post_virtPlatform_6310A595_2A48_8229_E003_7C73528F1ACF { get; set; }

        [StringLength(256)]
        public string Pre_usesDatastores_EE90366A_0C0A_F989_0058_5E5C404A7D24 { get; set; }

        [StringLength(256)]
        public string Post_usesDatastores_EE90366A_0C0A_F989_0058_5E5C404A7D24 { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_9EA37516_9927_2A43_754B_D740F63CD854 { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_9EA37516_9927_2A43_754B_D740F63CD854 { get; set; }

        [StringLength(256)]
        public string Pre_VMwareBIOSVersion_AACAF4DB_CCF6_DC43_D6B7_62817EDDB7AF { get; set; }

        [StringLength(256)]
        public string Post_VMwareBIOSVersion_AACAF4DB_CCF6_DC43_D6B7_62817EDDB7AF { get; set; }

        [StringLength(256)]
        public string Pre_memoryShares_EA5B8A4C_2E0F_641C_E37C_687834074FA2 { get; set; }

        [StringLength(256)]
        public string Post_memoryShares_EA5B8A4C_2E0F_641C_E37C_687834074FA2 { get; set; }

        [StringLength(256)]
        public string Pre_memoryLimit_0030E060_27D2_B73A_7710_5BBE7C08A0EB { get; set; }

        [StringLength(256)]
        public string Post_memoryLimit_0030E060_27D2_B73A_7710_5BBE7C08A0EB { get; set; }

        [StringLength(256)]
        public string Pre_GuestOSNetBIOSName_2FE6D76F_41B9_91B9_6980_0F55DC309D81 { get; set; }

        [StringLength(256)]
        public string Post_GuestOSNetBIOSName_2FE6D76F_41B9_91B9_6980_0F55DC309D81 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_usesNetworks_290663EA_6E24_C927_F8AB_652EFE755286 { get; set; }

        [StringLength(256)]
        public string Post_usesNetworks_290663EA_6E24_C927_F8AB_652EFE755286 { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_488AC055_1110_C562_BAAD_0CFA5CDCFA10 { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_488AC055_1110_C562_BAAD_0CFA5CDCFA10 { get; set; }

        [StringLength(256)]
        public string Pre_cpuShares_58D996D4_A0AD_8B9F_2478_D3C4D1FC2FE8 { get; set; }

        [StringLength(256)]
        public string Post_cpuShares_58D996D4_A0AD_8B9F_2478_D3C4D1FC2FE8 { get; set; }

        [StringLength(256)]
        public string Pre_folderName_34979CA9_1390_4534_2F26_D4283F5CE957 { get; set; }

        [StringLength(256)]
        public string Post_folderName_34979CA9_1390_4534_2F26_D4283F5CE957 { get; set; }

        public int? Pre_cpuCount_D66BA7A3_2BD7_BA56_913C_1E6DAB613A5E { get; set; }

        public int? Post_cpuCount_D66BA7A3_2BD7_BA56_913C_1E6DAB613A5E { get; set; }

        [StringLength(256)]
        public string Pre_diskShares_80730A25_00D2_C32D_72DD_258F00817A0C { get; set; }

        [StringLength(256)]
        public string Post_diskShares_80730A25_00D2_C32D_72DD_258F00817A0C { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_diskIOPSLimit_C9A848A7_6008_F047_B0DB_0A485116EC3F { get; set; }

        [StringLength(256)]
        public string Post_diskIOPSLimit_C9A848A7_6008_F047_B0DB_0A485116EC3F { get; set; }

        public int? Pre_cpuAllocReservation_2A40C0BD_B5E4_0642_55AC_154F0BFE757B { get; set; }

        public int? Post_cpuAllocReservation_2A40C0BD_B5E4_0642_55AC_154F0BFE757B { get; set; }

        [StringLength(256)]
        public string Pre_cpuLimit_D9CAE63F_1EC5_55D9_B970_B6839447F0D1 { get; set; }

        [StringLength(256)]
        public string Post_cpuLimit_D9CAE63F_1EC5_55D9_B970_B6839447F0D1 { get; set; }

        public int? Pre_memoryAllocReservation_01D9D382_4307_60FE_B2B8_DA837908CBD6 { get; set; }

        public int? Post_memoryAllocReservation_01D9D382_4307_60FE_B2B8_DA837908CBD6 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
