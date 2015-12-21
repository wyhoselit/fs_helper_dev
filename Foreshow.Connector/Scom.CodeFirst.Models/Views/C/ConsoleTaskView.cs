namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ConsoleTaskView")]
    public partial class ConsoleTaskView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool Enabled { get; set; }

        [StringLength(255)]
        public string Application { get; set; }

        public string Parameters { get; set; }

        public string WorkingDirectory { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool RequireOutput { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime LastModified { get; set; }

        public Guid? TargetMonitoringClassId { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
