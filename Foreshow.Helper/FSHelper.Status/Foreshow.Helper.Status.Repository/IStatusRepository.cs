#region

using System.Collections.Generic;
using Foreshow.Helper.Status.Model;

#endregion

namespace Foreshow.Helper.Status.Repository
{
    public interface IStatusRepository
    {
        StatusServerConfiguration StatusServerConfiguration { get; }

        DataEntry GetDataEntryById(int id);

        List<DataEntry> GetDataEntriesByPath(string path);
    }
}