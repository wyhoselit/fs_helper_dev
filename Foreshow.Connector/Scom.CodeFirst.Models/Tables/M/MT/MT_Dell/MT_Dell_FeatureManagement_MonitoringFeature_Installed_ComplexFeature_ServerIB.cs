namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$FeatureManagement$MonitoringFeature$Installed$ComplexFeature$ServerIB")]
    public partial class MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerIB
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
