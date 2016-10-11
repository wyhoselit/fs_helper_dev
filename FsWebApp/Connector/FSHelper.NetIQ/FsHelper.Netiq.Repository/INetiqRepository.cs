using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace FsHelper.Netiq.Repository
{
    using FsHelper.Netiq.Model;

    public partial interface INetiqRepository
    {

        NetiqConfiguration NetiqConfiguration { get; }
        OperationStatus RepoOperationStatus { get; }
    }
}
