// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketCountCsvMapping.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket count data map.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using CsvHelper.Configuration;

    using Foreshow.Helper.FET.Model;

    #endregion

    /// <summary>
    /// The fet socket count data map.
    /// </summary>
    public class FetSocketCountDataMap : CsvClassMap<FetSocketCount>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketCountDataMap"/> class.
        /// </summary>
        public FetSocketCountDataMap()
        {
            Map(m => m.TimeStamp).Index(0).TypeConverter<DateTimeISO8601Converter>();
            Map(m => m.Initial).Index(1);
            Map(m => m.Col1).Index(2);
            Map(m => m.Col2).Index(3).TypeConverter<MyDoubleConverter>();

            Map(m => m.Col3).Index(4).TypeConverter<MyDoubleConverter>();

            Map(m => m.Col4).Index(5).TypeConverter<MyDoubleConverter>();
        }
    }
}