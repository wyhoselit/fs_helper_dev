namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMHOST$VMSENSORCONTAINER")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [Required]
        [StringLength(256)]
        public string id_78A15437_6A1A_8547_1DF4_FEA14D3D6F16 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string hostName_97E6D09C_DF19_7E95_53A9_E7046E46553C { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
