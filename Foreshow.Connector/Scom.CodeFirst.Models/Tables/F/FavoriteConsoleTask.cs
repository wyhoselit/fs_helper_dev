namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class FavoriteConsoleTask
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(200)]
        public string UserSid { get; set; }

        public Guid ConsoleTaskId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string FavoriteConsoleTasksName { get; set; }

        public virtual ConsoleTask ConsoleTask { get; set; }
    }
}
