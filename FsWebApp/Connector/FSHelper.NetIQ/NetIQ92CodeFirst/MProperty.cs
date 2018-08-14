namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MProperty")]
    public partial class MProperty
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MProperty()
        {
            MPropertyValueBinary = new HashSet<MPropertyValueBinary>();
            MPropertyValueDatetime = new HashSet<MPropertyValueDatetime>();
            MPropertyValueFloat = new HashSet<MPropertyValueFloat>();
            MPropertyValueInt = new HashSet<MPropertyValueInt>();
            MPropertyValueString = new HashSet<MPropertyValueString>();
            MPropertyValueText = new HashSet<MPropertyValueText>();
        }

        [Key]
        public Guid PropID { get; set; }

        [Required]
        [StringLength(40)]
        public string PropUName { get; set; }

        [Required]
        [StringLength(40)]
        public string PropName { get; set; }

        [StringLength(200)]
        public string PropDesc { get; set; }

        public int PropEntityType { get; set; }

        public int PropValueType { get; set; }

        public int Status { get; set; }

        [StringLength(2500)]
        public string PropValidation { get; set; }

        public DateTime? ModTime { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] RowStamp { get; set; }

        public int? Reserved1 { get; set; }

        [StringLength(300)]
        public string Reserved2 { get; set; }

        public virtual MPropertyEntityType MPropertyEntityType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueBinary> MPropertyValueBinary { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueDatetime> MPropertyValueDatetime { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueFloat> MPropertyValueFloat { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueInt> MPropertyValueInt { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueString> MPropertyValueString { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueText> MPropertyValueText { get; set; }

        public virtual MPropertyValueType MPropertyValueType { get; set; }
    }
}
