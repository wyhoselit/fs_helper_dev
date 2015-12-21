namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$Storage$Controller$Connector_Log")]
    public partial class MT_Dell_Server_Storage_Controller_Connector_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Termination_D36D51AE_FE13_AA03_F53A_B6D0BA57C4A0 { get; set; }

        [StringLength(256)]
        public string Post_Termination_D36D51AE_FE13_AA03_F53A_B6D0BA57C4A0 { get; set; }

        [StringLength(256)]
        public string Pre_ID_FBA105D8_1DEB_01B3_BD50_57A5B9BB73AE { get; set; }

        [StringLength(256)]
        public string Post_ID_FBA105D8_1DEB_01B3_BD50_57A5B9BB73AE { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_SCSIRate_27AF6D5C_3BD7_59B8_7230_222ABE2E6CCC { get; set; }

        [StringLength(256)]
        public string Post_SCSIRate_27AF6D5C_3BD7_59B8_7230_222ABE2E6CCC { get; set; }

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
