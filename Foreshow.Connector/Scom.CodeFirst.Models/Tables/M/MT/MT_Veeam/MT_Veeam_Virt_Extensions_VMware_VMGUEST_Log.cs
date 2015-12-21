namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMGUEST_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMGUEST_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_ipAddresses_E9D5A1E9_C05E_6BDC_11B3_EFCFDE134A80 { get; set; }

        [StringLength(256)]
        public string Post_ipAddresses_E9D5A1E9_C05E_6BDC_11B3_EFCFDE134A80 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_reserved1_B9F1E187_1175_EFC9_D24E_5B3EAD7763AD { get; set; }

        [StringLength(256)]
        public string Post_reserved1_B9F1E187_1175_EFC9_D24E_5B3EAD7763AD { get; set; }

        [StringLength(256)]
        public string Pre_diskIOPSLimit_C69E6C23_3AE6_4C7D_FBCB_286A54F940A7 { get; set; }

        [StringLength(256)]
        public string Post_diskIOPSLimit_C69E6C23_3AE6_4C7D_FBCB_286A54F940A7 { get; set; }

        [StringLength(256)]
        public string Pre_clusterName_BB8D5B51_852D_8872_98B1_2CBC0A7D1930 { get; set; }

        [StringLength(256)]
        public string Post_clusterName_BB8D5B51_852D_8872_98B1_2CBC0A7D1930 { get; set; }

        [StringLength(256)]
        public string Pre_vAppId_43A50FFD_69DD_B910_175A_9FA335459813 { get; set; }

        [StringLength(256)]
        public string Post_vAppId_43A50FFD_69DD_B910_175A_9FA335459813 { get; set; }

        [StringLength(256)]
        public string Pre_memoryLimit_719F3D3F_AE59_BDD3_E904_A08440146EEF { get; set; }

        [StringLength(256)]
        public string Post_memoryLimit_719F3D3F_AE59_BDD3_E904_A08440146EEF { get; set; }

        [StringLength(256)]
        public string Pre_usesDatastores_5D697754_816A_11D5_C6F0_C73ECEFF9BB4 { get; set; }

        [StringLength(256)]
        public string Post_usesDatastores_5D697754_816A_11D5_C6F0_C73ECEFF9BB4 { get; set; }

        [StringLength(256)]
        public string Pre_memoryShares_CFA7FAF7_BF58_46D1_EEDF_6A5940BE0EBB { get; set; }

        [StringLength(256)]
        public string Post_memoryShares_CFA7FAF7_BF58_46D1_EEDF_6A5940BE0EBB { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_1F9B6376_C908_9CE9_F2CA_ADE6C6741793 { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_1F9B6376_C908_9CE9_F2CA_ADE6C6741793 { get; set; }

        [StringLength(256)]
        public string Pre_diskAllocation_2C9103BE_538B_9FAB_3D31_D3EC62125763 { get; set; }

        [StringLength(256)]
        public string Post_diskAllocation_2C9103BE_538B_9FAB_3D31_D3EC62125763 { get; set; }

        [StringLength(256)]
        public string Pre_nworksCollector_5B979C53_7DE0_475E_1E5C_7BDC57286E95 { get; set; }

        [StringLength(256)]
        public string Post_nworksCollector_5B979C53_7DE0_475E_1E5C_7BDC57286E95 { get; set; }

        public int? Pre_memoryConfigMaximum_957D60FF_1441_7734_61DA_69D755BC9C32 { get; set; }

        public int? Post_memoryConfigMaximum_957D60FF_1441_7734_61DA_69D755BC9C32 { get; set; }

        [StringLength(256)]
        public string Pre_custom2_56682A82_A874_CFCC_2286_BC05A8877169 { get; set; }

        [StringLength(256)]
        public string Post_custom2_56682A82_A874_CFCC_2286_BC05A8877169 { get; set; }

        public int? Pre_cpuAllocReservation_243140DE_6B14_2865_0F43_5D196DD9CB28 { get; set; }

        public int? Post_cpuAllocReservation_243140DE_6B14_2865_0F43_5D196DD9CB28 { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_91399CFB_FDD3_A455_6815_3A43D773244C { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_91399CFB_FDD3_A455_6815_3A43D773244C { get; set; }

        [StringLength(256)]
        public string Pre_guestOSFullName_901CC92C_3430_DD40_ED9B_152C65CBD79D { get; set; }

        [StringLength(256)]
        public string Post_guestOSFullName_901CC92C_3430_DD40_ED9B_152C65CBD79D { get; set; }

        [StringLength(256)]
        public string Pre_folderName_C7D3DDA0_E340_8D0F_C1EA_BE0468F35926 { get; set; }

        [StringLength(256)]
        public string Post_folderName_C7D3DDA0_E340_8D0F_C1EA_BE0468F35926 { get; set; }

        [StringLength(256)]
        public string Pre_custom3_97C988FF_BCDF_933A_D1A0_9918CF6C06F3 { get; set; }

        [StringLength(256)]
        public string Post_custom3_97C988FF_BCDF_933A_D1A0_9918CF6C06F3 { get; set; }

        [StringLength(256)]
        public string Pre_monitoringGroup_C0575707_A4D0_B0AA_90FA_4B9CC35D8150 { get; set; }

        [StringLength(256)]
        public string Post_monitoringGroup_C0575707_A4D0_B0AA_90FA_4B9CC35D8150 { get; set; }

        [StringLength(256)]
        public string Pre_id_5030A3CF_0920_8E1E_6AE9_EF3C9CD6136C { get; set; }

        [StringLength(256)]
        public string Post_id_5030A3CF_0920_8E1E_6AE9_EF3C9CD6136C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_diskShares_F48B0D32_9562_D999_8722_48E3470BE693 { get; set; }

        [StringLength(256)]
        public string Post_diskShares_F48B0D32_9562_D999_8722_48E3470BE693 { get; set; }

        public int? Pre_cpuCount_BDB6C26A_E4E3_95DD_D662_34353775C6C4 { get; set; }

        public int? Post_cpuCount_BDB6C26A_E4E3_95DD_D662_34353775C6C4 { get; set; }

        [StringLength(256)]
        public string Pre_vmVersion_995CDB5A_AE21_F9CF_2F6E_CEE0E660121C { get; set; }

        [StringLength(256)]
        public string Post_vmVersion_995CDB5A_AE21_F9CF_2F6E_CEE0E660121C { get; set; }

        [StringLength(256)]
        public string Pre_cpuLimit_5F3AABEA_EC22_0914_5C98_ED3FCA45A4C8 { get; set; }

        [StringLength(256)]
        public string Post_cpuLimit_5F3AABEA_EC22_0914_5C98_ED3FCA45A4C8 { get; set; }

        [StringLength(256)]
        public string Pre_TaskPath_6C638545_A979_746F_327B_9861A90C0BAE { get; set; }

        [StringLength(256)]
        public string Post_TaskPath_6C638545_A979_746F_327B_9861A90C0BAE { get; set; }

        public int? Pre_memoryAllocReservation_9D32A06E_2E9C_3A44_E1D0_FCFDD93EFE03 { get; set; }

        public int? Post_memoryAllocReservation_9D32A06E_2E9C_3A44_E1D0_FCFDD93EFE03 { get; set; }

        [StringLength(256)]
        public string Pre_toolsVersion_6B75C8F9_8517_B5FC_C72E_2832248A29AD { get; set; }

        [StringLength(256)]
        public string Post_toolsVersion_6B75C8F9_8517_B5FC_C72E_2832248A29AD { get; set; }

        [StringLength(256)]
        public string Pre_resourcePoolId_A09E725D_DE0A_1FC1_EFE3_92C8B2725180 { get; set; }

        [StringLength(256)]
        public string Post_resourcePoolId_A09E725D_DE0A_1FC1_EFE3_92C8B2725180 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_reserved2_A7AD9D7B_C90F_3F1B_1BBC_6299A31417F2 { get; set; }

        [StringLength(256)]
        public string Post_reserved2_A7AD9D7B_C90F_3F1B_1BBC_6299A31417F2 { get; set; }

        [StringLength(256)]
        public string Pre_cpuShares_40790E6D_771F_760B_6EAA_45A541EA6B7A { get; set; }

        [StringLength(256)]
        public string Post_cpuShares_40790E6D_771F_760B_6EAA_45A541EA6B7A { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_host_FAF3B8FD_D47F_3BF6_D7DA_F795B96DF3A7 { get; set; }

        [StringLength(256)]
        public string Post_host_FAF3B8FD_D47F_3BF6_D7DA_F795B96DF3A7 { get; set; }

        [StringLength(256)]
        public string Pre_custom1_38D284AB_478A_7408_E84F_CD719D7FB8A5 { get; set; }

        [StringLength(256)]
        public string Post_custom1_38D284AB_478A_7408_E84F_CD719D7FB8A5 { get; set; }

        [StringLength(256)]
        public string Pre_usesNetworks_C9797ED3_24E3_BE99_FD48_F4200B190E2A { get; set; }

        [StringLength(256)]
        public string Post_usesNetworks_C9797ED3_24E3_BE99_FD48_F4200B190E2A { get; set; }

        [StringLength(256)]
        public string Pre_guestHostName_30841B49_C5DC_6131_BBA9_E0001B30F960 { get; set; }

        [StringLength(256)]
        public string Post_guestHostName_30841B49_C5DC_6131_BBA9_E0001B30F960 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
