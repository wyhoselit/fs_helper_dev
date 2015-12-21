namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$IP")]
    public partial class MTV_System_NetworkManagement_IP
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string Address_4351A03D_B9AB_CC8F_6F04_6135882AA918 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        [StringLength(256)]
        public string Netmask_94575027_F599_ACBB_E798_9B1CBB23D3A6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string RouteDistinguisher_3F644F3F_0526_669A_7AC4_CF9B2B7F4CF2 { get; set; }

        [StringLength(256)]
        public string Tag_39E3C026_D4C5_3AF4_DD58_0CEDBA482DC5 { get; set; }

        [StringLength(256)]
        public string DuplicatedBySystems_BB5B7F39_AD7A_AD69_60AC_768DF7491FC0 { get; set; }

        [StringLength(256)]
        public string Index_A971B837_9C31_C8B6_ECEB_4E292B207AD8 { get; set; }
    }
}
