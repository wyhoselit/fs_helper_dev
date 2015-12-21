namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagementPackHistory")]
    public partial class ManagementPackHistory
    {
        public Guid ManagementPackHistoryId { get; set; }

        [Required]
        [StringLength(256)]
        public string MPName { get; set; }

        [StringLength(20)]
        public string Version { get; set; }

        [StringLength(32)]
        public string MPKeyToken { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid MPVersionDependentId { get; set; }

        public bool IsSealed { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime TimeAdded { get; set; }

        public int? DeploymentStatusId { get; set; }

        public DateTime? DeploymentTime { get; set; }
    }
}
