namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$ProcUnit_Log")]
    public partial class MT_Dell_Server_ProcUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Model_20263E91_2373_045A_35A3_415A20AD1DE3 { get; set; }

        [StringLength(256)]
        public string Post_Model_20263E91_2373_045A_35A3_415A20AD1DE3 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_MaxClockSpeed_1F023EC3_E907_7F45_D38A_86EA44FADCE1 { get; set; }

        [StringLength(256)]
        public string Post_MaxClockSpeed_1F023EC3_E907_7F45_D38A_86EA44FADCE1 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_3B219D80_38AE_5173_828C_A53204956C08 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_3B219D80_38AE_5173_828C_A53204956C08 { get; set; }

        [StringLength(256)]
        public string Pre_Family_F1DD03B0_E452_FD93_A220_1665691E77E3 { get; set; }

        [StringLength(256)]
        public string Post_Family_F1DD03B0_E452_FD93_A220_1665691E77E3 { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_8059A328_0E0F_C6A2_CFA4_FDFB780DF4BA { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_8059A328_0E0F_C6A2_CFA4_FDFB780DF4BA { get; set; }

        [StringLength(256)]
        public string Pre_NumberOfProcessorCores_65BEE547_A039_D1EA_C8D2_309D9ECAF94A { get; set; }

        [StringLength(256)]
        public string Post_NumberOfProcessorCores_65BEE547_A039_D1EA_C8D2_309D9ECAF94A { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
