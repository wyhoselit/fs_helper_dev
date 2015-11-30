using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Repo.SqLite.Model
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    [Serializable]
    public class CacheHistory
    {
        /// <summary>
        /// The _retrieval date time.
        /// </summary>
        private DateTime _retrievalDateTime = DateTime.Now;

       
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        /// <summary>
        /// Gets or sets the retrieval date time.
        /// </summary>
        public DateTime RetrievalDateTime
        {
            get
            {
                return _retrievalDateTime;
            }

            set
            {
                _retrievalDateTime = value;
            }
        }

        /// <summary>
        /// Gets or sets the time range.
        /// </summary>
        //public DateRange TimeRange { get; set; }
        [Index("IX_TimeRangeStart")]
        public DateTime TimeRangeStart { get; set; }
        [Index("IX_TimeRangeEnd")]
        public DateTime TimeRangeEnd { get; set; }

        [Index("IX_DataType")]
        public string DataType { get; set; }
        /// <summary>
        /// Gets or sets the data.
        /// http://stackoverflow.com/questions/1299410/can-i-save-an-object-in-a-sql-server-database
        /// You can store any type of object in there, up to 2 GB in size.
        /// </summary>
        public string Data { get; set; }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
            //return "Cache Data Period: {0} \n Collect at: {1}".FormatString(
            //        //TimeRange.ToTimeRange(),
            //        RetrievalDateTime.ToString("yyyy-MM-dd HH:mm")); 
        }
    }
}
