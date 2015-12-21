namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$LAPD_L1active_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_LAPD_L1active_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_LAPDL1activeFaultIndex_35FAFCC6_C7FB_691B_B015_ED2020ACD541 { get; set; }

        [StringLength(256)]
        public string Post_LAPDL1activeFaultIndex_35FAFCC6_C7FB_691B_B015_ED2020ACD541 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
