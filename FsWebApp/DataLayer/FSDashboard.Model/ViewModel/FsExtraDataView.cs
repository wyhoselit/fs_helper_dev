using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{
    public class FsExtraDataView
    {
        //https://docs.microsoft.com/en-us/dotnet/standard/base-types/character-escapes-in-regular-expressions
        //https://docs.microsoft.com/en-us/dotnet/standard/base-types/character-classes-in-regular-expressions
        private readonly Dictionary<string, string> escapeFilter =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {@"\[", "."},
                {"]", "."},
                {@"\\", "."},
                {@"\(", "."},
                {@"\)", "."},
                {@"\?", "."},
                //{@"\{", "."},
                //{@"\}", "."},
            };

        public FsExtraDataView()
        {
        }

        //filter = filter.MultipleReplace(escapeFilter);
        public FsExtraDataView(FsHealthStateView view, string[] fields = null)
        {
            fields = fields ?? "FullName".Split(',');
            //if (fields.Contains("group", StringComparer.CurrentCultureIgnoreCase))
            //{
            //    Group = view.Group;
            //}
            if (fields.Contains("Host", StringComparer.CurrentCultureIgnoreCase))
            {
                Host = view.Host.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("HostPath", StringComparer.CurrentCultureIgnoreCase))
            {
                HostPath = view.HostPath.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("FullName", StringComparer.CurrentCultureIgnoreCase))
            {
                FullName = view.FullName.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("MonitorName", StringComparer.CurrentCultureIgnoreCase))
            {
                MonitorName = view.MonitorName.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("ExternalKey", StringComparer.CurrentCultureIgnoreCase))
            {
                ExternalKey = view.ExternalKey.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("FsKey", StringComparer.CurrentCultureIgnoreCase))
            {
                FsKey = view.FsKey.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("SoureConnector", StringComparer.CurrentCultureIgnoreCase))
            {
                SoureConnector = view.SourceConnector;
            }
        }

        public FsExtraDataView(FsPerformanceView view, string[] fields = null)
        {
            fields = fields ?? "FullName".Split(',');

            //if (fields.Contains("group", StringComparer.CurrentCultureIgnoreCase))
            //{
            //    Group = view.Group;
            //}
            if (fields.Contains("Host", StringComparer.CurrentCultureIgnoreCase))
            {
                //Regex.Escape() ?? need to escape if Escape cannot use reg search .*=> \.\* format
                Host = view.Host.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("HostPath", StringComparer.CurrentCultureIgnoreCase))
            {
                HostPath = view.HostPath.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("FullName", StringComparer.CurrentCultureIgnoreCase))
            {
                FullName = view.FullName.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("MonitorName", StringComparer.CurrentCultureIgnoreCase))
            {
                MonitorName = view.MonitorName.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("ExternalKey", StringComparer.CurrentCultureIgnoreCase))
            {
                ExternalKey = view.ExternalKey.MultipleReplace(escapeFilter);
            }
            if (fields.Contains("FsKey", StringComparer.CurrentCultureIgnoreCase))
            {
                FsKey = view.FsKey;
            }
            if (fields.Contains("SoureConnector", StringComparer.CurrentCultureIgnoreCase))
            {
                SoureConnector = view.SourceConnector;
            }

            if (fields.Contains("ObjectName", StringComparer.CurrentCultureIgnoreCase))
            {
                ObjectName = view.ObjectName.MultipleReplace(escapeFilter);
            }
        }

        public string Host { get; set; } = string.Empty;
        public string HostPath { get; set; } = string.Empty;
        public string ObjectName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ExternalKey { get; set; } = string.Empty;
        public string FsKey { get; set; } = string.Empty;
        public string SoureConnector { get; set; } = string.Empty;
        public string MonitorName { get; set; } = string.Empty;
        //fill value
        public string Widget { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string HostAlias { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public string TopGroup { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Formula { get; set; } = string.Empty;
        public double? LowValue { get; set; }
        public double? MiddleValue { get; set; }
        public double? HighValue { get; set; }
    }
}