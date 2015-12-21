namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2008$Computer_Log")]
    public partial class MT_Microsoft_Windows_Server_2008_Computer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_InstallType_5DB9F8C8_6206_8822_86C1_3DB1FC6E77DD { get; set; }

        [StringLength(256)]
        public string Post_InstallType_5DB9F8C8_6206_8822_86C1_3DB1FC6E77DD { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
