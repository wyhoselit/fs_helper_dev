namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$Detailed$ProcUnit_Log")]
    public partial class MT_Dell_WindowsServer_Detailed_ProcUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_FD2F913D_7BAF_8094_9515_0FCC8F564362 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_FD2F913D_7BAF_8094_9515_0FCC8F564362 { get; set; }

        [StringLength(256)]
        public string Pre_Family_08164072_3B28_B802_CA5B_AC311B5F4773 { get; set; }

        [StringLength(256)]
        public string Post_Family_08164072_3B28_B802_CA5B_AC311B5F4773 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_MaxClockSpeed_5BD47E8A_8D3E_47AC_EBE4_52754F36DD10 { get; set; }

        [StringLength(256)]
        public string Post_MaxClockSpeed_5BD47E8A_8D3E_47AC_EBE4_52754F36DD10 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
