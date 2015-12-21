namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TypedManagedEntityUpdate")]
    public partial class TypedManagedEntityUpdate
    {
        [Key]
        public Guid TypedManagedEntityId { get; set; }

        public bool? ShouldUpdate { get; set; }
    }
}
