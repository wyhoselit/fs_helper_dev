using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Netiq.Repository
{
    using FsHelper.Netiq.Model;

    public partial interface INetiqRepository
    {
        NetiqHealthStateDataViews GetHealthStateDataView();

        NetiqHealthStateDataViews GetHealthStateDataViews(NetiqHealthStateDataFilter filter);

        NetiqHealthStateDataViews GetHealthStateDataViews(List<NetiqHealthStateDataFilter> filters);

    }
}
