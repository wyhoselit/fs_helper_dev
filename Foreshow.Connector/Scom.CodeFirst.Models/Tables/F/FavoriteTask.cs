namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class FavoriteTask
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(200)]
        public string UserSid { get; set; }

        public Guid TaskId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string FavoriteTasksName { get; set; }

        public Guid? RootManagedEntityId { get; set; }

        public virtual Task Task { get; set; }
    }
}
