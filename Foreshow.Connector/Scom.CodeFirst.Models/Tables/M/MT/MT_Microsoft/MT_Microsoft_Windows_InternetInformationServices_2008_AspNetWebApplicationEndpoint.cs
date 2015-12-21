namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2008$AspNetWebApplicationEndpoint")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebApplicationEndpoint
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Required]
        [StringLength(256)]
        public string ApplicationVRoot_CACCDDFE_9636_36BA_4DE9_1C4B307A89D0 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string Name_376B2894_A8FD_49DA_F3F4_81EA0371102C { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string IISApplicationName_F9716BD5_032B_76BC_7EAA_32E9B3C62FE6 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
