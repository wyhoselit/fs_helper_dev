namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$SoftwareItem")]
    public partial class MTV_System_SoftwareItem
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        public bool IsVirtualApplication_D5F19CD1_22C4_8A47_593F_ADBD64D8026A { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LocaleID_23C78D0C_A837_AFF0_A421_A88AC5820429 { get; set; }

        [StringLength(256)]
        public string MajorVersion_F9D67ADE_7F0F_2A04_AA87_BCE911A39413 { get; set; }

        [StringLength(256)]
        public string MinorVersion_C79C42C0_7BCB_1E2A_0F8B_EF29A152371E { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ProductCode_44CDDF1A_0A33_9F46_85D1_C9EC740C5E78 { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string ProductName_A5E0EFD1_6C10_CE40_F94E_092968332D03 { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string Publisher_CC606490_641D_5F83_AC59_088C7E706264 { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(256)]
        public string VersionString_AF0E8942_772E_7C25_5EFE_B21D6E2E41CE { get; set; }
    }
}
