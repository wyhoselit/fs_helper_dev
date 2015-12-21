namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$SoftwareUpdate")]
    public partial class MTV_System_SoftwareUpdate
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Title_4C3833FA_FE96_5404_D3F6_ADB280587E16 { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string Vendor_0C8F001C_0598_4286_49CC_B700784897B1 { get; set; }

        [StringLength(256)]
        public string ArticleID_4206EE31_63C7_E760_9076_517309D422A5 { get; set; }

        [StringLength(256)]
        public string BulletinID_81E9F65E_A8AD_DECA_A3F8_530B7327CB8E { get; set; }

        [StringLength(256)]
        public string Classification_2D7047D3_DCFD_E8A5_3688_74034880308D { get; set; }

        [StringLength(256)]
        public string Parent_52C43962_6D09_829A_FA11_BDFCDF409771 { get; set; }

        [StringLength(256)]
        public string ParentVersion_C852C217_2551_634E_6906_C409A16CB344 { get; set; }

        [StringLength(256)]
        public string SupportString_DA4C6A60_3E1C_6429_8297_7D29D924E71D { get; set; }
    }
}
