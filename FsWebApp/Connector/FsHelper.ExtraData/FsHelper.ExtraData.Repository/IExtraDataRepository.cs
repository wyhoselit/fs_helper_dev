using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using FsHelper.ExtraData.Model;

namespace FsHelper.ExtraData.Repository
{
    public interface IExtraDataRepository
    {
        ExtraDataConfiguration ExtraDataConfiguration { get; }
        OperationStatus RepoOperationStaus { get; }
        void AddConfig(string config);
        ExtraDataList GetExtraAllData();
    }
}
