namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$FDDI_Fault_Interface")]
    public partial class MT_System_NetworkManagement_FDDI_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string FDDIFaultIndex_73091869_81EB_CEDC_C58D_52868FA75AF7 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
