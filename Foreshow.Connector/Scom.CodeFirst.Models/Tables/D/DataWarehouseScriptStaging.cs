namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataWarehouseScriptStaging")]
    public partial class DataWarehouseScriptStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DataWarehouseScriptId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DataWarehouseScriptName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public string Install { get; set; }

        [Key]
        [Column(Order = 5)]
        public string Uninstall { get; set; }

        public string Upgrade { get; set; }

        public bool? UpgradeUnsupported { get; set; }

        public Guid? DataWarehouseDataSetId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
