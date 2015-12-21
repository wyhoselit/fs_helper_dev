namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Rule
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Rule()
        {
            AlertSubscriptionStates = new HashSet<AlertSubscriptionState>();
            PerformanceSignatures = new HashSet<PerformanceSignature>();
            PerformanceSources = new HashSet<PerformanceSource>();
            CmdbInstanceSubscriptionStates = new HashSet<CmdbInstanceSubscriptionState>();
            ImplicitUserRoleAdministratorStates = new HashSet<ImplicitUserRoleAdministratorState>();
            InstanceOverrides = new HashSet<InstanceOverride>();
        }

        public Guid RuleId { get; set; }

        [Required]
        [StringLength(256)]
        public string RuleName { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid TargetManagedEntityType { get; set; }

        [Required]
        [StringLength(256)]
        public string RuleCategory { get; set; }

        public byte RuleEnabled { get; set; }

        public bool RuleGuaranteedDelivery { get; set; }

        public byte RulePriority { get; set; }

        public bool RuleRemotable { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public byte DiscardLevel { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AlertSubscriptionState> AlertSubscriptionStates { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        public virtual MySubscription MySubscription { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PerformanceSignature> PerformanceSignatures { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PerformanceSource> PerformanceSources { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CmdbInstanceSubscriptionState> CmdbInstanceSubscriptionStates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ImplicitUserRoleAdministratorState> ImplicitUserRoleAdministratorStates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<InstanceOverride> InstanceOverrides { get; set; }
    }
}
