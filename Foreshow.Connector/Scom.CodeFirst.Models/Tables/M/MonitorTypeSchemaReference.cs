namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorTypeSchemaReference")]
    public partial class MonitorTypeSchemaReference
    {
        [Key]
        [Column(Order = 0)]
        public Guid MonitorTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid SchemaTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual MonitorType MonitorType { get; set; }

        public virtual SchemaType SchemaType { get; set; }
    }
}
