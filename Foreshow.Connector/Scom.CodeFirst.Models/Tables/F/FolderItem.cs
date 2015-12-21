namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FolderItem")]
    public partial class FolderItem
    {
        [Key]
        [Column(Order = 0)]
        public Guid FolderId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid MPElementId { get; set; }

        public Guid ManagementPackId { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public Guid? FolderItemId { get; set; }

        [StringLength(256)]
        public string FolderItemName { get; set; }

        public virtual Folder Folder { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
