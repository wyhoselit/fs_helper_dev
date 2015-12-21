namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Transmission_DS1_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_Transmission_DS1_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_TransmissionDS1FaultIndex_447A6A6A_A0FC_A869_0F10_312BF07892E4 { get; set; }

        [StringLength(256)]
        public string Post_TransmissionDS1FaultIndex_447A6A6A_A0FC_A869_0F10_312BF07892E4 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
