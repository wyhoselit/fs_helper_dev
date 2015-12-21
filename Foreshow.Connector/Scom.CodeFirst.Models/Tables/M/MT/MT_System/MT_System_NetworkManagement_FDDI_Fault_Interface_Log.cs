namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$FDDI_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_FDDI_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_FDDIFaultIndex_73091869_81EB_CEDC_C58D_52868FA75AF7 { get; set; }

        [StringLength(256)]
        public string Post_FDDIFaultIndex_73091869_81EB_CEDC_C58D_52868FA75AF7 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
