namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BaseManagedEntityUpdate")]
    public partial class BaseManagedEntityUpdate
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public string Name { get; set; }

        public bool? ShouldUpdate { get; set; }
    }
}
