#region

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#endregion

namespace Foreshow.Helper.Status.Model
{
    [Table("ActivityLoggerVersion")]
    public class ActivityLoggerVersion
    {
        [Key]
        [Column(Order = 0)]
        public decimal Version { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime Date { get; set; }
    }
}