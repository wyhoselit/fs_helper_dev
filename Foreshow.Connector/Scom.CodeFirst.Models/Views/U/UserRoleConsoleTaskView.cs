namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleConsoleTaskView")]
    public partial class UserRoleConsoleTaskView
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ConsoleTaskId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }
    }
}
