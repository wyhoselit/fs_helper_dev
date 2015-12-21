namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeStaging")]
    public partial class ManagedTypeStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagedTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string TypeName { get; set; }

        public Guid? BaseManagedTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsHosted { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool IsAbstract { get; set; }

        [Key]
        [Column(Order = 5)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool IsSingleton { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool IsSealed { get; set; }

        [StringLength(128)]
        public string ManagedTypeTableName { get; set; }

        [StringLength(128)]
        public string ManagedTypeViewName { get; set; }

        public Guid? ParentFolderId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 9)]
        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public bool? IsExtensionType { get; set; }

        public string SearchableXML { get; set; }

        public Guid? HostManagedTypeId { get; set; }
    }
}
