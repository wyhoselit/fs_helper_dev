namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_GroomingConfiguration_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public int? Pre_RetentionPeriodInMinutes { get; set; }

        public int? Post_RetentionPeriodInMinutes { get; set; }

        [StringLength(256)]
        public string Pre_StoredProcedure { get; set; }

        [StringLength(256)]
        public string Post_StoredProcedure { get; set; }

        public string Pre_Criteria { get; set; }

        public string Post_Criteria { get; set; }

        public bool? Pre_IsInternal { get; set; }

        public bool? Post_IsInternal { get; set; }

        public Guid? Pre_TargetId { get; set; }

        public Guid? Post_TargetId { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public int? Pre_BatchSize { get; set; }

        public int? Post_BatchSize { get; set; }

        public Guid? Pre_Category { get; set; }

        public Guid? Post_Category { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
