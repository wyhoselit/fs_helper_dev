namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$UserActionManager")]
    public partial class MTV_Microsoft_SystemCenter_UserActionManager
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string FailureType_4085D965_2C4C_9583_196C_4E680FF8FC9A { get; set; }

        public DateTime? LastModified_27D2BD94_DFB5_B6CB_FFD9_EE58AFC878C2 { get; set; }

        [StringLength(256)]
        public string ManagementServerName_7C6FA305_39AE_45B3_2337_B0C615ECE039 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? PendingStateType_1E39F981_B50F_EB59_5D0A_0A29AD89F574 { get; set; }

        [StringLength(256)]
        public string TargetDeviceNetworkName_B135297C_EC66_7D3F_BBB5_ED361AF782DB { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string TargetDevicePrincipalName_D7D23E5C_2ECA_0615_C3F4_E53D0F9BF86B { get; set; }

        public DateTime? TaskEndTime_F2DD5853_7606_2348_9487_02C2F0AD658C { get; set; }

        public DateTime? TaskStartTime_CBE9B0DE_79B7_9BA8_1BB8_06DB26A45705 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
