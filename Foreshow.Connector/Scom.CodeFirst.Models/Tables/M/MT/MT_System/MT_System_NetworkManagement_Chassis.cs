namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Chassis")]
    public partial class MT_System_NetworkManagement_Chassis
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Type_EE342F93_0281_0EFE_ABF2_DB4CD1FBFA49 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string SNMPAddress_EEB5D750_ECC2_60B3_D793_ED2A9DA698C1 { get; set; }

        [StringLength(256)]
        public string Tag_E8A9E615_2B67_2870_05F7_0C145655EF06 { get; set; }

        [StringLength(256)]
        public string SerialNumber_054F8832_F159_0485_5330_3BD2AC9D6D84 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? SNMPVersion_0FD10AF7_A1AE_E8EE_CA11_030AE03B43FF { get; set; }

        [StringLength(256)]
        public string Index_485840CC_D677_55E6_07D1_AB57DB973C52 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string Location_950B9F79_0231_94F1_1766_D5F1560EABB6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [Required]
        [StringLength(256)]
        public string Key_1741EEDA_6042_9D0E_1EFB_0B582D0C7A78 { get; set; }

        [StringLength(256)]
        public string SystemObjectID_0C0AE7E4_03B7_0BB9_7B6F_FCFF10746363 { get; set; }

        public int? PortNumber_0B54A374_1AA6_39D8_380D_F01EB230D94B { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
