namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Port_Log")]
    public partial class MT_System_NetworkManagement_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(38)]
        public string Pre_PortNumber_465D8CEE_772F_2E64_5A53_850171491673 { get; set; }

        [StringLength(38)]
        public string Post_PortNumber_465D8CEE_772F_2E64_5A53_850171491673 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
