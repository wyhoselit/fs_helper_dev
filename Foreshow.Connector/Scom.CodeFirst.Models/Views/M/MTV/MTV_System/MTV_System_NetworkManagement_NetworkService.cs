namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$NetworkService")]
    public partial class MTV_System_NetworkManagement_NetworkService
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        [StringLength(256)]
        public string BusinessDetailedDescription_BBB19438_4A6A_24C5_B38C_682B19230A96 { get; set; }

        public Guid? Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        [StringLength(256)]
        public string Description_7AF1FD06_ED75_946B_FEC5_6FCA88523E4E { get; set; }

        public bool? IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_E49761C1_3B1B_10EA_4726_B76EE993BA15 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string OwnedByOrganization_489FFC8D_DE2D_3424_EF85_456834AF940E { get; set; }

        public Guid? Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        [StringLength(256)]
        public string ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string ServiceKey_E8A0B8D4_C5ED_CBF1_0490_2C1D008EE60F { get; set; }

        public Guid? Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        [StringLength(256)]
        public string DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }
    }
}
