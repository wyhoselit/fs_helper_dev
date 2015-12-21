namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LinkedReportsView")]
    public partial class LinkedReportsView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid BaseMonitoringReportId { get; set; }

        public Guid? TargetMonitoringClassId { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool Visible { get; set; }

        public string Parameters { get; set; }

        public string ParameterBlock { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime LastModified { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
