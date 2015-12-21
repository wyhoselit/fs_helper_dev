namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RelationshipTypeView")]
    public partial class RelationshipTypeView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        public Guid? BaseMonitoringRelationshipClassId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid SourceMonitoringClassId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid TargetMonitoringClassId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool Abstract { get; set; }

        [Key]
        [Column(Order = 6)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool Sealed { get; set; }

        [Key]
        [Column(Order = 8)]
        public bool CycleOk { get; set; }

        [StringLength(128)]
        public string RelationshipTypeTableName { get; set; }

        [StringLength(128)]
        public string RelationshipTypeViewName { get; set; }

        [Key]
        [Column(Order = 9)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 10)]
        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }

        [StringLength(256)]
        public string SourceName { get; set; }

        [StringLength(256)]
        public string TargetName { get; set; }

        public int? SourceMaxCardinality { get; set; }

        public int? TargetMaxCardinality { get; set; }

        public int? SourceMinCardinality { get; set; }

        public int? TargetMinCardinality { get; set; }
    }
}
