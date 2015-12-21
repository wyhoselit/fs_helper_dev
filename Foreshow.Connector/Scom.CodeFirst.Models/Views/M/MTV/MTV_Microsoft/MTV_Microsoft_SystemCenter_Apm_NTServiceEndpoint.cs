namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$Apm$NTServiceEndpoint")]
    public partial class MTV_Microsoft_SystemCenter_Apm_NTServiceEndpoint
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string DisplayName_A45C4681_E80A_4607_63AF_DF251F053AAC { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public string ServiceProcessName_1A855131_1FD1_D87C_AAFF_A1E67CE5D9E3 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ServiceName_DE79E2EA_8E0F_6F62_A835_0C4085477FBC { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
