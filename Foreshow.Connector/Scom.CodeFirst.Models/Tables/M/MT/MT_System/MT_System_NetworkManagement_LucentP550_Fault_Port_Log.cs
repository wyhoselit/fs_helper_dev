namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$LucentP550_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_LucentP550_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_LucentP550FaultIndex_F0C8F712_A9B5_4986_55A6_1A7473FAA06B { get; set; }

        [StringLength(256)]
        public string Post_LucentP550FaultIndex_F0C8F712_A9B5_4986_55A6_1A7473FAA06B { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
