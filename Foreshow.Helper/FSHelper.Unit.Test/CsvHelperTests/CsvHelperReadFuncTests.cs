// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CsvHelperReadFuncTests.cs" company="">
//   
// </copyright>
// <summary>
//   The csv helper read func tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace CsvHelperTests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.IO;
    using System.Linq;

    using CsvHelper;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The csv helper read func tests.
    /// </summary>
    [TestClass]
    public class CsvHelperReadFuncTests
    {
        /// <summary>
        /// The _csv file header.
        /// </summary>
        private string _csvFileHeader = @"G:\Foreshow\Projects\FormatCsv\FormatXmlTestHeader.csv";

        /// <summary>
        /// The _csv file no header.
        /// </summary>
        private string _csvFileNoHeader = @"D:\Projects\CsvFormat\FormatXmlTest.csv";

        /// <summary>
        /// The csv helper read no header test.
        /// </summary>
        [TestMethod]
        public void CsvHelperReadNoHeaderTest()
        {
            // https://github.com/JoshClose/CsvHelper/issues/187
            using (var stream = File.OpenRead(_csvFileNoHeader))
            using (var csvReader = new CsvReader(new StreamReader(stream)))
            {
                csvReader.Configuration.HasHeaderRecord = false;
                var rows = csvReader.GetRecords<dynamic>().ToList();
                var thisFormat =
                    @"<sdcdsodbcdp:QueryList QueryName=""[Field1]"" Query=""[Field2]"" WriteQuery=""(assembly:Null)
                "" />";

                // Console.WriteLine(rows.ToJson(JsonFormatting.Indented));
                var csvFormatted = new List<dynamic>();
                foreach (var row in rows)
                {
                    // https://github.com/JoshClose/CsvHelper/issues/187
                    IDictionary<string, object> thisRow = new ExpandoObject();

                    foreach (KeyValuePair<string, object> kvp in row)
                    {
                        thisRow.Add(kvp.Key, kvp.Value);
                        thisFormat = thisFormat.Replace("[" + kvp.Key + "]", kvp.Value.ToString());
                        Console.WriteLine("{0} ={1} ", kvp.Key, kvp.Value);
                        Console.WriteLine(thisFormat);
                    }

                    thisRow.Add("FormatString", thisFormat);
                    csvFormatted.Add(thisRow);
                }

                Console.WriteLine(csvFormatted.ToJson(JsonFormatting.Indented));
            }
        }

        /// <summary>
        /// The csv helper read header test.
        /// </summary>
        [TestMethod]
        public void CsvHelperReadHeaderTest()
        {
            // https://github.com/JoshClose/CsvHelper/issues/187
            using (var stream = File.OpenRead(_csvFileHeader))
            using (var csvReader = new CsvReader(new StreamReader(stream)))
            {
                // csvReader.Configuration.HasHeaderRecord = false;
                var rows = csvReader.GetRecords<dynamic>().ToList();
                var thisFormat =
                    @"<sdcdsodbcdp:QueryList QueryName=""[[Parm1]]"" Query=""[[Parm2]]"" WriteQuery=""(assembly:Null)
                "" />";

                // Console.WriteLine(rows.ToJson(JsonFormatting.Indented));
                var csvFormatted = new List<dynamic>();
                foreach (var row in rows)
                {
                    // https://github.com/JoshClose/CsvHelper/issues/187
                    IDictionary<string, object> thisRow = new ExpandoObject();

                    foreach (KeyValuePair<string, object> kvp in row)
                    {
                        thisRow.Add(kvp.Key, kvp.Value);
                        thisFormat = thisFormat.Replace("[[" + kvp.Key + "]]", kvp.Value.ToString());
                        Console.WriteLine("{0} ={1} ", kvp.Key, kvp.Value);
                        Console.WriteLine(thisFormat);
                    }

                    thisRow.Add("FormatString", thisFormat);
                    csvFormatted.Add(thisRow);
                }

                Console.WriteLine(csvFormatted.ToJson(JsonFormatting.Indented));
            }
        }
    }
}