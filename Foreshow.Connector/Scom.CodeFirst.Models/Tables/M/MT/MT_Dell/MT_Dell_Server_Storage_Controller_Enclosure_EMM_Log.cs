namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$Storage$Controller$Enclosure$EMM_Log")]
    public partial class MT_Dell_Server_Storage_Controller_Enclosure_EMM_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_FirmwareVersion_4C0375B8_2092_DE44_BDF8_7DF75D4D2057 { get; set; }

        [StringLength(256)]
        public string Post_FirmwareVersion_4C0375B8_2092_DE44_BDF8_7DF75D4D2057 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_ID_AD865415_4885_D15C_B4E6_B93749C27EB9 { get; set; }

        [StringLength(256)]
        public string Post_ID_AD865415_4885_D15C_B4E6_B93749C27EB9 { get; set; }

        [StringLength(256)]
        public string Pre_PartNumber_7DE4FC48_BD8C_C40B_778A_3433840B39B3 { get; set; }

        [StringLength(256)]
        public string Post_PartNumber_7DE4FC48_BD8C_C40B_778A_3433840B39B3 { get; set; }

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
