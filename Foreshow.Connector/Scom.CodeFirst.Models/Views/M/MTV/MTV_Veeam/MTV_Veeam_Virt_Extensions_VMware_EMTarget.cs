namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$EMTarget")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_EMTarget
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string port_9BAD497A_1B42_A55C_D4E5_216B81359602 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string target_B1E873EB_0134_5E6A_32C3_F8A55531E692 { get; set; }

        [StringLength(256)]
        public string type_5774AE1A_4D95_9245_D7E9_EC90400BEA28 { get; set; }

        [StringLength(256)]
        public string version_2276F2BD_B049_7D1B_7380_88EFA167ED47 { get; set; }
    }
}
