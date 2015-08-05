#region

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#endregion

namespace Foreshow.Helper.Status.Model
{
    [Table("DataEntry")]
    public class DataEntry
    {
        public int Id { get; set; }

        [StringLength(200)]
        public string Value { get; set; }

        [StringLength(750)]
        public string ItemPath { get; set; }

        public DateTime? TimeStamp { get; set; }

        public int? Quality { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Area { get; set; }

        [StringLength(100)]
        public string ProfileName { get; set; }

        [StringLength(100)]
        public string DataSourceName { get; set; }

        public virtual QualityType QualityType { get; set; }
    }
}