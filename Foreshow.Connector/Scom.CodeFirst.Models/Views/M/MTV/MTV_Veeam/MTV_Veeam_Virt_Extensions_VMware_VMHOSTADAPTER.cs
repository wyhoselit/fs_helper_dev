namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$VMHOSTADAPTER")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_VMHOSTADAPTER
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string hostName_B6FB1DEF_3356_E957_D38E_510A1AB1B8F6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string id_CD5B0993_6A1E_A7BB_D6BE_F1C50BD524B6 { get; set; }

        [StringLength(256)]
        public string model_29E71D4D_914D_0F54_2907_F012D5FD7664 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string type_1D7760DE_D03E_C946_822B_29B60CAD7BBC { get; set; }

        [StringLength(256)]
        public string id_1BEA8344_CBCE_8276_1869_5BEB66B532E6 { get; set; }

        [StringLength(256)]
        public string id_4D1CE244_A8BA_1D94_DC25_353747C848FE { get; set; }
    }
}
