namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMGuestContainerLSChild_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMGuestContainerLSChild_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_id_43F52EDB_42F9_2B96_B642_53C5950446C4 { get; set; }

        [StringLength(256)]
        public string Post_id_43F52EDB_42F9_2B96_B642_53C5950446C4 { get; set; }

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
        public string Pre_TaskPath_F7364C7F_94DD_30A4_6EBF_9F905FFE432A { get; set; }

        [StringLength(256)]
        public string Post_TaskPath_F7364C7F_94DD_30A4_6EBF_9F905FFE432A { get; set; }

        [StringLength(256)]
        public string Pre_hostName_901B084D_F0D6_AA84_6085_2E921F87CB07 { get; set; }

        [StringLength(256)]
        public string Post_hostName_901B084D_F0D6_AA84_6085_2E921F87CB07 { get; set; }

        [StringLength(256)]
        public string Pre_nworksCollector_69AA724F_67A7_E371_CCC6_8A6AD310C57D { get; set; }

        [StringLength(256)]
        public string Post_nworksCollector_69AA724F_67A7_E371_CCC6_8A6AD310C57D { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
