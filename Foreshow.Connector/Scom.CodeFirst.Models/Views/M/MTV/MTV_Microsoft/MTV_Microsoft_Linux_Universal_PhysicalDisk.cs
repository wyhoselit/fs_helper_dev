namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Linux$Universal$PhysicalDisk")]
    public partial class MTV_Microsoft_Linux_Universal_PhysicalDisk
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

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string InterfaceType_FB347658_03CC_473A_1CD2_6529443AB3E9 { get; set; }

        [StringLength(256)]
        public string Size_DBFE9815_14B8_D18A_FABF_D5FD3E92485B { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Model_13AF565A_51FD_F411_796A_7E32FCF31D58 { get; set; }

        [StringLength(256)]
        public string TotalSectors_9B2AF2C2_9467_1A6C_3A73_CE3FAACB1AAF { get; set; }

        [StringLength(256)]
        public string TotalCylinders_D1FEF736_7B26_E117_797C_39C984C5571E { get; set; }

        [StringLength(256)]
        public string TotalHeads_572F94C3_D9B7_3114_A8E0_1DFA7B22B888 { get; set; }

        [StringLength(256)]
        public string DeviceName_34EB60B2_DD0A_324B_BD91_0E674E2C5C6B { get; set; }

        [StringLength(256)]
        public string PrincipalName_9B69B803_AA0A_3726_252F_5CA384AA5F58 { get; set; }
    }
}
