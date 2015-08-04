using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Foreshow.Helper.Status.Model;

namespace Foreshow.Helper.Status.Repository
{
    public interface IStatusRepository
    {
        DataEntry GetDataEntry(int id);
    }
}
