namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$Card")]
    public partial class MTV_System_NetworkManagement_Card
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Index_485840CC_D677_55E6_07D1_AB57DB973C52 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_1741EEDA_6042_9D0E_1EFB_0B582D0C7A78 { get; set; }

        [StringLength(256)]
        public string Location_950B9F79_0231_94F1_1766_D5F1560EABB6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? RedundantUnitId_A6BB5DE0_E750_B55A_85D5_402C4935532E { get; set; }

        [StringLength(256)]
        public string SerialNumber_054F8832_F159_0485_5330_3BD2AC9D6D84 { get; set; }

        [StringLength(256)]
        public string Tag_E8A9E615_2B67_2870_05F7_0C145655EF06 { get; set; }

        [StringLength(256)]
        public string Type_EE342F93_0281_0EFE_ABF2_DB4CD1FBFA49 { get; set; }

        [StringLength(256)]
        public string DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }
    }
}
