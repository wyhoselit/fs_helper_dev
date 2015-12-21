namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Module")]
    public partial class Module
    {
        public Guid ModuleId { get; set; }

        [Required]
        [StringLength(256)]
        public string ModuleName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte ModuleRole { get; set; }

        public Guid ModuleTypeId { get; set; }

        public Guid ParentId { get; set; }

        public Guid? TargetTypeId { get; set; }

        [Required]
        public string ModuleConfiguration { get; set; }

        public int ModuleOrder { get; set; }

        public Guid? RunAs { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        public virtual ModuleType ModuleType { get; set; }

        public virtual SecureReference SecureReference { get; set; }
    }
}
