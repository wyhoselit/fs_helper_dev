namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FactDegenerateDimension")]
    public partial class FactDegenerateDimension
    {
        public Guid FactId { get; set; }

        public Guid FactDegenerateDimensionId { get; set; }

        [Required]
        [StringLength(256)]
        public string FactDegenerateDimensionName { get; set; }

        public Guid ManagementPackId { get; set; }

        public bool? IsCaseSensitive { get; set; }

        public bool? Nullable { get; set; }

        public byte DataType { get; set; }

        public int? MaxLength { get; set; }

        public int? MinLength { get; set; }

        public byte? Scale { get; set; }

        public int? MinValue { get; set; }

        public int? MaxValue { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual Fact Fact { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
