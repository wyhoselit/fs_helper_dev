namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ArchiveDataPreserveLegend")]
    public partial class ArchiveDataPreserveLegend
    {
        [Key]
        [Column(Order = 0)]
        public string HiddenLegend { get; set; }

        [Key]
        [Column(Order = 1)]
        public bool Active { get; set; }
    }
}
