namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$TieredManagementGroup")]
    public partial class MT_Microsoft_SystemCenter_TieredManagementGroup
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        public bool? IsAvailableForConnectors_D5EA34B9_1289_C8A5_7639_FFA563E9C6ED { get; set; }

        public Guid? Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        [StringLength(256)]
        public string RunAsId_A3CB0015_7DC7_0FFE_DF71_A196CAF7B648 { get; set; }

        public bool? IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Required]
        [StringLength(256)]
        public string Name_5FFCA45D_7CBD_BF32_3A26_396D10442498 { get; set; }

        [StringLength(256)]
        public string ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string Id_DD5C5B49_A885_7D26_30D1_D82B04611A09 { get; set; }

        [StringLength(256)]
        public string OwnedByOrganization_489FFC8D_DE2D_3424_EF85_456834AF940E { get; set; }

        [StringLength(256)]
        public string BusinessDetailedDescription_BBB19438_4A6A_24C5_B38C_682B19230A96 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string ConnectString_C8E5C68A_FD88_9395_0B6E_D371C5026B31 { get; set; }

        public Guid? Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        public Guid? Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
