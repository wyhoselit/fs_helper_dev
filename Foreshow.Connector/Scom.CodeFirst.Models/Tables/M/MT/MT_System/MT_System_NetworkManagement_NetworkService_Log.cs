namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetworkService_Log")]
    public partial class MT_System_NetworkManagement_NetworkService_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Key_E49761C1_3B1B_10EA_4726_B76EE993BA15 { get; set; }

        [StringLength(256)]
        public string Post_Key_E49761C1_3B1B_10EA_4726_B76EE993BA15 { get; set; }

        [StringLength(256)]
        public string Pre_AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        [StringLength(256)]
        public string Post_AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        public Guid? Pre_Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        public Guid? Post_Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        public bool? Pre_IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        public bool? Post_IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string Post_ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceKey_E8A0B8D4_C5ED_CBF1_0490_2C1D008EE60F { get; set; }

        [StringLength(256)]
        public string Post_ServiceKey_E8A0B8D4_C5ED_CBF1_0490_2C1D008EE60F { get; set; }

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
        public string Pre_Description_7AF1FD06_ED75_946B_FEC5_6FCA88523E4E { get; set; }

        [StringLength(256)]
        public string Post_Description_7AF1FD06_ED75_946B_FEC5_6FCA88523E4E { get; set; }

        public Guid? Pre_Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        public Guid? Post_Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        public Guid? Pre_Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        public Guid? Post_Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
