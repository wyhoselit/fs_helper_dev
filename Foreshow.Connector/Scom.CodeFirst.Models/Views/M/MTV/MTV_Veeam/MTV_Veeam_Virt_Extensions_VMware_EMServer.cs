namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$EMServer")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_EMServer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ui_uri_25A142EA_C036_1A06_743E_76D2C56232E2 { get; set; }

        [StringLength(256)]
        public string version_24111542_2139_92F2_1974_921C4BF8B090 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
