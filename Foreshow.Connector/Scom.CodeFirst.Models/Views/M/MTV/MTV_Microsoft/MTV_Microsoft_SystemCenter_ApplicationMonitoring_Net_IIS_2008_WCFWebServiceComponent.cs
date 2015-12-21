namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$ApplicationMonitoring$Net$IIS$2008$WCFWebServiceComponent")]
    public partial class MTV_Microsoft_SystemCenter_ApplicationMonitoring_Net_IIS_2008_WCFWebServiceComponent
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string ApplicationName_B7DCDE0E_1977_DA53_AD8C_93538540B654 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(512)]
        public string IISApplicationPath_E69B6341_81B7_0A27_CB13_34A8A7F15BAC { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Id_EE996801_C54E_6A13_0F3A_584738E7FB06 { get; set; }
    }
}
