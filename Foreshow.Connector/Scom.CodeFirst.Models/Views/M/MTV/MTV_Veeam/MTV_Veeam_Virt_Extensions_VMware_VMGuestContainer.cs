namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$VMGuestContainer")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_VMGuestContainer
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string hostName_C7DC9CDB_B2BD_A215_ACB1_3E9F6A70E9CE { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string id_8AAB4837_9B26_9742_8A42_C3D6928EF47B { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string id_4D1CE244_A8BA_1D94_DC25_353747C848FE { get; set; }
    }
}
