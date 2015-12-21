namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LinkedReportStaging")]
    public partial class LinkedReportStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid LinkedReportId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string LinkedReportName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid BaseReportId { get; set; }

        public Guid? Target { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool Visible { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid ManagementPackId { get; set; }

        public string ParameterBlock { get; set; }

        public string Parameters { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
