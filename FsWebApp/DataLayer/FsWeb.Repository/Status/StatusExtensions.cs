using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Repository.Status
{
    using Foreshow.Helper;

    using FsDashboard.Model.status;

    public static class StatusExtensions
    {

        public static List<string> GetAllBrowserName(this ExportType exportType)
        {
            var browseName = exportType.DataItems.Select(b => b.BrowseName).ToList();

            if (exportType.SubTypes.IsNotNull() && exportType.SubTypes.Any())
            {
                foreach (var subType in exportType.SubTypes)
                {
                    browseName.AddRange(
                        subType.GetAllBrowserName()
                        );
                }
            }
            return browseName.ToList();
        }

        


    }
}
