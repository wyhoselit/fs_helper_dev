namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Cabletron_MMAC_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_Cabletron_MMAC_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_CabletronMMACFaultIndex_DBBC467B_3590_10A9_52C7_4827C9E23708 { get; set; }

        [StringLength(256)]
        public string Post_CabletronMMACFaultIndex_DBBC467B_3590_10A9_52C7_4827C9E23708 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
