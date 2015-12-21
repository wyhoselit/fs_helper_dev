using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Model
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ManagedEntityGenericView")]
    public class ScomDbManagedEntityGenericView
    {
        //https://msdn.microsoft.com/en-us/library/cc716729(v=vs.110).aspx
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public string FullName { get; set; }

        public string Name { get; set; }

        public string Path { get; set; }

        [Key]
        [Column(Order = 2)]
        public string DisplayName { get; set; }

        public bool? IsManaged { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsDeleted { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid TypedManagedEntityId { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid MonitoringClassId { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool TypedMonitoringObjectIsDeleted { get; set; }

        public byte? HealthState { get; set; }

        public Guid? OperationalState { get; set; }

        public DateTime? StateLastModified { get; set; }

        public bool? IsAvailable { get; set; }

        public DateTime? AvailabilityLastModified { get; set; }

        public bool? InMaintenanceMode { get; set; }

        public DateTime? MaintenanceModeLastModified { get; set; }

        [Key]
        [Column(Order = 8)]
        public Guid BaseManagedEntityId { get; set; }

        [Key]
        [Column(Order = 9, TypeName = "datetime2")]
        public DateTime TimeAdded { get; set; }

        public Guid? LastModifiedBy { get; set; }

    }
}
