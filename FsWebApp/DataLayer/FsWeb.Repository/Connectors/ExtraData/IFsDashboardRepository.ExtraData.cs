using System.Collections.Generic;
using FsHelper.ExtraData.Model;

namespace FsWeb.Repository
{
    public partial interface IFsDashboardRepository
    {
        List<ExtraDataFormat> GetAllExtraData();
    }
}