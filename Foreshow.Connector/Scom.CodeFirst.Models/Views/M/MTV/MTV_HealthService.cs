namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MTV_HealthService
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? RequestCompression { get; set; }

        public int? MaximumSizeOfAllTransferredFiles { get; set; }

        public int? Port { get; set; }

        [StringLength(256)]
        public string ThirdPartyAuthenticationUri { get; set; }

        public bool? IsRHS { get; set; }

        public DateTime? InstallTime { get; set; }

        public bool? HeartbeatEnabled { get; set; }

        public bool? CreateListener { get; set; }

        public bool? InitiatesConnectionToParent { get; set; }

        public int? MaximumQueueSize { get; set; }

        [StringLength(256)]
        public string PatchList { get; set; }

        public bool? IsManuallyInstalled { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public bool? IsAgent { get; set; }

        [StringLength(256)]
        public string AuthenticationName { get; set; }

        public bool? ActiveDirectoryManaged { get; set; }

        [StringLength(256)]
        public string Version { get; set; }

        [StringLength(256)]
        public string InstalledBy { get; set; }

        [StringLength(256)]
        public string ActionAccountIdentity { get; set; }

        public bool? ProxyingEnabled { get; set; }

        public int? HeartbeatInterval { get; set; }

        public bool? IsGateway { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Protocol { get; set; }

        public bool? IsManagementServer { get; set; }

        public int? ProxyPort_28064938_9EA0_AAE7_7E51_AD30385C6306 { get; set; }

        public bool? UseProxyServer_F8CA99A1_B49B_BA6B_E0E2_7F61D0668D58 { get; set; }

        public int? NumberOfMissingHeartBeatsToMarkMachineDown_27AD2E30_EFE0_1A73_8C9D_F0A22B073227 { get; set; }

        [StringLength(256)]
        public string ManagementServerSCP_390B5291_20BF_76B5_E141_6CC8B55DB776 { get; set; }

        public bool? RejectManuallyInstalledAgents_1BFD9434_C1BE_0F3A_33E7_F3DC3ED306AB { get; set; }

        public bool? AutoApproveManuallyInstalledAgents_B03603CB_2C6B_C8E1_94AC_7F66AC2FA51A { get; set; }

        public string ProxyAddress_D35118DD_A9B3_87BD_D508_599C6306BA98 { get; set; }

        [StringLength(256)]
        public string WebConsoleUrl_CECFB65A_CE53_58D3_71E1_522BEE942100 { get; set; }

        [StringLength(256)]
        public string SiteId_04AA9779_125D_CDD9_18C6_FB1CA1E7F1C7 { get; set; }

        [StringLength(256)]
        public string SiteName_642EB7B2_3CB5_E159_D3E0_559FF93A5AF7 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
