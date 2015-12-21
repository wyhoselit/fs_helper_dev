namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Warehouse$Cube$CubeMetadata_Log")]
    public partial class MT_Microsoft_SystemCenter_Warehouse_Cube_CubeMetadata_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public int? Pre_DateKeyBoundary_E45C669F_3D4B_0162_B55F_3AD7387ED56E { get; set; }

        public int? Post_DateKeyBoundary_E45C669F_3D4B_0162_B55F_3AD7387ED56E { get; set; }

        public Guid? Pre_CubeSchemaState_B003A732_12E0_8748_9B6D_D80589142C0E { get; set; }

        public Guid? Post_CubeSchemaState_B003A732_12E0_8748_9B6D_D80589142C0E { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
