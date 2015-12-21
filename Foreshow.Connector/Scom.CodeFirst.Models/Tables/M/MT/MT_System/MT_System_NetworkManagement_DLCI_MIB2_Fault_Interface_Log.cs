namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$DLCI_MIB2_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_DLCI_MIB2_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_DLCIMIB2FaultIndex_1B7EBDE7_6CCD_33DA_DAA9_425A2AA693B5 { get; set; }

        [StringLength(256)]
        public string Post_DLCIMIB2FaultIndex_1B7EBDE7_6CCD_33DA_DAA9_425A2AA693B5 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
