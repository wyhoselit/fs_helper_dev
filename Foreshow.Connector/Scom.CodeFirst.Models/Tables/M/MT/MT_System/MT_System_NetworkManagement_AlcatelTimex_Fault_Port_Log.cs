namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$AlcatelTimex_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_AlcatelTimex_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_AlcatelTimexFaultIndex_5AD4529A_27FA_16D3_82A9_62E88933DD09 { get; set; }

        [StringLength(256)]
        public string Post_AlcatelTimexFaultIndex_5AD4529A_27FA_16D3_82A9_62E88933DD09 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
