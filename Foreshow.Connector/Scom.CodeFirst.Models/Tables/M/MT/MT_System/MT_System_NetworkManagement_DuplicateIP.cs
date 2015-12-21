namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$DuplicateIP")]
    public partial class MT_System_NetworkManagement_DuplicateIP
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string DuplicatedBySystems_BB5B7F39_AD7A_AD69_60AC_768DF7491FC0 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
