namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Measure")]
    public partial class Measure
    {
        public Guid MeasureId { get; set; }

        [Required]
        [StringLength(256)]
        public string MeasureName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte Accessibility { get; set; }

        public byte Aggregation { get; set; }

        [Required]
        [StringLength(256)]
        public string DataTypeName { get; set; }

        public bool Nullable { get; set; }

        public byte DataType { get; set; }

        public int? MaxLength { get; set; }

        public int? MinLength { get; set; }

        public byte? Scale { get; set; }

        public int? MinValue { get; set; }

        public int? MaxValue { get; set; }

        public bool? CaseSensitive { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
