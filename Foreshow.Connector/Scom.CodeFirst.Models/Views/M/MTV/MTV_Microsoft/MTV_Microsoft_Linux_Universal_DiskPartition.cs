namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Linux$Universal$DiskPartition")]
    public partial class MTV_Microsoft_Linux_Universal_DiskPartition
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_76FE57D8_F808_15E1_EDC0_E929FBA69DEF { get; set; }

        [StringLength(256)]
        public string BlockSize_0B6754ED_BC1D_9BD6_27E8_DEC8ECEE4739 { get; set; }

        [StringLength(256)]
        public string PrimaryPartition_856B990E_0B3E_33BB_52B9_2B1CCB9CB107 { get; set; }

        [StringLength(256)]
        public string Size_6E31E38D_B68E_ABA0_270A_3E2D83B6C33C { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Bootable_DE2FDA35_C9B9_C4B8_B72A_29E2297A3636 { get; set; }

        [StringLength(256)]
        public string DiskIndex_A0A481AD_CE52_3E98_499A_1C846AC4C51B { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string DeviceName_34EB60B2_DD0A_324B_BD91_0E674E2C5C6B { get; set; }

        [StringLength(256)]
        public string PrincipalName_9B69B803_AA0A_3726_252F_5CA384AA5F58 { get; set; }
    }
}
