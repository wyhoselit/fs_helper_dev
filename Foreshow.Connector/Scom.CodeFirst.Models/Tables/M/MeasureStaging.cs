namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MeasureStaging")]
    public partial class MeasureStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid MeasureId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string MeasureName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte Aggregation { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(256)]
        public string DataTypeName { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool Nullable { get; set; }

        [Key]
        [Column(Order = 7)]
        public byte DataType { get; set; }

        public int? MaxLength { get; set; }

        public int? MinLength { get; set; }

        public byte? Scale { get; set; }

        public int? MinValue { get; set; }

        public int? MaxValue { get; set; }

        public bool? CaseSensitive { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }
    }
}
