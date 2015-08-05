#region

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#endregion

namespace Foreshow.Helper.Status.Model
{
    [Table("QualityType")]
    public class QualityType
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [Required]
        public string Quality { get; set; }

        public virtual ICollection<DataEntry> DataEntries { get; set; } 
    }
}