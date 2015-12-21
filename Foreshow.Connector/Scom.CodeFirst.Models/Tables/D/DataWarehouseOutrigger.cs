namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataWarehouseOutrigger")]
    public partial class DataWarehouseOutrigger
    {
        public Guid DataWarehouseOutriggerId { get; set; }

        [Required]
        [StringLength(256)]
        public string DataWarehouseOutriggerName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte Accessibility { get; set; }

        public string OutriggerInnerXML { get; set; }

        public Guid? Template { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
