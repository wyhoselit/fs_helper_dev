namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$VMHOSTCOSPARTITION")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_VMHOSTCOSPARTITION
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string diskSize_EF702FFB_C6B8_E344_2407_B93D7C9BDB69 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string id_343EE437_43AD_0B48_FB82_80D4A79D2C64 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string url_FBECE698_F5DD_0D5C_633D_635356BA715F { get; set; }

        [StringLength(256)]
        public string id_9F5343FE_0DA6_E701_9141_A3B06BAEADC8 { get; set; }

        [StringLength(256)]
        public string id_4D1CE244_A8BA_1D94_DC25_353747C848FE { get; set; }
    }
}
