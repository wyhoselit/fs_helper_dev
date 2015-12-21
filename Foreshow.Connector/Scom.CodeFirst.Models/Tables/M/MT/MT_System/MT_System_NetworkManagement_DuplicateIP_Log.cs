namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$DuplicateIP_Log")]
    public partial class MT_System_NetworkManagement_DuplicateIP_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_DuplicatedBySystems_BB5B7F39_AD7A_AD69_60AC_768DF7491FC0 { get; set; }

        [StringLength(256)]
        public string Post_DuplicatedBySystems_BB5B7F39_AD7A_AD69_60AC_768DF7491FC0 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
