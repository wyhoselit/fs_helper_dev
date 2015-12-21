namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataWarehouseOutriggerStaging")]
    public partial class DataWarehouseOutriggerStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DataWarehouseOutriggerId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DataWarehouseOutriggerName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        public Guid? Template { get; set; }

        public string OutriggerInnerXML { get; set; }
    }
}
