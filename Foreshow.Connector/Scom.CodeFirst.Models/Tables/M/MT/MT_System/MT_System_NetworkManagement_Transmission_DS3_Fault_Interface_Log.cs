namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Transmission_DS3_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_Transmission_DS3_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_TransmissionDS3FaultIndex_77706098_C484_E2AF_0688_71AE8076E52F { get; set; }

        [StringLength(256)]
        public string Post_TransmissionDS3FaultIndex_77706098_C484_E2AF_0688_71AE8076E52F { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
