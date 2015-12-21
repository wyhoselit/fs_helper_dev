namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$6$2$AspNetWebServiceEndpoint")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebServiceEndpoint
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Required]
        [StringLength(256)]
        public string ApplicationVRoot_571F718E_9B18_D9A4_5BD3_B64E94DE228B { get; set; }

        [StringLength(256)]
        public string Name_4774504B_EBFA_07D6_C5CF_225BB3249D27 { get; set; }

        [StringLength(256)]
        public string IISApplicationName_9255CB4F_4EFB_761B_DF07_6A823B8A8663 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
