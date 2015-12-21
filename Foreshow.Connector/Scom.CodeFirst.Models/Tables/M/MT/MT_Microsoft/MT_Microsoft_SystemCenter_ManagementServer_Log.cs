namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ManagementServer_Log")]
    public partial class MT_Microsoft_SystemCenter_ManagementServer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public int? Pre_ProxyPort_28064938_9EA0_AAE7_7E51_AD30385C6306 { get; set; }

        public int? Post_ProxyPort_28064938_9EA0_AAE7_7E51_AD30385C6306 { get; set; }

        public bool? Pre_UseProxyServer_F8CA99A1_B49B_BA6B_E0E2_7F61D0668D58 { get; set; }

        public bool? Post_UseProxyServer_F8CA99A1_B49B_BA6B_E0E2_7F61D0668D58 { get; set; }

        public int? Pre_NumberOfMissingHeartBeatsToMarkMachineDown_27AD2E30_EFE0_1A73_8C9D_F0A22B073227 { get; set; }

        public int? Post_NumberOfMissingHeartBeatsToMarkMachineDown_27AD2E30_EFE0_1A73_8C9D_F0A22B073227 { get; set; }

        [StringLength(256)]
        public string Pre_ManagementServerSCP_390B5291_20BF_76B5_E141_6CC8B55DB776 { get; set; }

        [StringLength(256)]
        public string Post_ManagementServerSCP_390B5291_20BF_76B5_E141_6CC8B55DB776 { get; set; }

        public bool? Pre_RejectManuallyInstalledAgents_1BFD9434_C1BE_0F3A_33E7_F3DC3ED306AB { get; set; }

        public bool? Post_RejectManuallyInstalledAgents_1BFD9434_C1BE_0F3A_33E7_F3DC3ED306AB { get; set; }

        public bool? Pre_AutoApproveManuallyInstalledAgents_B03603CB_2C6B_C8E1_94AC_7F66AC2FA51A { get; set; }

        public bool? Post_AutoApproveManuallyInstalledAgents_B03603CB_2C6B_C8E1_94AC_7F66AC2FA51A { get; set; }

        [StringLength(256)]
        public string Pre_ProxyAddress_D35118DD_A9B3_87BD_D508_599C6306BA98 { get; set; }

        [StringLength(256)]
        public string Post_ProxyAddress_D35118DD_A9B3_87BD_D508_599C6306BA98 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
