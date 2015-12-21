namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetScreenTunnel_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_NetScreenTunnel_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_NetScreenTunnelFaultIndex_0AD25EEC_17E1_7EA1_F9B5_062080435ED3 { get; set; }

        [StringLength(256)]
        public string Post_NetScreenTunnelFaultIndex_0AD25EEC_17E1_7EA1_F9B5_062080435ED3 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
