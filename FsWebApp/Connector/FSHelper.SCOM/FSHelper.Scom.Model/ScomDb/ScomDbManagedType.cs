using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FSHelper.Scom.Model
{
    [Table("ManagedType")]
    public class ScomDbManagedType
    {
        [Key]
        public Guid ManagedTypeId { get; set; }

        [Required]
        [StringLength(256)]
        public string TypeName { get; set; }

        public Guid? BaseManagedTypeId { get; set; }
        public Guid ManagementPackId { get; set; }
        public bool IsHosted { get; set; }
        public bool IsAbstract { get; set; }
        public byte Accessibility { get; set; }
        public bool IsSingleton { get; set; }
        public bool IsSealed { get; set; }
        public bool IsDeleted { get; set; }

        [StringLength(128)]
        public string ManagedTypeTableName { get; set; }

        [StringLength(128)]
        public string ManagedTypeViewName { get; set; }

        public Guid? ParentFolderId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }
        public DateTime PolicyTimestamp { get; set; }
        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public bool? IsExtensionType { get; set; }
        public string SearchableXML { get; set; }
    }
}