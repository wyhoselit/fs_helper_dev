namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$Announcement$Config")]
    public partial class MTV_System_Announcement_Config
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Id_9D066A5D_D673_1B08_704B_56C00B96E6C1 { get; set; }

        [StringLength(256)]
        public string TitleBar_351CE01D_6D46_1BB9_336C_AEC8C38AC729 { get; set; }
    }
}
