namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$LucentLannet_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_LucentLannet_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_LucentLannetFaultIndex_36DBAF19_DB91_3D58_120E_6CF5F7B15665 { get; set; }

        [StringLength(256)]
        public string Post_LucentLannetFaultIndex_36DBAF19_DB91_3D58_120E_6CF5F7B15665 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
