namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMGUEST$FT_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMGUEST_FT_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_hostSecondary_8FB8A3EC_18AA_A9CC_2854_B47CEF2AA2F3 { get; set; }

        [StringLength(256)]
        public string Post_hostSecondary_8FB8A3EC_18AA_A9CC_2854_B47CEF2AA2F3 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
