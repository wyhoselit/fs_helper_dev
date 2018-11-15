using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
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

            var allData = new List<ExtraDataFormat>();
            if (!config.ExtraLocalFiles.Any())
            {
                //Logger.Debug($"GetLocalData: config is not Complete {config.ToJson()}");
                //RepoOperationStaus.Add("Config is not Complete");
                return allData;
            }

            foreach (var extraLocalFile in config.ExtraLocalFiles)
            {
                try
                {
                    if (File.Exists(extraLocalFile))
                    {
                        using (var stream = new StreamReader(extraLocalFile))
                        {
                            allData.AddRange(stream
                                .GetExtraDataFormat(extraLocalFile)
                                .Where(w =>
                                w.Group.Length > 0
                                || w.TopGroup.Length > 0
                                || w.Widget.Length > 0
                                || w.Owner.Length > 0
                                || w.Location.Length > 0
                                || w.HostAlias.Length > 0
                                || w.DisplayName.Length > 0
                                || w.Description.Length > 0
                                || w.HighValue.HasValue
                                || w.LowValue.HasValue
                                || w.MiddleValue.HasValue
                                || w.Formula.Length > 0
                                )
                                );
                        }
                    }
                }
                catch (Exception exp)
                {
                    RepoOperationStaus.Add(OperationStatus.CreateFromException($"GetLocalData: {extraLocalFile}", exp));
                    Logger.Error($"GetLocalData: {extraLocalFile} Error", exp);
                }
            }


            return allData;
        }

        public async Task<ExtraDataList> GetUrlDataAsync()
        {
            var config = ExtraDataConfiguration;
            var allData = new ExtraDataList();

            if (!config.ExtraUrls.Any())
            {
                //RepoOperationStaus.Add($"config is not Complete {config.ToJson()}");
                //Logger.Debug($"GetUrlData: config is not Complete {config.ToJson()}");
                return allData;
            }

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
                            allData.AddRange(reader
                                .GetExtraDataFormat(extraUrl)
                                .Where(w => 
                                w.Group.Length > 0
                                || w.TopGroup.Length > 0
                                || w.Widget.Length > 0
                                || w.Owner.Length > 0 
                                || w.Location.Length > 0
                                || w.HostAlias.Length > 0 
                                || w.DisplayName.Length > 0
                                || w.Description.Length > 0));
                        }
                    }
                }
                catch (Exception exp)
                {
                    RepoOperationStaus.Add(OperationStatus.CreateFromException($"GetUrlDataAsync: {extraUrl}", exp));
                    Logger.Error($"GetUrlDataAsync: {extraUrl} Error", exp);
                }
            }
            return allData;
        }
    }
}