namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ObjectTemplate")]
    public partial class ObjectTemplate
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ObjectTemplate()
        {
            UserRoleTemplates = new HashSet<UserRoleTemplate>();
        }

        public Guid ObjectTemplateId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string ObjectTemplateName { get; set; }

        public byte Accessibility { get; set; }

        public Guid ObjectTemplateTypeId { get; set; }

        public Guid? ObjectTemplateTypeConstraint { get; set; }

        [Required]
        public string ObjectTemplateSubelementXML { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleTemplate> UserRoleTemplates { get; set; }
    }
}
