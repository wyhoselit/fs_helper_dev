namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProfileOperation")]
    public partial class ProfileOperation
    {
        public Guid ProfileOperationId { get; set; }

        [Key]
        [Column(Order = 0)]
        public Guid ProfileId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid OperationId { get; set; }

        public virtual Operation Operation { get; set; }

        public virtual Profile Profile { get; set; }
    }
}
