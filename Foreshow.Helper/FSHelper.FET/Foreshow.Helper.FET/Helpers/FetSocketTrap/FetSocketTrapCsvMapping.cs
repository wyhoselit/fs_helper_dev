// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketTrapCsvMapping.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket trap data map.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using CsvHelper.Configuration;

    using Foreshow.Helper.FET.Model;

    #endregion

    /// <summary>
    /// The fet socket trap data map.
    /// </summary>
    public sealed class FetSocketTrapDataMap : CsvClassMap<FetSocketTrap>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketTrapDataMap"/> class.
        /// </summary>
        public FetSocketTrapDataMap()
        {
            Map(m => m.TimeStamp).Index(0).TypeConverter<DateTimeISO8601Converter>();
            Map(m => m.Initial).Index(1);
            Map(m => m.Identifier).Index(2);
            Map(m => m.Node).Index(3);
            Map(m => m.AlertGroup).Index(4);
            Map(m => m.AlertKey).Index(5);
            Map(m => m.TrapName).Index(6);
            Map(m => m.Severity).Index(7);
            Map(m => m.Summary).Index(8);
            Map(m => m.LastOccurrence).Index(9).TypeConverter<DateTimeNullToCurrentConverter>();
        }
    }
}