// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Class FileExtensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Windows
{
    #region

    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;

    #endregion

    /// <summary>
    ///     Class FileExtensions.
    /// </summary>
    public static class FileExtensions
    {
        /// <summary>
        /// Gets the valid path.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string GetValidPath(this string path)
        {
            // http://stackoverflow.com/questions/146134/how-to-remove-illegal-characters-from-path-and-filenames
            var regexSearch = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            var r = new Regex(string.Format("[{0}]", Regex.Escape(regexSearch)));
            path = r.Replace(path, string.Empty);
            return path;
        }

        /// <summary>
        /// Files the information information.
        /// </summary>
        /// <param name="fileInfos">
        /// The file infos.
        /// </param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string FileInfoInformation(this IEnumerable<FileInfo> fileInfos)
        {
            var info = string.Empty;
            var fileInfosList = fileInfos as IList<FileInfo> ?? fileInfos.ToList();
            info =
                info.Add(
                    "# of Files: #{0} - ({1})".FormatString(
                        fileInfosList.Count(), 
                        fileInfosList.Sum(s => s.Length).ToDisplayBandwidth("Bytes")));
            var extensionGroup =
                fileInfosList.GroupBy(g => g.Extension)
                    .Select(
                        s =>
                        new
                            {
                                Extension = s.Key, 
                                Count = s.Count(), 
                                TotalSize = s.Sum(x => x.Length), 
                                CreationTimeRange = s.Min(m => m.CreationTime).ToTimeRange(s.Max(m => m.CreationTime)), 
                                WriteTimeRange = s.Min(m => m.LastWriteTime).ToTimeRange(s.Max(m => m.LastWriteTime)), 
                            });
            info = info.Add("File Ext Lists");
            info = extensionGroup.OrderByDescending(o => o.TotalSize)
                .Aggregate(
                    info, 
                    (current, summary) =>
                    current.Add(
                        "Ext: [{0}] (#{1}) Size: {2} Range: {3}".FormatString(
                            summary.Extension, 
                            summary.Count, 
                            summary.TotalSize.ToDisplayBandwidth("B"), 
                            summary.WriteTimeRange)));
            return info;
        }

        /// <summary>
        /// Files the information information.
        /// </summary>
        /// <param name="fileInfos">
        /// The file infos.
        /// </param>
        /// <returns>
        /// System.String.
        /// </returns>
        public static string FileInfoInformationDetail(this IEnumerable<FileInfo> fileInfos)
        {
            var info = string.Empty;
            var fileInfosList = fileInfos as IList<FileInfo> ?? fileInfos.ToList();
            info = info.Add(
                "# of Files: {0}".FormatString(fileInfosList.Count()), 
                "Total Size: {0}".FormatString(fileInfosList.Sum(s => s.Length).ToDisplayBandwidth("Bytes")));
            var extensionGroup =
                fileInfosList.GroupBy(g => g.Extension)
                    .Select(
                        s =>
                        new
                            {
                                Extension = s.Key, 
                                Count = s.Count(), 
                                TotalSize = s.Sum(x => x.Length), 
                                CreationTimeRange = s.Min(m => m.CreationTime).ToTimeRange(s.Max(m => m.CreationTime)), 
                                WriteTimeRange = s.Min(m => m.LastWriteTime).ToTimeRange(s.Max(m => m.LastWriteTime)), 
                            });
            info = info.Add("Extension Status\n=======================");
            info = extensionGroup.OrderByDescending(o => o.TotalSize)
                .Aggregate(
                    info, 
                    (current, summary) =>
                    current.Add(
                        "Extension: {0}({1})".FormatString(summary.Extension, summary.Count), 
                        "TotalSize: {0}".FormatString(summary.TotalSize.ToDisplayBandwidth("Bytes")), 
                        "Creation Time Range: {0}".FormatString(summary.CreationTimeRange), 
                        "WriteTimeRange: {0}".FormatString(summary.WriteTimeRange), 
                        "============================="));
            return info;
        }
    }
}