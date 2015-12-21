namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$HSRPEndpoint")]
    public partial class MTV_System_NetworkManagement_HSRPEndpoint
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        [StringLength(256)]
        public string GroupNumber_77816C9B_7DA1_6AF5_F223_C1D5200CE1C4 { get; set; }

        [StringLength(256)]
        public string HSRPEndpointKey_A49CD248_0423_A8F4_4169_EB1D93DC2688 { get; set; }

        [StringLength(256)]
        public string Index_E79191D4_99C4_2EF7_60D1_5FA96BA5CB45 { get; set; }

        [StringLength(38)]
        public string InterfaceNumber_7C34F938_7620_A260_5CFA_6E2946E5547C { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Priority_0C0BCFBF_8269_3626_90E9_1591F5467501 { get; set; }

        [StringLength(256)]
        public string DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }
    }
}
