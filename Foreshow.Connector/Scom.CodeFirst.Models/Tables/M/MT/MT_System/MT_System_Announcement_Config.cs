namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$Announcement$Config")]
    public partial class MT_System_Announcement_Config
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string TitleBar_351CE01D_6D46_1BB9_336C_AEC8C38AC729 { get; set; }

        [Required]
        [StringLength(256)]
        public string Id_9D066A5D_D673_1B08_704B_56C00B96E6C1 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
