namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataWarehouseScript")]
    public partial class DataWarehouseScript
    {
        public Guid DataWarehouseScriptId { get; set; }

        [Required]
        [StringLength(256)]
        public string DataWarehouseScriptName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte Accessibility { get; set; }

        [Required]
        public string Install { get; set; }

        [Required]
        public string Uninstall { get; set; }

        public string Upgrade { get; set; }

        public bool? UpgradeUnsupported { get; set; }

        public Guid? DataWarehouseDataSetId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
