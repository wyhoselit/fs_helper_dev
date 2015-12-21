namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorTypeStaging")]
    public partial class MonitorTypeStaging
    {
        [Key]
        public Guid MonitorTypeId { get; set; }

        public Guid? ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string MNTName { get; set; }

        public byte MNTAccessibility { get; set; }

        public string MNTConfigurationXSD { get; set; }

        public string MNTImplementationXML { get; set; }

        public Guid? MNTRunAs { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
