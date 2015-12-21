namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataWarehouseDatasetSchemaReference")]
    public partial class DataWarehouseDatasetSchemaReference
    {
        [Key]
        [Column(Order = 0)]
        public Guid DataWarehouseDatasetId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid SchemaTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual DataWarehouseDataset DataWarehouseDataset { get; set; }

        public virtual SchemaType SchemaType { get; set; }
    }
}
