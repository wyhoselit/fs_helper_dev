namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ServiceLevelObjectiveStaging")]
    public partial class ServiceLevelObjectiveStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ServiceLevelObjectiveId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ServiceLevelObjectiveName { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte ServiceLevelObjectiveType { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ConfigurationGroupId { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid Target { get; set; }

        [Key]
        [Column(Order = 6)]
        public byte Accessibility { get; set; }

        public string ConfigurationXML { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
