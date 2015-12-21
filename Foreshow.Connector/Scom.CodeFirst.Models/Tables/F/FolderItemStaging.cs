namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FolderItemStaging")]
    public partial class FolderItemStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid FolderId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid MPElementId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [StringLength(256)]
        public string FolderItemName { get; set; }
    }
}
