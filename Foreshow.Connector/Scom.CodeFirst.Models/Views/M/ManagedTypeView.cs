namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeView")]
    public partial class ManagedTypeView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        public Guid? BaseMonitoringClassId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool Hosted { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool Abstract { get; set; }

        [Key]
        [Column(Order = 5)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool Singleton { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool Sealed { get; set; }

        [StringLength(128)]
        public string ManagedTypeTableName { get; set; }

        [StringLength(128)]
        public string ManagedTypeViewName { get; set; }

        public Guid? ParentFolderId { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 9)]
        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
