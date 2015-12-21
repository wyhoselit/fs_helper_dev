namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMGUEST$Template")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMGUEST_Template
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string usesDatastores_54A2B490_2CED_B017_D6F4_E7F8A7A62324 { get; set; }

        [StringLength(256)]
        public string cpuShares_0537AED0_33E9_7BE9_61E2_CB6F4E27AF2D { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? cpuCount_6F8E957D_1BD5_52F6_1375_AB9AA8DD1405 { get; set; }

        [StringLength(256)]
        public string clusterName_11C6FD4F_053C_65E2_65C8_8FC65506AEBB { get; set; }

        [StringLength(256)]
        public string guestOSFullName_BD8DB051_2E5C_B792_AD90_E5F910B0B5F4 { get; set; }

        [StringLength(256)]
        public string custom2_F0EC47DB_65BC_785F_6A93_FFDEF43E4688 { get; set; }

        public int? memoryAllocReservation_96F0722A_2F19_1432_07B7_A8109B128F99 { get; set; }

        [StringLength(256)]
        public string nworksCollector_E0B129E5_C8B9_445D_40DE_ACB3B3BC5192 { get; set; }

        public int? cpuAllocReservation_6186C676_F5AC_FF00_9999_A51179141606 { get; set; }

        [StringLength(256)]
        public string custom3_1E0796F2_DF50_D2BD_E635_C4CF1C4AE33C { get; set; }

        [StringLength(256)]
        public string custom1_E583421A_57A2_50F3_5275_3C309E4A49F0 { get; set; }

        [StringLength(256)]
        public string memoryLimit_AABD10AD_29C2_5D3D_8A67_64A28FC94996 { get; set; }

        [StringLength(256)]
        public string diskIOPSLimit_E2BFF1E4_71E4_BC35_5961_A7C6691238EE { get; set; }

        [StringLength(256)]
        public string memoryShares_1921BF15_3240_E676_44F8_EBBA05568326 { get; set; }

        [StringLength(256)]
        public string reserved1_614A925F_8C37_EFFA_52FA_B84D7D494661 { get; set; }

        public int? memoryConfigMaximum_DE7FF15A_B451_E190_3104_CB549830D015 { get; set; }

        [StringLength(255)]
        public string diskAllocation_4331D2E0_8B07_DE22_EB86_121FC04E70D1 { get; set; }

        [Required]
        [StringLength(256)]
        public string id_E50E5B4F_019D_A041_9DC7_166CE7D1ED4C { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string diskShares_D5A9C47F_0E23_162D_2DD4_0BB4E6F20620 { get; set; }

        [StringLength(256)]
        public string folderName_E6F50E2C_E70F_320B_59D4_0A304C2301D2 { get; set; }

        [StringLength(256)]
        public string vCenterName_3E01D10C_9A2B_B0B2_851B_6DEFBC7ED55D { get; set; }

        [StringLength(256)]
        public string cpuLimit_53B26CE6_CFCB_3144_CF87_10049ADA2AF3 { get; set; }

        [StringLength(256)]
        public string usesNetworks_E8266213_32AE_8135_F613_322FD72099CC { get; set; }

        public bool? isTemplate_2E87EAF1_2824_C629_7C34_6D9266D6D131 { get; set; }

        [StringLength(256)]
        public string toolsVersion_FDCD38FC_2BD9_D7FA_D015_AE77AF18CCE0 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string datacenterName_C0D8EDAB_3BB6_FCB4_69F5_372234CC7449 { get; set; }

        [StringLength(256)]
        public string vmVersion_83ACB248_9177_B060_20C2_C283160FBF4F { get; set; }

        [StringLength(256)]
        public string host_E619144E_F853_976F_9018_6701E7652F8A { get; set; }

        [StringLength(256)]
        public string reserved2_2237AC90_E7AC_C094_936F_6637A0E6F041 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
