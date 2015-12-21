namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$Disk")]
    public partial class MTV_System_NetworkManagement_Disk
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string Access_31032687_5CBB_89F1_D3AC_0D1767E46091 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Capacity_DD8034BA_3B2A_A818_2043_B03C02EEF6E0 { get; set; }

        [StringLength(256)]
        public string Description_A782C9D3_F809_2DED_760B_B56A46256F09 { get; set; }

        [StringLength(256)]
        public string Index_020C23A0_E195_EB5D_81C6_396E8B7B98F7 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_78DD6973_976C_6E0B_CDCF_1CF9DA6A3AD1 { get; set; }

        [StringLength(256)]
        public string Media_A205CA77_222E_79EF_191D_51C739C07686 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Removable_0731E8B3_48CE_03EF_1940_53446320532E { get; set; }

        [StringLength(256)]
        public string DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }
    }
}
