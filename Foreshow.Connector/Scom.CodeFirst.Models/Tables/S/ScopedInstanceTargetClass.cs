namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ScopedInstanceTargetClass")]
    public partial class ScopedInstanceTargetClass
    {
        public Guid? ScopedInstanceId { get; set; }

        [Key]
        public Guid ManagedTypeId { get; set; }
    }
}
