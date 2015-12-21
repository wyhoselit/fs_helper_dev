namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_eXcSoftware$nonWindows$nonWindowsObject$AVAILABILITY")]
    public partial class MTV_eXcSoftware_nonWindows_nonWindowsObject_AVAILABILITY
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name_8FDF7BD4_4DB1_9C88_2951_9BE8A0E11977 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Name_FA0A27B5_2D26_4F38_60A2_962BB1219667 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
