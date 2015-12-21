namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TypedManagedEntityInsert")]
    public partial class TypedManagedEntityInsert
    {
        [Key]
        public Guid TypedManagedEntityId { get; set; }
    }
}
