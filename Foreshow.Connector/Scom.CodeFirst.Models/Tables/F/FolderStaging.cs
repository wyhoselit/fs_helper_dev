namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FolderStaging")]
    public partial class FolderStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid FolderId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string FolderName { get; set; }

        public Guid? ParentFolderId { get; set; }

        [Key]
        [Column(Order = 2)]
        public bool IsSealed { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte FolderAccessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
