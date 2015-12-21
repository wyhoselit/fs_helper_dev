namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$AgentVersions")]
    public partial class MT_Microsoft_SystemCenter_AgentVersions
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string CumulativeUpdate_4AD22C44_9721_26BE_F59E_EBDE3B7C54E1 { get; set; }

        [Required]
        [StringLength(256)]
        public string Version_53F95E9F_BD13_BE07_5CA5_63704956B755 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? CountOfVersion_43057297_014C_6AC3_AB84_4CAB00E99AE8 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
