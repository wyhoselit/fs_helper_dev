namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DomainTableIndex")]
    public partial class DomainTableIndex
    {
        [Key]
        public int DomainTableIndexRowId { get; set; }

        public int DomainTableRowId { get; set; }

        public int IndexId { get; set; }

        [Required]
        [StringLength(128)]
        public string IndexName { get; set; }

        public int OptimizationFrequencyMinutes { get; set; }

        public DateTime LastConsideredForOptimizationDateTime { get; set; }

        public DateTime CreatedDateTime { get; set; }

        public int? RebuildFillFactor { get; set; }

        public virtual DomainTable DomainTable { get; set; }
    }
}
