namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$CM$SQM$SQMListener")]
    public partial class MTV_Microsoft_SystemCenter_CM_SQM_SQMListener
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Port_75E2F693_A225_EC71_7765_058F641A8872 { get; set; }

        [StringLength(256)]
        public string Protocol_C85456AE_6726_AB8B_4EDE_08DA274FB42A { get; set; }

        public bool? UseWindowsAuth_D2052B38_E662_54ED_89CE_193A248F52D5 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
