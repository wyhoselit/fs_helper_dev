namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class View
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public View()
        {
            FavoriteViews = new HashSet<FavoriteView>();
            UserRoleViews = new HashSet<UserRoleView>();
        }

        public Guid ViewId { get; set; }

        public Guid ViewTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string ViewName { get; set; }

        public bool ViewEnabled { get; set; }

        [Required]
        [StringLength(100)]
        public string ViewCategory { get; set; }

        public byte ViewAccessibility { get; set; }

        [StringLength(200)]
        public string ViewUserId { get; set; }

        public Guid? TargetManagedTypeId { get; set; }

        public bool ViewVisible { get; set; }

        public string ConfigurationXML { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<FavoriteView> FavoriteViews { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleView> UserRoleViews { get; set; }

        public virtual ViewSetting ViewSetting { get; set; }
    }
}
