namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$UserActionManager_Log")]
    public partial class MT_Microsoft_SystemCenter_UserActionManager_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ManagementServerName_7C6FA305_39AE_45B3_2337_B0C615ECE039 { get; set; }

        [StringLength(256)]
        public string Post_ManagementServerName_7C6FA305_39AE_45B3_2337_B0C615ECE039 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_PendingStateType_1E39F981_B50F_EB59_5D0A_0A29AD89F574 { get; set; }

        public int? Post_PendingStateType_1E39F981_B50F_EB59_5D0A_0A29AD89F574 { get; set; }

        [StringLength(256)]
        public string Pre_FailureType_4085D965_2C4C_9583_196C_4E680FF8FC9A { get; set; }

        [StringLength(256)]
        public string Post_FailureType_4085D965_2C4C_9583_196C_4E680FF8FC9A { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_TargetDeviceNetworkName_B135297C_EC66_7D3F_BBB5_ED361AF782DB { get; set; }

        [StringLength(256)]
        public string Post_TargetDeviceNetworkName_B135297C_EC66_7D3F_BBB5_ED361AF782DB { get; set; }

        public DateTime? Pre_LastModified_27D2BD94_DFB5_B6CB_FFD9_EE58AFC878C2 { get; set; }

        public DateTime? Post_LastModified_27D2BD94_DFB5_B6CB_FFD9_EE58AFC878C2 { get; set; }

        [StringLength(256)]
        public string Pre_TargetDevicePrincipalName_D7D23E5C_2ECA_0615_C3F4_E53D0F9BF86B { get; set; }

        [StringLength(256)]
        public string Post_TargetDevicePrincipalName_D7D23E5C_2ECA_0615_C3F4_E53D0F9BF86B { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
