namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$WebApplicationSolutions$WebTestGrouperByLocation")]
    public partial class MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGrouperByLocation
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [Required]
        [StringLength(36)]
        public string InstanceId_00C7EB1B_4714_DBA1_A645_38B0F47178E0 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ScopeId_67E8DA3A_3FEE_66C0_7816_C40C31F93FF7 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
