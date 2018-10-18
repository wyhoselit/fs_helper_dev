using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.ExtraData.Model;
using FsHelper.ExtraData.Repository.Helper;

namespace FsHelper.ExtraData.Repository
{
    public partial class ExtraDataRepository
    {
        private async Task<Stream> ReadTextAsync(string filePath)
        {
            //https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/using-async-for-file-access
            return Stream.Null;
        }

        public List<ExtraDataFormat> GetLocalData()
        {
            var config = ExtraDataConfiguration;

            if (!config.ExtraUrls.Any())
            {
                Logger.Debug($"GetUrlData: config is not Complete {config.ToJson()}");
                return null;
            }
            var allData = new List<ExtraDataFormat>();

            foreach (var extraLocalFile in config.ExtraLocalFiles)
            {
                try
                {
                    if (File.Exists(extraLocalFile))
                    {
                        using (var stream = new StreamReader(extraLocalFile))
                        {
                            allData.AddRange(stream.GetExtraDataFormat());
                        }
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error($"GetUrlDataAsync: {extraLocalFile} Error", exp);
                }
            }


            return allData;
        }

        public async Task<List<ExtraDataFormat>> GetUrlDataAsync()
        {
            var config = ExtraDataConfiguration;

            if (!config.ExtraUrls.Any())
            {
                Logger.Debug($"GetUrlData: config is not Complete {config.ToJson()}");
                return null;
            }
            var allData = new List<ExtraDataFormat>();

            foreach (var extraUrl in config.ExtraUrls)
            {
                try
                {
                    //https://github.com/JoshClose/CsvHelper/issues/806

                    using (var client = new HttpClient())
                    {
                        using (var stream = await client.GetStreamAsync(extraUrl))
                        using (var reader = new StreamReader(stream))

                        {
                            allData.AddRange(reader.GetExtraDataFormat());
                        }
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error($"GetUrlDataAsync: {extraUrl} Error", exp);
                }
            }
            return allData;
        }
    }
}