namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$EMTarget_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_EMTarget_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_port_9BAD497A_1B42_A55C_D4E5_216B81359602 { get; set; }

        [StringLength(256)]
        public string Post_port_9BAD497A_1B42_A55C_D4E5_216B81359602 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_version_2276F2BD_B049_7D1B_7380_88EFA167ED47 { get; set; }

        [StringLength(256)]
        public string Post_version_2276F2BD_B049_7D1B_7380_88EFA167ED47 { get; set; }

        [StringLength(256)]
        public string Pre_type_5774AE1A_4D95_9245_D7E9_EC90400BEA28 { get; set; }

        [StringLength(256)]
        public string Post_type_5774AE1A_4D95_9245_D7E9_EC90400BEA28 { get; set; }

        [StringLength(256)]
        public string Pre_target_B1E873EB_0134_5E6A_32C3_F8A55531E692 { get; set; }

        [StringLength(256)]
        public string Post_target_B1E873EB_0134_5E6A_32C3_F8A55531E692 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
