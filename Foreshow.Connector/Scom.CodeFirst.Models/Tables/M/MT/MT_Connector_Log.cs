namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_Connector_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public bool? Pre_Outgoing { get; set; }

        public bool? Post_Outgoing { get; set; }

        public bool? Pre_DiscoveryDataIsShared { get; set; }

        public bool? Post_DiscoveryDataIsShared { get; set; }

        public bool? Pre_DiscoveryDataIsManaged { get; set; }

        public bool? Post_DiscoveryDataIsManaged { get; set; }

        [StringLength(256)]
        public string Pre_Description { get; set; }

        [StringLength(256)]
        public string Post_Description { get; set; }

        [StringLength(256)]
        public string Pre_Name { get; set; }

        [StringLength(256)]
        public string Post_Name { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public bool? Pre_Incoming { get; set; }

        public bool? Post_Incoming { get; set; }

        [StringLength(256)]
        public string Pre_Id { get; set; }

        [StringLength(256)]
        public string Post_Id { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
