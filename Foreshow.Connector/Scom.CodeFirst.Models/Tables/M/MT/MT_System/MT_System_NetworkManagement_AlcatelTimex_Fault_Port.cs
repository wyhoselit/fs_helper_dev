namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$AlcatelTimex_Fault_Port")]
    public partial class MT_System_NetworkManagement_AlcatelTimex_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string AlcatelTimexFaultIndex_5AD4529A_27FA_16D3_82A9_62E88933DD09 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
