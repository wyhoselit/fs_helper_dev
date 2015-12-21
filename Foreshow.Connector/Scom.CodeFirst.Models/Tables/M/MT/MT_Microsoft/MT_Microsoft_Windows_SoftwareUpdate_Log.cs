namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$SoftwareUpdate_Log")]
    public partial class MT_Microsoft_Windows_SoftwareUpdate_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_ParentVersion_C852C217_2551_634E_6906_C409A16CB344 { get; set; }

        [StringLength(256)]
        public string Post_ParentVersion_C852C217_2551_634E_6906_C409A16CB344 { get; set; }

        [StringLength(256)]
        public string Pre_SupportString_DA4C6A60_3E1C_6429_8297_7D29D924E71D { get; set; }

        [StringLength(256)]
        public string Post_SupportString_DA4C6A60_3E1C_6429_8297_7D29D924E71D { get; set; }

        [StringLength(256)]
        public string Pre_Classification_2D7047D3_DCFD_E8A5_3688_74034880308D { get; set; }

        [StringLength(256)]
        public string Post_Classification_2D7047D3_DCFD_E8A5_3688_74034880308D { get; set; }

        [StringLength(256)]
        public string Pre_ArticleID_4206EE31_63C7_E760_9076_517309D422A5 { get; set; }

        [StringLength(256)]
        public string Post_ArticleID_4206EE31_63C7_E760_9076_517309D422A5 { get; set; }

        [StringLength(256)]
        public string Pre_BulletinID_81E9F65E_A8AD_DECA_A3F8_530B7327CB8E { get; set; }

        [StringLength(256)]
        public string Post_BulletinID_81E9F65E_A8AD_DECA_A3F8_530B7327CB8E { get; set; }

        [StringLength(256)]
        public string Pre_Parent_52C43962_6D09_829A_FA11_BDFCDF409771 { get; set; }

        [StringLength(256)]
        public string Post_Parent_52C43962_6D09_829A_FA11_BDFCDF409771 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
