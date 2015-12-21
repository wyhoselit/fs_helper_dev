namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ManagedComputer")]
    public partial class MT_Microsoft_SystemCenter_ManagedComputer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string InstallDirectory_E2B8C073_9B17_6C3F_7B57_D4C10C9CA56D { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
