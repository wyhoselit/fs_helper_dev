namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$Subscription_Log")]
    public partial class MT_Microsoft_SQLServer_2008_Subscription_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Publisher_5F11CA10_AF30_55CA_78F7_E16713116791 { get; set; }

        [StringLength(256)]
        public string Post_Publisher_5F11CA10_AF30_55CA_78F7_E16713116791 { get; set; }

        [StringLength(256)]
        public string Pre_Name_1D18E65A_3329_6825_94D5_CE67352AD364 { get; set; }

        [StringLength(256)]
        public string Post_Name_1D18E65A_3329_6825_94D5_CE67352AD364 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_PublisherDB_C3D59FCA_AF07_8A75_5F87_8D8B187EAD6F { get; set; }

        [StringLength(256)]
        public string Post_PublisherDB_C3D59FCA_AF07_8A75_5F87_8D8B187EAD6F { get; set; }

        [StringLength(256)]
        public string Pre_Publication_BEC93BC9_40F9_B1D2_F2C4_08AC98A2D3D7 { get; set; }

        [StringLength(256)]
        public string Post_Publication_BEC93BC9_40F9_B1D2_F2C4_08AC98A2D3D7 { get; set; }

        [StringLength(256)]
        public string Pre_Distributor_F8A6A45E_820B_EA8B_6860_538D71E7A40F { get; set; }

        [StringLength(256)]
        public string Post_Distributor_F8A6A45E_820B_EA8B_6860_538D71E7A40F { get; set; }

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
