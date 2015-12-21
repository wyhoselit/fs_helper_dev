namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$Apm$IIS$2008$WCFServiceApplication")]
    public partial class MTV_Microsoft_SystemCenter_Apm_IIS_2008_WCFServiceApplication
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Name_ABA8A2B4_5F0A_F881_AFDF_7365C38E7D61 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ApplicationVRoot_6BAA7C54_D618_E283_C9A1_F59270F83FC8 { get; set; }

        [StringLength(256)]
        public string IISApplicationName_96E029F4_2722_2B10_A18A_3E08467C0C6D { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
