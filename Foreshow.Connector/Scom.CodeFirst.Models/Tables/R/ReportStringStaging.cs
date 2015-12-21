namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportStringStaging")]
    public partial class ReportStringStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ReportStringId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ReportId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string ReportStringName { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
