namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FactStaging")]
    public partial class FactStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid FactId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string FactName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte FactType { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid Domain { get; set; }

        [Key]
        [Column(Order = 6)]
        public byte TimeGrain { get; set; }

        public Guid? SourceType { get; set; }

        public Guid? SourceDimension { get; set; }

        public Guid? Template { get; set; }

        public string FactInnerXML { get; set; }
    }
}
