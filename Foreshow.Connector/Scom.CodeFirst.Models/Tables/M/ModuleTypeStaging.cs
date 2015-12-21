namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ModuleTypeStaging")]
    public partial class ModuleTypeStaging
    {
        [Key]
        public Guid ModuleTypeId { get; set; }

        public Guid? ManagementPackId { get; set; }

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

        public Guid? Assembly { get; set; }
    }
}
