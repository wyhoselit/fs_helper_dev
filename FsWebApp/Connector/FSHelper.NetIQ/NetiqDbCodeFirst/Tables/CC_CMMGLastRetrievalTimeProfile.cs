namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_CMMGLastRetrievalTimeProfile
    {
        [Key]
        [Column(Order = 0)]
        public DateTime SQLTime { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LocalMGID { get; set; }

        public int? OldServerTime { get; set; }

        public int? NewServerTime { get; set; }

        public int? OldEventTime { get; set; }

        public int? NewEventTime { get; set; }

        public int? OldJobTime { get; set; }

        public int? NewJobTime { get; set; }

        [StringLength(255)]
        public string ApplicationName { get; set; }

        [StringLength(255)]
        public string UserName { get; set; }
    }
}
