namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$TieredManagementGroup_Log")]
    public partial class MT_Microsoft_SystemCenter_TieredManagementGroup_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        [StringLength(256)]
        public string Post_AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        public bool? Pre_IsAvailableForConnectors_D5EA34B9_1289_C8A5_7639_FFA563E9C6ED { get; set; }

        public bool? Post_IsAvailableForConnectors_D5EA34B9_1289_C8A5_7639_FFA563E9C6ED { get; set; }

        public Guid? Pre_Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        public Guid? Post_Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        [StringLength(256)]
        public string Pre_RunAsId_A3CB0015_7DC7_0FFE_DF71_A196CAF7B648 { get; set; }

        [StringLength(256)]
        public string Post_RunAsId_A3CB0015_7DC7_0FFE_DF71_A196CAF7B648 { get; set; }

        public bool? Pre_IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        public bool? Post_IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Name_5FFCA45D_7CBD_BF32_3A26_396D10442498 { get; set; }

        [StringLength(256)]
        public string Post_Name_5FFCA45D_7CBD_BF32_3A26_396D10442498 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string Post_ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string Pre_Id_DD5C5B49_A885_7D26_30D1_D82B04611A09 { get; set; }

        [StringLength(256)]
        public string Post_Id_DD5C5B49_A885_7D26_30D1_D82B04611A09 { get; set; }

        [StringLength(256)]
        public string Pre_OwnedByOrganization_489FFC8D_DE2D_3424_EF85_456834AF940E { get; set; }

        [StringLength(256)]
        public string Post_OwnedByOrganization_489FFC8D_DE2D_3424_EF85_456834AF940E { get; set; }

        [StringLength(256)]
        public string Pre_BusinessDetailedDescription_BBB19438_4A6A_24C5_B38C_682B19230A96 { get; set; }

        [StringLength(256)]
        public string Post_BusinessDetailedDescription_BBB19438_4A6A_24C5_B38C_682B19230A96 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ConnectString_C8E5C68A_FD88_9395_0B6E_D371C5026B31 { get; set; }

        [StringLength(256)]
        public string Post_ConnectString_C8E5C68A_FD88_9395_0B6E_D371C5026B31 { get; set; }

        public Guid? Pre_Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        public Guid? Post_Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        public Guid? Pre_Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        public Guid? Post_Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
