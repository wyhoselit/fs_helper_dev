namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BaseManagedEntityInsert")]
    public partial class BaseManagedEntityInsert
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }
    }
}
