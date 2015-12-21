namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMGUEST$Template_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMGUEST_Template_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_usesDatastores_54A2B490_2CED_B017_D6F4_E7F8A7A62324 { get; set; }

        [StringLength(256)]
        public string Post_usesDatastores_54A2B490_2CED_B017_D6F4_E7F8A7A62324 { get; set; }

        [StringLength(256)]
        public string Pre_cpuShares_0537AED0_33E9_7BE9_61E2_CB6F4E27AF2D { get; set; }

        [StringLength(256)]
        public string Post_cpuShares_0537AED0_33E9_7BE9_61E2_CB6F4E27AF2D { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_cpuCount_6F8E957D_1BD5_52F6_1375_AB9AA8DD1405 { get; set; }

        public int? Post_cpuCount_6F8E957D_1BD5_52F6_1375_AB9AA8DD1405 { get; set; }

        [StringLength(256)]
        public string Pre_clusterName_11C6FD4F_053C_65E2_65C8_8FC65506AEBB { get; set; }

        [StringLength(256)]
        public string Post_clusterName_11C6FD4F_053C_65E2_65C8_8FC65506AEBB { get; set; }

        [StringLength(256)]
        public string Pre_guestOSFullName_BD8DB051_2E5C_B792_AD90_E5F910B0B5F4 { get; set; }

        [StringLength(256)]
        public string Post_guestOSFullName_BD8DB051_2E5C_B792_AD90_E5F910B0B5F4 { get; set; }

        [StringLength(256)]
        public string Pre_custom2_F0EC47DB_65BC_785F_6A93_FFDEF43E4688 { get; set; }

        [StringLength(256)]
        public string Post_custom2_F0EC47DB_65BC_785F_6A93_FFDEF43E4688 { get; set; }

        public int? Pre_memoryAllocReservation_96F0722A_2F19_1432_07B7_A8109B128F99 { get; set; }

        public int? Post_memoryAllocReservation_96F0722A_2F19_1432_07B7_A8109B128F99 { get; set; }

        [StringLength(256)]
        public string Pre_nworksCollector_E0B129E5_C8B9_445D_40DE_ACB3B3BC5192 { get; set; }

        [StringLength(256)]
        public string Post_nworksCollector_E0B129E5_C8B9_445D_40DE_ACB3B3BC5192 { get; set; }

        public int? Pre_cpuAllocReservation_6186C676_F5AC_FF00_9999_A51179141606 { get; set; }

        public int? Post_cpuAllocReservation_6186C676_F5AC_FF00_9999_A51179141606 { get; set; }

        [StringLength(256)]
        public string Pre_custom3_1E0796F2_DF50_D2BD_E635_C4CF1C4AE33C { get; set; }

        [StringLength(256)]
        public string Post_custom3_1E0796F2_DF50_D2BD_E635_C4CF1C4AE33C { get; set; }

        [StringLength(256)]
        public string Pre_custom1_E583421A_57A2_50F3_5275_3C309E4A49F0 { get; set; }

        [StringLength(256)]
        public string Post_custom1_E583421A_57A2_50F3_5275_3C309E4A49F0 { get; set; }

        [StringLength(256)]
        public string Pre_memoryLimit_AABD10AD_29C2_5D3D_8A67_64A28FC94996 { get; set; }

        [StringLength(256)]
        public string Post_memoryLimit_AABD10AD_29C2_5D3D_8A67_64A28FC94996 { get; set; }

        [StringLength(256)]
        public string Pre_diskIOPSLimit_E2BFF1E4_71E4_BC35_5961_A7C6691238EE { get; set; }

        [StringLength(256)]
        public string Post_diskIOPSLimit_E2BFF1E4_71E4_BC35_5961_A7C6691238EE { get; set; }

        [StringLength(256)]
        public string Pre_memoryShares_1921BF15_3240_E676_44F8_EBBA05568326 { get; set; }

        [StringLength(256)]
        public string Post_memoryShares_1921BF15_3240_E676_44F8_EBBA05568326 { get; set; }

        [StringLength(256)]
        public string Pre_reserved1_614A925F_8C37_EFFA_52FA_B84D7D494661 { get; set; }

        [StringLength(256)]
        public string Post_reserved1_614A925F_8C37_EFFA_52FA_B84D7D494661 { get; set; }

        public int? Pre_memoryConfigMaximum_DE7FF15A_B451_E190_3104_CB549830D015 { get; set; }

        public int? Post_memoryConfigMaximum_DE7FF15A_B451_E190_3104_CB549830D015 { get; set; }

        [StringLength(255)]
        public string Pre_diskAllocation_4331D2E0_8B07_DE22_EB86_121FC04E70D1 { get; set; }

        [StringLength(255)]
        public string Post_diskAllocation_4331D2E0_8B07_DE22_EB86_121FC04E70D1 { get; set; }

        [StringLength(256)]
        public string Pre_id_E50E5B4F_019D_A041_9DC7_166CE7D1ED4C { get; set; }

        [StringLength(256)]
        public string Post_id_E50E5B4F_019D_A041_9DC7_166CE7D1ED4C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_diskShares_D5A9C47F_0E23_162D_2DD4_0BB4E6F20620 { get; set; }

        [StringLength(256)]
        public string Post_diskShares_D5A9C47F_0E23_162D_2DD4_0BB4E6F20620 { get; set; }

        [StringLength(256)]
        public string Pre_folderName_E6F50E2C_E70F_320B_59D4_0A304C2301D2 { get; set; }

        [StringLength(256)]
        public string Post_folderName_E6F50E2C_E70F_320B_59D4_0A304C2301D2 { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_3E01D10C_9A2B_B0B2_851B_6DEFBC7ED55D { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_3E01D10C_9A2B_B0B2_851B_6DEFBC7ED55D { get; set; }

        [StringLength(256)]
        public string Pre_cpuLimit_53B26CE6_CFCB_3144_CF87_10049ADA2AF3 { get; set; }

        [StringLength(256)]
        public string Post_cpuLimit_53B26CE6_CFCB_3144_CF87_10049ADA2AF3 { get; set; }

        [StringLength(256)]
        public string Pre_usesNetworks_E8266213_32AE_8135_F613_322FD72099CC { get; set; }

        [StringLength(256)]
        public string Post_usesNetworks_E8266213_32AE_8135_F613_322FD72099CC { get; set; }

        public bool? Pre_isTemplate_2E87EAF1_2824_C629_7C34_6D9266D6D131 { get; set; }

        public bool? Post_isTemplate_2E87EAF1_2824_C629_7C34_6D9266D6D131 { get; set; }

        [StringLength(256)]
        public string Pre_toolsVersion_FDCD38FC_2BD9_D7FA_D015_AE77AF18CCE0 { get; set; }

        [StringLength(256)]
        public string Post_toolsVersion_FDCD38FC_2BD9_D7FA_D015_AE77AF18CCE0 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_C0D8EDAB_3BB6_FCB4_69F5_372234CC7449 { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_C0D8EDAB_3BB6_FCB4_69F5_372234CC7449 { get; set; }

        [StringLength(256)]
        public string Pre_vmVersion_83ACB248_9177_B060_20C2_C283160FBF4F { get; set; }

        [StringLength(256)]
        public string Post_vmVersion_83ACB248_9177_B060_20C2_C283160FBF4F { get; set; }

        [StringLength(256)]
        public string Pre_host_E619144E_F853_976F_9018_6701E7652F8A { get; set; }

        [StringLength(256)]
        public string Post_host_E619144E_F853_976F_9018_6701E7652F8A { get; set; }

        [StringLength(256)]
        public string Pre_reserved2_2237AC90_E7AC_C094_936F_6637A0E6F041 { get; set; }

        [StringLength(256)]
        public string Post_reserved2_2237AC90_E7AC_C094_936F_6637A0E6F041 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
