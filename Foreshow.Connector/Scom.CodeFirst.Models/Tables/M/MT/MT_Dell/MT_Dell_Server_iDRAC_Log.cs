namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$iDRAC_Log")]
    public partial class MT_Dell_Server_iDRAC_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_LCCVersion_EE1E5FD5_E1B8_8F80_9873_BD1576E75AE4 { get; set; }

        [StringLength(256)]
        public string Post_LCCVersion_EE1E5FD5_E1B8_8F80_9873_BD1576E75AE4 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_vFlashStorageSize_D9DC02AE_0916_2DDF_B473_4708E4E1D468 { get; set; }

        [StringLength(256)]
        public string Post_vFlashStorageSize_D9DC02AE_0916_2DDF_B473_4708E4E1D468 { get; set; }

        [StringLength(256)]
        public string Pre_ID_5CCCD232_B452_8C0D_4CC2_5129DEAE4E9E { get; set; }

        [StringLength(256)]
        public string Post_ID_5CCCD232_B452_8C0D_4CC2_5129DEAE4E9E { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_FirmwareVersion_F4A4459F_F543_2EEC_BA67_9CB0CE0C9354 { get; set; }

        [StringLength(256)]
        public string Post_FirmwareVersion_F4A4459F_F543_2EEC_BA67_9CB0CE0C9354 { get; set; }

        [StringLength(256)]
        public string Pre_Model_D28A14C2_5F19_5212_4DCB_DC7D3D15DB1A { get; set; }

        [StringLength(256)]
        public string Post_Model_D28A14C2_5F19_5212_4DCB_DC7D3D15DB1A { get; set; }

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
