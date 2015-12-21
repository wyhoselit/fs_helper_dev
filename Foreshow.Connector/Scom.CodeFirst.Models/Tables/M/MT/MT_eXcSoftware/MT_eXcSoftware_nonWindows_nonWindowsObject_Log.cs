namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_eXcSoftware$nonWindows$nonWindowsObject_Log")]
    public partial class MT_eXcSoftware_nonWindows_nonWindowsObject_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_strVirtualAgentDirectory_98B52561_3C77_2E4E_AAB7_4CDFFD33B9D2 { get; set; }

        [StringLength(256)]
        public string Post_strVirtualAgentDirectory_98B52561_3C77_2E4E_AAB7_4CDFFD33B9D2 { get; set; }

        [StringLength(256)]
        public string Pre_strSMLClass_67E3B146_5EE7_4DB8_79BB_51CE2851AC50 { get; set; }

        [StringLength(256)]
        public string Post_strSMLClass_67E3B146_5EE7_4DB8_79BB_51CE2851AC50 { get; set; }

        public int? Pre_uint32ShowWatchdogWindow_504F2749_1E8E_0718_B992_69BB34C3B42A { get; set; }

        public int? Post_uint32ShowWatchdogWindow_504F2749_1E8E_0718_B992_69BB34C3B42A { get; set; }

        [StringLength(256)]
        public string Pre_strPasswordPrompt_28F55542_9858_1CFD_6B1B_2307F82362FB { get; set; }

        [StringLength(256)]
        public string Post_strPasswordPrompt_28F55542_9858_1CFD_6B1B_2307F82362FB { get; set; }

        [StringLength(256)]
        public string Pre_strSNMPReadCommunity_52474132_8668_BB82_FD02_DBB7D7B64B85 { get; set; }

        [StringLength(256)]
        public string Post_strSNMPReadCommunity_52474132_8668_BB82_FD02_DBB7D7B64B85 { get; set; }

        public bool? Pre_booleanRunWatchdog_91281625_F9AD_43D7_E122_9FE9C9A3A4E1 { get; set; }

        public bool? Post_booleanRunWatchdog_91281625_F9AD_43D7_E122_9FE9C9A3A4E1 { get; set; }

        [StringLength(256)]
        public string Pre_strSNMPTrapCommunity_3180F466_B58B_7397_7ADC_CD580672EFA9 { get; set; }

        [StringLength(256)]
        public string Post_strSNMPTrapCommunity_3180F466_B58B_7397_7ADC_CD580672EFA9 { get; set; }

        public bool? Pre_booleanSecureConnection_C1DB9CC7_0408_EB0C_DC21_85B53C010236 { get; set; }

        public bool? Post_booleanSecureConnection_C1DB9CC7_0408_EB0C_DC21_85B53C010236 { get; set; }

        [StringLength(256)]
        public string Pre_strLoginPrompt_16DBCEBE_29CF_2B25_1C03_7C190FDB3DCF { get; set; }

        [StringLength(256)]
        public string Post_strLoginPrompt_16DBCEBE_29CF_2B25_1C03_7C190FDB3DCF { get; set; }

        [StringLength(256)]
        public string Pre_strVirtualAgentType_599C611A_FC19_CD63_07E5_F570D12616BF { get; set; }

        [StringLength(256)]
        public string Post_strVirtualAgentType_599C611A_FC19_CD63_07E5_F570D12616BF { get; set; }

        [StringLength(256)]
        public string Pre_strWatchdogProgramName_7FB45123_A382_6F95_A140_E305DE505526 { get; set; }

        [StringLength(256)]
        public string Post_strWatchdogProgramName_7FB45123_A382_6F95_A140_E305DE505526 { get; set; }

        [StringLength(256)]
        public string Pre_strClusterNode_A9A21107_0CD7_D223_0EF0_8AAFA3B43D49 { get; set; }

        [StringLength(256)]
        public string Post_strClusterNode_A9A21107_0CD7_D223_0EF0_8AAFA3B43D49 { get; set; }

        [StringLength(256)]
        public string Pre_Name_FA0A27B5_2D26_4F38_60A2_962BB1219667 { get; set; }

        [StringLength(256)]
        public string Post_Name_FA0A27B5_2D26_4F38_60A2_962BB1219667 { get; set; }

        [StringLength(256)]
        public string Pre_strIPAddress_4E0432E8_7161_1A00_35F5_0EDA490BC9A2 { get; set; }

        [StringLength(256)]
        public string Post_strIPAddress_4E0432E8_7161_1A00_35F5_0EDA490BC9A2 { get; set; }

        [StringLength(256)]
        public string Pre_strUserId_C4F2411D_71D4_DAAC_189D_418F3707E44B { get; set; }

        [StringLength(256)]
        public string Post_strUserId_C4F2411D_71D4_DAAC_189D_418F3707E44B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_strApplication_D584C742_EB15_1BDB_ECED_DFC56B182D57 { get; set; }

        [StringLength(256)]
        public string Post_strApplication_D584C742_EB15_1BDB_ECED_DFC56B182D57 { get; set; }

        [StringLength(256)]
        public string Pre_strState_12B40FF0_2F71_04B5_D937_D2E5F4BDC2BA { get; set; }

        [StringLength(256)]
        public string Post_strState_12B40FF0_2F71_04B5_D937_D2E5F4BDC2BA { get; set; }

        [StringLength(256)]
        public string Pre_strPassword_C9AE2A0A_6149_759B_050F_2FCDD44B7379 { get; set; }

        [StringLength(256)]
        public string Post_strPassword_C9AE2A0A_6149_759B_050F_2FCDD44B7379 { get; set; }

        public int? Pre_uint32Port_0B0BDD1C_7237_613D_1E63_8673BEBD360D { get; set; }

        public int? Post_uint32Port_0B0BDD1C_7237_613D_1E63_8673BEBD360D { get; set; }

        [StringLength(256)]
        public string Pre_strTerminalType_26DA1C13_83D0_5E3A_5750_26A7A946ADA8 { get; set; }

        [StringLength(256)]
        public string Post_strTerminalType_26DA1C13_83D0_5E3A_5750_26A7A946ADA8 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_strSNMPWriteCommunity_CD59E78F_F0E5_5A73_413D_0DEDC3F197B9 { get; set; }

        [StringLength(256)]
        public string Post_strSNMPWriteCommunity_CD59E78F_F0E5_5A73_413D_0DEDC3F197B9 { get; set; }

        [StringLength(256)]
        public string Pre_strVirtualAgent_07E99B7C_9497_A594_9B20_27BDCA007A8C { get; set; }

        [StringLength(256)]
        public string Post_strVirtualAgent_07E99B7C_9497_A594_9B20_27BDCA007A8C { get; set; }

        [StringLength(256)]
        public string Pre_strVirtualAgentCategory_D4DCED51_E396_F6A6_AE64_88FF764F220A { get; set; }

        [StringLength(256)]
        public string Post_strVirtualAgentCategory_D4DCED51_E396_F6A6_AE64_88FF764F220A { get; set; }

        public bool? Pre_booleanIsPingable_E88DB2D0_D4F8_7069_0233_115664E14806 { get; set; }

        public bool? Post_booleanIsPingable_E88DB2D0_D4F8_7069_0233_115664E14806 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
