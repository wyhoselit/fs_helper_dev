namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$ModularChassis$CMCFreeSlotObj")]
    public partial class MTV_Dell_ModularChassis_CMCFreeSlotObj
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string OccupiedSlots_BE970DB0_3181_3C90_D14E_8548EA593EC1 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string FreeSlots_9C30201C_4954_160C_6442_3A82ACC874AA { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string ExtensionSlots_5EF4BB8F_F6F7_064D_F1D7_9DCD71A274C4 { get; set; }

        [StringLength(256)]
        public string UID_48F78423_4A84_F4BA_EA2C_CA0F909182FE { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
