namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FavoriteReport")]
    public partial class FavoriteReport
    {
        public Guid FavoriteReportId { get; set; }

        [Required]
        [StringLength(256)]
        public string FavoriteReportName { get; set; }

        [Required]
        public string ReportPath { get; set; }

        [Column(TypeName = "xml")]
        public string ReportParameterValues { get; set; }

        [Required]
        [StringLength(200)]
        public string ReportUserId { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }
    }
}
