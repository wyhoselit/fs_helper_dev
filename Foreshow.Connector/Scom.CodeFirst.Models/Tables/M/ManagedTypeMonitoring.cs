namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeMonitoring")]
    public partial class ManagedTypeMonitoring
    {
        [Key]
        public Guid ManagedTypeId { get; set; }

        public bool IsUnmonitored { get; set; }

        public bool IsHeartbeating { get; set; }

        public bool IsExplicitlyManaged { get; set; }
    }
}
