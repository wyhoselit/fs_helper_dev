namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$Storage_Log")]
    public partial class MT_Dell_Server_Storage_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_RemoteAccessIP_0307737D_2FA5_F363_8277_D1022CC9AA24 { get; set; }

        [StringLength(256)]
        public string Post_RemoteAccessIP_0307737D_2FA5_F363_8277_D1022CC9AA24 { get; set; }

        [StringLength(256)]
        public string Pre_ID_6310613B_52DC_0450_1BFF_A97FAC0DAC9F { get; set; }

        [StringLength(256)]
        public string Post_ID_6310613B_52DC_0450_1BFF_A97FAC0DAC9F { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_RemoteSettings_9CE3EEE2_FB5E_5AC6_FEAC_048256FC43C8 { get; set; }

        [StringLength(256)]
        public string Post_RemoteSettings_9CE3EEE2_FB5E_5AC6_FEAC_048256FC43C8 { get; set; }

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
