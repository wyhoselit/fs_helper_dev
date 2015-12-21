namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoIPSec_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_CiscoIPSec_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_CiscoIPSecFaultIndex_592AEDEC_2082_634F_2D67_F600A855E506 { get; set; }

        [StringLength(256)]
        public string Post_CiscoIPSecFaultIndex_592AEDEC_2082_634F_2D67_F600A855E506 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
