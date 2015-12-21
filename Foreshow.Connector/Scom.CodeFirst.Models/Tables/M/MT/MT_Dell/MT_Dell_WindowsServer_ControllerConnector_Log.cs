namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$ControllerConnector_Log")]
    public partial class MT_Dell_WindowsServer_ControllerConnector_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_SCSIRate_5871CB41_A4C7_728D_6FFA_32B3CD299F22 { get; set; }

        [StringLength(256)]
        public string Post_SCSIRate_5871CB41_A4C7_728D_6FFA_32B3CD299F22 { get; set; }

        [StringLength(256)]
        public string Pre_Termination_3DBD173F_7175_DCD3_1D2F_3C466E0F1E09 { get; set; }

        [StringLength(256)]
        public string Post_Termination_3DBD173F_7175_DCD3_1D2F_3C466E0F1E09 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_ID_29FCCA03_BAB5_386E_3CD5_473A4A06A423 { get; set; }

        [StringLength(256)]
        public string Post_ID_29FCCA03_BAB5_386E_3CD5_473A4A06A423 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ConnectorType_1BE87C0A_9C3D_99C8_3171_F87AD53EEC7A { get; set; }

        [StringLength(256)]
        public string Post_ConnectorType_1BE87C0A_9C3D_99C8_3171_F87AD53EEC7A { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
