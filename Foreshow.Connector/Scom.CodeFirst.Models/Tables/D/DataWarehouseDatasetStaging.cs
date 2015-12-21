namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataWarehouseDatasetStaging")]
    public partial class DataWarehouseDatasetStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DataWarehouseDatasetId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DataWarehouseDatasetName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public string Configuration { get; set; }

        [Key]
        [Column(Order = 5)]
        public string Install { get; set; }

        [Key]
        [Column(Order = 6)]
        public string Uninstall { get; set; }

        public string Upgrade { get; set; }

        public bool? UpgradeUnsupported { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
