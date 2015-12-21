namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Larscom_DS1_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_Larscom_DS1_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_LarscomDS1FaultIndex_53802CC4_2461_74EC_474C_B965417D2CD1 { get; set; }

        [StringLength(256)]
        public string Post_LarscomDS1FaultIndex_53802CC4_2461_74EC_474C_B965417D2CD1 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
