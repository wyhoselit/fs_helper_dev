namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$VMHOSTNET")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_VMHOSTNET
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string adapter_1132760C_600E_88A0_C546_98B69050B850 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string duplex_1D8C3154_AE03_DE82_3785_271FAFD8E5F9 { get; set; }

        [StringLength(256)]
        public string hostName_A6D2659D_4763_AADB_D67E_CFB2773B5FA9 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string id_E0E25833_ACCC_1A43_1A4B_D3B345436D7D { get; set; }

        [StringLength(256)]
        public string ipAddress_6DD79FCF_506A_367B_98F4_0FFA480089BC { get; set; }

        [StringLength(256)]
        public string macAddress_4B82F5F6_02B3_399B_A2AF_673B26DBA594 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string speed_40A67B8A_491F_0C33_6DDE_5422DC05A0A6 { get; set; }

        [StringLength(256)]
        public string switchName_CE866C65_4359_8DCF_38CA_9707898B5AE2 { get; set; }

        [StringLength(256)]
        public string id_9C3F073E_F5E6_8FE9_3304_AA63ADBC2808 { get; set; }

        [StringLength(256)]
        public string id_4D1CE244_A8BA_1D94_DC25_353747C848FE { get; set; }
    }
}
