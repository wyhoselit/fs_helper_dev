namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataWarehouseDataset")]
    public partial class DataWarehouseDataset
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DataWarehouseDataset()
        {
            DataWarehouseDatasetSchemaReferences = new HashSet<DataWarehouseDatasetSchemaReference>();
        }

        public Guid DataWarehouseDatasetId { get; set; }

        [Required]
        [StringLength(256)]
        public string DataWarehouseDatasetName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte Accessibility { get; set; }

        [Required]
        public string Configuration { get; set; }

        [Required]
        public string Install { get; set; }

        [Required]
        public string Uninstall { get; set; }

        public string Upgrade { get; set; }

        public bool? UpgradeUnsupported { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DataWarehouseDatasetSchemaReference> DataWarehouseDatasetSchemaReferences { get; set; }
    }
}
