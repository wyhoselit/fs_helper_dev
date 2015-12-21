namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$Announcement$Config_Log")]
    public partial class MT_System_Announcement_Config_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_TitleBar_351CE01D_6D46_1BB9_336C_AEC8C38AC729 { get; set; }

        [StringLength(256)]
        public string Post_TitleBar_351CE01D_6D46_1BB9_336C_AEC8C38AC729 { get; set; }

        [StringLength(256)]
        public string Pre_Id_9D066A5D_D673_1B08_704B_56C00B96E6C1 { get; set; }

        [StringLength(256)]
        public string Post_Id_9D066A5D_D673_1B08_704B_56C00B96E6C1 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
