namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$FileSystem")]
    public partial class MTV_System_NetworkManagement_FileSystem
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_0F103B89_9E20_E2F7_2784_9C495C084219 { get; set; }

        [StringLength(256)]
        public string FSDescr_D8FCDD66_8D9E_688C_A650_0BDFCED4C574 { get; set; }

        [StringLength(256)]
        public string Index_8DC5E2C7_A879_D018_8E4F_BF7BD92B6184 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_6D9F01C1_6BCF_2AF1_ACD4_7E9C02972AAE { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Root_0EF0B4A0_44A5_891E_7734_C32A2A1583F2 { get; set; }

        [StringLength(256)]
        public string DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }
    }
}
