namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2008$LegacySMTPVirtualServer_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPVirtualServer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_RemoteSMTPSecurePort_B6FEFEAC_EF48_FFEE_2DB3_13BCBA002B3D { get; set; }

        public int? Post_RemoteSMTPSecurePort_B6FEFEAC_EF48_FFEE_2DB3_13BCBA002B3D { get; set; }

        [StringLength(255)]
        public string Pre_BadMailDirectory_943FD4BF_A302_F121_F80D_CA519FFACAD3 { get; set; }

        [StringLength(255)]
        public string Post_BadMailDirectory_943FD4BF_A302_F121_F80D_CA519FFACAD3 { get; set; }

        [StringLength(255)]
        public string Pre_SecureBindings_AB011E43_D3CF_99AF_916F_1D1CBE119A11 { get; set; }

        [StringLength(255)]
        public string Post_SecureBindings_AB011E43_D3CF_99AF_916F_1D1CBE119A11 { get; set; }

        [StringLength(255)]
        public string Pre_LogFilePattern_5EB89E63_B361_88DD_0B45_1829843DE963 { get; set; }

        [StringLength(255)]
        public string Post_LogFilePattern_5EB89E63_B361_88DD_0B45_1829843DE963 { get; set; }

        [StringLength(255)]
        public string Pre_ServerBindings_79E7FCE3_0E28_450E_729B_C670222B7A18 { get; set; }

        [StringLength(255)]
        public string Post_ServerBindings_79E7FCE3_0E28_450E_729B_C670222B7A18 { get; set; }

        public int? Pre_MaxConnections_989ADE73_9785_606D_0D39_8DA974F4DDA7 { get; set; }

        public int? Post_MaxConnections_989ADE73_9785_606D_0D39_8DA974F4DDA7 { get; set; }

        [StringLength(255)]
        public string Pre_PerfCounterInstance_073DFE1F_7729_0C44_6A92_21E22E26AEB4 { get; set; }

        [StringLength(255)]
        public string Post_PerfCounterInstance_073DFE1F_7729_0C44_6A92_21E22E26AEB4 { get; set; }

        public bool? Pre_EnableReverseDNSLookup_47303239_3FF0_6E7A_F340_C191C19B9ACC { get; set; }

        public bool? Post_EnableReverseDNSLookup_47303239_3FF0_6E7A_F340_C191C19B9ACC { get; set; }

        public int? Pre_ConnectionTimeout_FC75294A_F284_D9F2_1E12_AE6DA7FB4B93 { get; set; }

        public int? Post_ConnectionTimeout_FC75294A_F284_D9F2_1E12_AE6DA7FB4B93 { get; set; }

        public bool? Pre_LoggingEnabled_851FC8DC_1567_224E_2B4F_173BBBF6EB6D { get; set; }

        public bool? Post_LoggingEnabled_851FC8DC_1567_224E_2B4F_173BBBF6EB6D { get; set; }

        public int? Pre_LogFileType_3D6FA4C2_7D7B_D416_71C0_EB84C4CA0EC4 { get; set; }

        public int? Post_LogFileType_3D6FA4C2_7D7B_D416_71C0_EB84C4CA0EC4 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(255)]
        public string Pre_NTAuthenticationProviders_48744CD2_B06B_6A8E_6570_E0C0522C9963 { get; set; }

        [StringLength(255)]
        public string Post_NTAuthenticationProviders_48744CD2_B06B_6A8E_6570_E0C0522C9963 { get; set; }

        [StringLength(255)]
        public string Pre_LogFileDirectory_10ADE5BA_36D3_FB3A_85B0_7ED65337D7D1 { get; set; }

        [StringLength(255)]
        public string Post_LogFileDirectory_10ADE5BA_36D3_FB3A_85B0_7ED65337D7D1 { get; set; }

        [StringLength(255)]
        public string Pre_Description_04A3BFE7_0C25_667D_1DBB_8FAA52B591E9 { get; set; }

        [StringLength(255)]
        public string Post_Description_04A3BFE7_0C25_667D_1DBB_8FAA52B591E9 { get; set; }

        [StringLength(255)]
        public string Pre_PickupDirectory_EA99EEC8_8D20_3B6D_7C3C_C3007540EBAB { get; set; }

        [StringLength(255)]
        public string Post_PickupDirectory_EA99EEC8_8D20_3B6D_7C3C_C3007540EBAB { get; set; }

        public int? Pre_RemoteSMTPPort_C0D1B0FA_D1D2_1F73_FB60_7E9690F68552 { get; set; }

        public int? Post_RemoteSMTPPort_C0D1B0FA_D1D2_1F73_FB60_7E9690F68552 { get; set; }

        [StringLength(255)]
        public string Pre_SiteID_6CCB068B_44F5_AACB_AA78_B428785BD017 { get; set; }

        [StringLength(255)]
        public string Post_SiteID_6CCB068B_44F5_AACB_AA78_B428785BD017 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? Pre_MaxMessageSize_1D32A0CC_28A6_EC24_DCFA_5E48DD02CC99 { get; set; }

        public int? Post_MaxMessageSize_1D32A0CC_28A6_EC24_DCFA_5E48DD02CC99 { get; set; }

        [StringLength(255)]
        public string Pre_QueueDirectory_55B1BE2B_9E9C_E9F6_C40A_483F0CB30759 { get; set; }

        [StringLength(255)]
        public string Post_QueueDirectory_55B1BE2B_9E9C_E9F6_C40A_483F0CB30759 { get; set; }

        public int? Pre_RemoteTimeout_1DD5690D_37A3_BFB8_2B38_659AC1E72037 { get; set; }

        public int? Post_RemoteTimeout_1DD5690D_37A3_BFB8_2B38_659AC1E72037 { get; set; }

        [StringLength(255)]
        public string Pre_DefaultDomain_F50D14AB_0FC6_746E_8179_BD73A08906DB { get; set; }

        [StringLength(255)]
        public string Post_DefaultDomain_F50D14AB_0FC6_746E_8179_BD73A08906DB { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
