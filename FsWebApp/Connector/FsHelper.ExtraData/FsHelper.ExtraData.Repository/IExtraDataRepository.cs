using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsHelper.ExtraData.Model;

namespace FsHelper.ExtraData.Repository
{
    public interface IExtraDataRepository
    {
        ExtraDataConfiguration ExtraDataConfiguration { get; }
        void AddConfig(string config);
        List<ExtraDataFormat> GetExtraAllData();
    }
}
