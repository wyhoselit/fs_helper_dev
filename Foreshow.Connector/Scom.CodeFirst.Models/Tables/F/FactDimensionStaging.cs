namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FactDimensionStaging")]
    public partial class FactDimensionStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid FactId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid FactDimensionId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid DimensionId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }
    }
}
