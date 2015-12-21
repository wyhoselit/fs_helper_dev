namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Warehouse$Cube$CubeMetadata")]
    public partial class MT_Microsoft_SystemCenter_Warehouse_Cube_CubeMetadata
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public int? DateKeyBoundary_E45C669F_3D4B_0162_B55F_3AD7387ED56E { get; set; }

        public Guid? CubeSchemaState_B003A732_12E0_8748_9B6D_D80589142C0E { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
