namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DimensionProperty")]
    public partial class DimensionProperty
    {
        public Guid DimensionPropertyId { get; set; }

        public Guid DimensionId { get; set; }

        [Required]
        [StringLength(256)]
        public string DimensionPropertyName { get; set; }

        [StringLength(256)]
        public string PropertyName { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(512)]
        public string PropertyPath { get; set; }

        public bool? IsSlowlyChanging { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }

        public bool? InExcludeList { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
