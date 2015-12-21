namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FactDegenerateDimensionStaging")]
    public partial class FactDegenerateDimensionStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid FactId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid FactDegenerateDimensionId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string FactDegenerateDimensionName { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }

        public bool? IsCaseSensitive { get; set; }

        public bool? Nullable { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte DataType { get; set; }

        public int? MaxLength { get; set; }

        public int? MinLength { get; set; }

        public byte? Scale { get; set; }

        public int? MinValue { get; set; }

        public int? MaxValue { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }
    }
}
