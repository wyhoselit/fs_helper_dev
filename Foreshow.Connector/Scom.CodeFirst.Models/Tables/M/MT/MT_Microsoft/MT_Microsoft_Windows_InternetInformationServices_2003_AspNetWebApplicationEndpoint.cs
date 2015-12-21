namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2003$AspNetWebApplicationEndpoint")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebApplicationEndpoint
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string ApplicationVRoot_C468956C_00CD_C9F1_3C4B_411632E99BA6 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Name_D5C0A6CF_719F_2DE8_9669_CC2626FAB6EB { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string IISApplicationName_B7865750_D7B2_3586_177C_AFF2AAD06CE2 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
