namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DimensionPropertyStaging")]
    public partial class DimensionPropertyStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DimensionPropertyId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid DimensionId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string DimensionPropertyName { get; set; }

        [StringLength(256)]
        public string PropertyName { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(512)]
        public string PropertyPath { get; set; }

        public bool? IsSlowlyChanging { get; set; }

        public bool? InExcludeList { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }
    }
}
