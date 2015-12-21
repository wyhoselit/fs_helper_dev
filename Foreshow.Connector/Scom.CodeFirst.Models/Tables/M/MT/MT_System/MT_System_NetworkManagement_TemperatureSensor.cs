namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$TemperatureSensor")]
    public partial class MT_System_NetworkManagement_TemperatureSensor
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? MajorAlarmThreshold_2AFF32BC_9595_DC86_C6E4_E37849C208F3 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Index_020C23A0_E195_EB5D_81C6_396E8B7B98F7 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Description_A782C9D3_F809_2DED_760B_B56A46256F09 { get; set; }

        [Required]
        [StringLength(256)]
        public string Key_78DD6973_976C_6E0B_CDCF_1CF9DA6A3AD1 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
