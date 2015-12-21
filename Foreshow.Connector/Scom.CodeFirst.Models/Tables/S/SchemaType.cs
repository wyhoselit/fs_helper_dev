namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SchemaType")]
    public partial class SchemaType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SchemaType()
        {
            DataWarehouseDatasetSchemaReferences = new HashSet<DataWarehouseDatasetSchemaReference>();
            ModuleTypeSchemaReferences = new HashSet<ModuleTypeSchemaReference>();
            MonitorTypeSchemaReferences = new HashSet<MonitorTypeSchemaReference>();
            TemplateSchemaReferences = new HashSet<TemplateSchemaReference>();
            ViewTypeSchemaReferences = new HashSet<ViewTypeSchemaReference>();
        }

        public Guid SchemaTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string SchemaTypeName { get; set; }

        public byte SchemaTypeAccessibility { get; set; }

        public string SchemaTypeXSD { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DataWarehouseDatasetSchemaReference> DataWarehouseDatasetSchemaReferences { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ModuleTypeSchemaReference> ModuleTypeSchemaReferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MonitorTypeSchemaReference> MonitorTypeSchemaReferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TemplateSchemaReference> TemplateSchemaReferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ViewTypeSchemaReference> ViewTypeSchemaReferences { get; set; }
    }
}
