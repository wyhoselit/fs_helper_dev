namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ManagedComputer_Log")]
    public partial class MT_Microsoft_SystemCenter_ManagedComputer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_InstallDirectory_E2B8C073_9B17_6C3F_7B57_D4C10C9CA56D { get; set; }

        [StringLength(256)]
        public string Post_InstallDirectory_E2B8C073_9B17_6C3F_7B57_D4C10C9CA56D { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
