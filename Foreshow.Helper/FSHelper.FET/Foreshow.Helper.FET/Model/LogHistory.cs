// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogHistory.cs" company="">
//   
// </copyright>
// <summary>
//   The log history.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The log history.
    /// </summary>
    [Serializable]
    public class LogHistory
    {
        /// <summary>
        /// The _retrieval date time.
        /// </summary>
        private DateTime _retrievalDateTime = DateTime.Now;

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
        public DateRange TimeRange { get; set; }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        public object Data { get; set; }

        /// <summary>
        /// Gets the file name.
        /// </summary>
        public string FileName
        {
            get
            {
                try
                {
                    return "LogHistory-{0}-{1}.bin".FormatString(
                        TimeRange.Start.Value.ToString("yyyyMMddHHmm"), 
                        TimeRange.End.Value.ToString("yyyyMMddHHmm"));
                }
                catch (Exception)
                {
                    return "LogHistory-{0}.bin".FormatString(Guid.NewGuid());
                }
            }
        }

        /// <summary>
        /// Gets the information.
        /// </summary>
        public virtual string Information
        {
            get
            {
                return "Log Data Period: {0} \n Collect at: {1}".FormatString(
                    TimeRange.ToTimeRange(), 
                    RetrievalDateTime.ToString("yyyy-MM-dd HH:mm"));
            }
        }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return Information;
        }
    }
}