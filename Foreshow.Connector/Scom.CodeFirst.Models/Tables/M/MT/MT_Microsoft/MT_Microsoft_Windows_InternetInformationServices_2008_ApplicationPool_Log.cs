namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2008$ApplicationPool_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2008_ApplicationPool_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(255)]
        public string Pre_CPUResetInterval_28E543C6_F479_B392_D967_65006633895B { get; set; }

        [StringLength(255)]
        public string Post_CPUResetInterval_28E543C6_F479_B392_D967_65006633895B { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_ApplicationPoolAutoStart_B39FA944_D4D9_1DCF_C7C0_70870BC1B0A6 { get; set; }

        public bool? Post_ApplicationPoolAutoStart_B39FA944_D4D9_1DCF_C7C0_70870BC1B0A6 { get; set; }

        public bool? Pre_PingingEnabled_91D695A3_F5C6_45F2_51CF_109F4972FAC2 { get; set; }

        public bool? Post_PingingEnabled_91D695A3_F5C6_45F2_51CF_109F4972FAC2 { get; set; }

        [StringLength(255)]
        public string Pre_PeriodicRestartTime_B64EE8C3_4148_DA91_0A11_067720D62BE9 { get; set; }

        [StringLength(255)]
        public string Post_PeriodicRestartTime_B64EE8C3_4148_DA91_0A11_067720D62BE9 { get; set; }

        [StringLength(255)]
        public string Pre_DotNetVersion_32721922_AED0_FAFB_6B9C_969E62A75454 { get; set; }

        [StringLength(255)]
        public string Post_DotNetVersion_32721922_AED0_FAFB_6B9C_969E62A75454 { get; set; }

        public bool? Pre_Enable32BitApplications_D0D12412_D435_D34C_A129_A732A542207B { get; set; }

        public bool? Post_Enable32BitApplications_D0D12412_D435_D34C_A129_A732A542207B { get; set; }

        [StringLength(255)]
        public string Pre_PingResponseTime_1ED1BB0E_47F9_914F_415D_9DAED0CB6A30 { get; set; }

        [StringLength(255)]
        public string Post_PingResponseTime_1ED1BB0E_47F9_914F_415D_9DAED0CB6A30 { get; set; }

        [StringLength(255)]
        public string Pre_PeriodicRestartSchedule_4FA7798F_FDAB_565D_A28C_29F638CDF750 { get; set; }

        [StringLength(255)]
        public string Post_PeriodicRestartSchedule_4FA7798F_FDAB_565D_A28C_29F638CDF750 { get; set; }

        [StringLength(255)]
        public string Pre_QueueLength_CC3160D5_AF07_CBAA_3F56_64EA789D7432 { get; set; }

        [StringLength(255)]
        public string Post_QueueLength_CC3160D5_AF07_CBAA_3F56_64EA789D7432 { get; set; }

        [StringLength(255)]
        public string Pre_PoolID_38DCFE99_AF48_CF66_71EA_3A90AE965CD1 { get; set; }

        [StringLength(255)]
        public string Post_PoolID_38DCFE99_AF48_CF66_71EA_3A90AE965CD1 { get; set; }

        public bool? Pre_CPUAction_1E02A7E9_9DBB_02EF_488F_8EF87FD1E339 { get; set; }

        public bool? Post_CPUAction_1E02A7E9_9DBB_02EF_488F_8EF87FD1E339 { get; set; }

        [StringLength(255)]
        public string Pre_PingInterval_A7073365_B2CA_F401_C31A_A342AD47FABD { get; set; }

        [StringLength(255)]
        public string Post_PingInterval_A7073365_B2CA_F401_C31A_A342AD47FABD { get; set; }

        public int? Pre_IdleTimeout_E09DBCB2_49B0_126D_1D18_C53671538A27 { get; set; }

        public int? Post_IdleTimeout_E09DBCB2_49B0_126D_1D18_C53671538A27 { get; set; }

        public int? Pre_PeriodicRestartPrivateMemory_C7393BD5_CACB_681D_0532_8B782F6F5567 { get; set; }

        public int? Post_PeriodicRestartPrivateMemory_C7393BD5_CACB_681D_0532_8B782F6F5567 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(255)]
        public string Pre_RapidFailProtectionInterval_0345F979_3888_70EB_D71B_18C6B79C7B0F { get; set; }

        [StringLength(255)]
        public string Post_RapidFailProtectionInterval_0345F979_3888_70EB_D71B_18C6B79C7B0F { get; set; }

        public int? Pre_ApplicationPoolIdentityType_F347FABD_D797_F014_F6C7_00DCAB0D825E { get; set; }

        public int? Post_ApplicationPoolIdentityType_F347FABD_D797_F014_F6C7_00DCAB0D825E { get; set; }

        [StringLength(255)]
        public string Pre_CPULimit_8613F3F8_F16C_DAC6_9033_1B8691E90A46 { get; set; }

        [StringLength(255)]
        public string Post_CPULimit_8613F3F8_F16C_DAC6_9033_1B8691E90A46 { get; set; }

        public int? Pre_PeriodicRestartMemory_DDDB6228_E041_5553_4A0A_211554483A25 { get; set; }

        public int? Post_PeriodicRestartMemory_DDDB6228_E041_5553_4A0A_211554483A25 { get; set; }

        [StringLength(255)]
        public string Pre_ApplicationPoolIdentity_7A6E2EB1_5B65_0D40_8E13_ECA325A9D607 { get; set; }

        [StringLength(255)]
        public string Post_ApplicationPoolIdentity_7A6E2EB1_5B65_0D40_8E13_ECA325A9D607 { get; set; }

        public int? Pre_PeriodicRestartRequests_C5EB317F_6E85_CDE0_C1D1_8C4C5FFE15CA { get; set; }

        public int? Post_PeriodicRestartRequests_C5EB317F_6E85_CDE0_C1D1_8C4C5FFE15CA { get; set; }

        [StringLength(255)]
        public string Pre_RapidFailProtection_70462571_5E0F_7A21_EC47_28FD78B9E5D8 { get; set; }

        [StringLength(255)]
        public string Post_RapidFailProtection_70462571_5E0F_7A21_EC47_28FD78B9E5D8 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public int? Pre_RapidFailProtectionMaxCrashes_61D179E7_9F82_9448_98F6_BF49D48B49E7 { get; set; }

        public int? Post_RapidFailProtectionMaxCrashes_61D179E7_9F82_9448_98F6_BF49D48B49E7 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? Pre_MaxProcesses_9A71D514_F966_8DB5_9D11_450FD215412D { get; set; }

        public int? Post_MaxProcesses_9A71D514_F966_8DB5_9D11_450FD215412D { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
