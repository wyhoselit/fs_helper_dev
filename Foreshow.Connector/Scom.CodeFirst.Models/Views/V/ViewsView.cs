namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ViewsView")]
    public partial class ViewsView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid MonitoringViewTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool Enabled { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(100)]
        public string Category { get; set; }

        public Guid? TargetMonitoringClassId { get; set; }

        public string ConfigurationXml { get; set; }

        [Key]
        [Column(Order = 6)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool Visible { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 9)]
        public DateTime LastModified { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
