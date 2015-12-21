namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeRemovalLog")]
    public partial class ManagedTypeRemovalLog
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagedTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ManagedTypeName { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime ManagedTypeRemovalDate { get; set; }
    }
}
