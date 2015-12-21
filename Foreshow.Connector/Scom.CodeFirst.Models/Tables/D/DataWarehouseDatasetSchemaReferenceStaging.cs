namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataWarehouseDatasetSchemaReferenceStaging")]
    public partial class DataWarehouseDatasetSchemaReferenceStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DataWarehouseDatasetId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid SchemaTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
