namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ConsoleTask")]
    public partial class ConsoleTask
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ConsoleTask()
        {
            FavoriteConsoleTasks = new HashSet<FavoriteConsoleTask>();
            UserRoleConsoleTasks = new HashSet<UserRoleConsoleTask>();
        }

        public Guid ConsoleTaskId { get; set; }

        [Required]
        [StringLength(256)]
        public string ConsoleTaskName { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid? TargetId { get; set; }

        public byte ConsoleTaskAccessibility { get; set; }

        public bool ConsoleTaskEnabled { get; set; }

        [StringLength(255)]
        public string ConsoleTaskApplication { get; set; }

        public string ConsoleTaskParameters { get; set; }

        public string ConsoleTaskWorkingDirectory { get; set; }

        public bool RequireOutput { get; set; }

        public byte Category { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public Guid? Assembly { get; set; }

        [StringLength(256)]
        public string Handler { get; set; }

        public string Criteria { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<FavoriteConsoleTask> FavoriteConsoleTasks { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleConsoleTask> UserRoleConsoleTasks { get; set; }
    }
}
