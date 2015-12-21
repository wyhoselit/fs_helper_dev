namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$VMHOST$VMSENSORCONTAINER$TEMPERATURE")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_TEMPERATURE
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string id_5AF5163B_03B1_3A5F_F7E9_74F11010AFCC { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string id_78A15437_6A1A_8547_1DF4_FEA14D3D6F16 { get; set; }

        [StringLength(256)]
        public string id_4D1CE244_A8BA_1D94_DC25_353747C848FE { get; set; }
    }
}
