namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypePropertyAndStagingView")]
    public partial class ManagedTypePropertyAndStagingView
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagedTypePropertyId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagedTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string ManagedTypePropertyName { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsPrimaryKey { get; set; }

        public bool? IsCaseSensitive { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte PropertyType { get; set; }

        public int? PropertyLength { get; set; }

        public int? PropertyMinLength { get; set; }

        public byte? PropertyScale { get; set; }

        [StringLength(128)]
        public string ColumnName { get; set; }

        public int? ColumnOrder { get; set; }

        public bool? Required { get; set; }

        public bool? IsAutoIncrement { get; set; }

        public bool? Optimized { get; set; }

        public int? MinValue { get; set; }

        public int? MaxValue { get; set; }

        [StringLength(255)]
        public string RegEx { get; set; }

        public Guid? EnumTypeId { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }
    }
}
