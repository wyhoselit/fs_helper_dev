using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Itenso.TimePeriod;

namespace Foreshow.Helper.Windows
{
    /// <summary>
    /// Class FileExtensions.
    /// </summary>
    public static class FileExtensions
    {


        /// <summary>
        /// Files the information information.
        /// </summary>
        /// <param name="fileInfos">The file infos.</param>
        /// <returns>System.String.</returns>
        public static string FileInfoInformation(this IEnumerable<FileInfo> fileInfos)
        {
          
            string info = String.Empty;
            var fileInfosList = fileInfos as IList<FileInfo> ?? fileInfos.ToList();
            info = info.Add(
                "# of Files: {0}".FormatString(fileInfosList.Count()),
                "Total Size: {0}".FormatString(fileInfosList.Sum(s => s.Length).ToDisplayBandwidth("Bytes"))
                );
            var extensionGroup = fileInfosList.GroupBy(
                g => g.Extension
                ).Select(
                    s => new
                    {
                        Extension = s.Key,
                        Count = s.Count(),
                        TotalSize = s.Sum(x => x.Length),
                        CreationTimeRange = s.Min(m => m.CreationTime).ToTimeRange(s.Max(m => m.CreationTime) ),
                        WriteTimeRange = s.Min(m => m.LastWriteTime).ToTimeRange(s.Max(m => m.LastWriteTime)),
                    }
                );
            info = info.Add("Extension Status\n=======================");
            info = extensionGroup
                .OrderByDescending(o => o.TotalSize).Aggregate(info, (current, summary) 
                    => 
                    current.Add(
                    "Extension: {0}({1})".FormatString(summary.Extension, summary.Count), 
                    "TotalSize: {0}".FormatString(StringExtensions.ToDisplayBandwidth(summary.TotalSize, "Bytes")), 
                    "Creation Time Range: {0}".FormatString(summary.CreationTimeRange), 
                    "WriteTimeRange: {0}".FormatString(summary.WriteTimeRange), 
                    "=============================")
                    );
            return info;
        }

    }
}
