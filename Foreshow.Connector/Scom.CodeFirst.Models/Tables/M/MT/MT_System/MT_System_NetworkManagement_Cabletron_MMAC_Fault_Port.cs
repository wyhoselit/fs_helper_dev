namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Cabletron_MMAC_Fault_Port")]
    public partial class MT_System_NetworkManagement_Cabletron_MMAC_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string CabletronMMACFaultIndex_DBBC467B_3590_10A9_52C7_4827C9E23708 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
