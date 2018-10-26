using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model.ViewModel
{
    public class FsExtraDataView
    {
        public FsExtraDataView()
        {
            
        }

        public FsExtraDataView( FsHealthStateView view, string[] fields = null)
        {
            fields = fields ?? "FullName".Split(',');
            if (fields.Contains("group", StringComparer.CurrentCultureIgnoreCase))
            {
                Group = view.Group;
            }
            if (fields.Contains("Host", StringComparer.CurrentCultureIgnoreCase))
            {

                Host = view.Host;
            }
            if (fields.Contains("HostPath", StringComparer.CurrentCultureIgnoreCase))
            {

                HostPath = view.HostPath;
            }
            if (fields.Contains("FullName", StringComparer.CurrentCultureIgnoreCase))
            {

                FullName = view.FullName;
            }
            if (fields.Contains("ExternalKey", StringComparer.CurrentCultureIgnoreCase))
            {

                ExternalKey = view.ExternalKey;
            }
            if (fields.Contains("FsKey", StringComparer.CurrentCultureIgnoreCase))
            {

                FsKey = view.FsKey;
            }
            if (fields.Contains("SoureConnector", StringComparer.CurrentCultureIgnoreCase))
            {

                SoureConnector = view.SourceConnector;
            }
        }

        public FsExtraDataView(FsPerformanceView view, string[] fields = null)
        {
            fields = fields ?? "FullName".Split(',');

            if (fields.Contains("group", StringComparer.CurrentCultureIgnoreCase))
            {
                Group = view.Group;
            }
            if (fields.Contains("Host", StringComparer.CurrentCultureIgnoreCase))
            {

                Host = view.Host;
            }
            if (fields.Contains("HostPath", StringComparer.CurrentCultureIgnoreCase))
            {

                HostPath = view.HostPath;
            }
            if (fields.Contains("FullName", StringComparer.CurrentCultureIgnoreCase))
            {

                FullName = view.FullName;
            }
            if (fields.Contains("ExternalKey", StringComparer.CurrentCultureIgnoreCase))
            {

                ExternalKey = view.ExternalKey;
            }
            if (fields.Contains("FsKey", StringComparer.CurrentCultureIgnoreCase))
            {

                FsKey = view.FsKey;
            }
            if (fields.Contains("SoureConnector", StringComparer.CurrentCultureIgnoreCase))
            {

                SoureConnector = view.SourceConnector;
            }
            ObjectName = view.ObjectName;
        }

        public string Host { get; set; } = string.Empty;
        public string HostPath { get; set; } = string.Empty;
        public string ObjectName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ExternalKey { get; set; } = String.Empty;
        public string FsKey { get; set; } = string.Empty;
        public string SoureConnector { get; set; } = string.Empty;


        public string Group { get; set; } = string.Empty;
        public string TopGroup { get; set; } = String.Empty;
        public string Owner { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string HostAlias { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = String.Empty;

    }
}
