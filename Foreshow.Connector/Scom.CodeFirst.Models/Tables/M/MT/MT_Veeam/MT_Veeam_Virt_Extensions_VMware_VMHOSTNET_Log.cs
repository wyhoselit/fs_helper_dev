namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMHOSTNET_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMHOSTNET_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_macAddress_4B82F5F6_02B3_399B_A2AF_673B26DBA594 { get; set; }

        [StringLength(256)]
        public string Post_macAddress_4B82F5F6_02B3_399B_A2AF_673B26DBA594 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_switchName_CE866C65_4359_8DCF_38CA_9707898B5AE2 { get; set; }

        [StringLength(256)]
        public string Post_switchName_CE866C65_4359_8DCF_38CA_9707898B5AE2 { get; set; }

        [StringLength(256)]
        public string Pre_duplex_1D8C3154_AE03_DE82_3785_271FAFD8E5F9 { get; set; }

        [StringLength(256)]
        public string Post_duplex_1D8C3154_AE03_DE82_3785_271FAFD8E5F9 { get; set; }

        [StringLength(256)]
        public string Pre_ipAddress_6DD79FCF_506A_367B_98F4_0FFA480089BC { get; set; }

        [StringLength(256)]
        public string Post_ipAddress_6DD79FCF_506A_367B_98F4_0FFA480089BC { get; set; }

        [StringLength(256)]
        public string Pre_hostName_A6D2659D_4763_AADB_D67E_CFB2773B5FA9 { get; set; }

        [StringLength(256)]
        public string Post_hostName_A6D2659D_4763_AADB_D67E_CFB2773B5FA9 { get; set; }

        [StringLength(256)]
        public string Pre_speed_40A67B8A_491F_0C33_6DDE_5422DC05A0A6 { get; set; }

        [StringLength(256)]
        public string Post_speed_40A67B8A_491F_0C33_6DDE_5422DC05A0A6 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_adapter_1132760C_600E_88A0_C546_98B69050B850 { get; set; }

        [StringLength(256)]
        public string Post_adapter_1132760C_600E_88A0_C546_98B69050B850 { get; set; }

        [StringLength(256)]
        public string Pre_id_E0E25833_ACCC_1A43_1A4B_D3B345436D7D { get; set; }

        [StringLength(256)]
        public string Post_id_E0E25833_ACCC_1A43_1A4B_D3B345436D7D { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
