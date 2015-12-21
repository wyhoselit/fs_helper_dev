namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Task")]
    public partial class Task
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Task()
        {
            FavoriteTasks = new HashSet<FavoriteTask>();
            JobStatus = new HashSet<JobStatu>();
            UserRoleTasks = new HashSet<UserRoleTask>();
        }

        public Guid TaskId { get; set; }

        [Required]
        [StringLength(256)]
        public string TaskName { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid TargetManagedEntityType { get; set; }

        [Required]
        [StringLength(100)]
        public string TaskCategory { get; set; }

        public byte TaskAccessibility { get; set; }

        public bool TaskEnabled { get; set; }

        public int TimeOut { get; set; }

        public Guid? RunLocation { get; set; }

        public bool? CanSuspend { get; set; }

        public bool? CanCancel { get; set; }

        public Guid? RunAs { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public bool TaskRemotable { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<FavoriteTask> FavoriteTasks { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<JobStatu> JobStatus { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleTask> UserRoleTasks { get; set; }
    }
}
