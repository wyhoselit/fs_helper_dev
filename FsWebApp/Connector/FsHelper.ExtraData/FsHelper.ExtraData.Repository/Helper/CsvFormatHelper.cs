using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CsvHelper;
using CsvHelper.Configuration;
using FsHelper.ExtraData.Model;
using log4net;

namespace FsHelper.ExtraData.Repository.Helper
{
    public static class CsvFormatHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static List<ExtraDataFormat> GetExtraDataFormat(this StreamReader reader, string config)
        {
            var data = new List<ExtraDataFormat>();
            try
            {
                if (reader != StreamReader.Null)
                {
//https://github.com/JoshClose/CsvHelper/blob/master/src/CsvHelper.Tests/CsvReaderTests.cs
                    var csvConfig = new Configuration
                    {
                        HeaderValidated = null,
                        MissingFieldFound = null,
                        AllowComments = true,

                    };


                    using (var csv = new CsvReader(reader, csvConfig))
                    {
                        //https://stackoverflow.com/questions/49521193/csvhelper-ignore-case-for-header-names
                        // Ignore header case.
                        //https://joshclose.github.io/CsvHelper/getting-started/
                        //In this case, the names are lower case. We want our property names to be Pascal Case, so we can just change how our properties match against the header names.
                        csv.Configuration.PrepareHeaderForMatch = (string header,int index) => header.ToLower();
                        data.AddRange(csv.GetRecords<ExtraDataFormat>().ToList());
                       data =  data.Select(d => 
                       {
                           d.Config = config; //update config
                           return d;
                       }).ToList();
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetExtraDataFormat: Error", exp);
                throw new Exception("GetExtraDataFormat: Error", exp);
            }


            return data;
        }
    }
}