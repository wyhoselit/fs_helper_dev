namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ModuleType")]
    public partial class ModuleType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ModuleType()
        {
            Modules = new HashSet<Module>();
            ModuleTypeSchemaReferences = new HashSet<ModuleTypeSchemaReference>();
            OverrideableParameters = new HashSet<OverrideableParameter>();
        }

        public Guid ModuleTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string MDTName { get; set; }

        public Guid? MDTOutputDatatypeId { get; set; }

        public byte MDTAccessibility { get; set; }

        public byte MDTRole { get; set; }

        public bool MDTCanGuaranteeDelivery { get; set; }

        public bool MDTIncludeSchemaTypes { get; set; }

        public bool MDTPassThrough { get; set; }

        public bool MDTStateful { get; set; }

        public bool MDTTriggerOnly { get; set; }

        public bool MDTBatching { get; set; }

        public string MDTConfigurationXSD { get; set; }

        public string MDTImplementationXML { get; set; }

        public string MDTInputTypes { get; set; }

        public Guid? MDTRunAs { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public Guid? Assembly { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Module> Modules { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ModuleTypeSchemaReference> ModuleTypeSchemaReferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OverrideableParameter> OverrideableParameters { get; set; }
    }
}
