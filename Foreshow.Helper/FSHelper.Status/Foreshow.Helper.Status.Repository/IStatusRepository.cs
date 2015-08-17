#region

using System;
using System.Collections.Generic;
using Foreshow.Helper.Model;
using Foreshow.Helper.Status.Model;

#endregion

namespace Foreshow.Helper.Status.Repository
{
    public interface IStatusRepository
    {
//        Ctrl+Shift+R to access the refactoring menu then choose Pull Members Up...

        StatusServerConfiguration StatusServerConfiguration { get; }

        DataEntry GetDataEntryById(int id);
        OperationStatus DataEntryDeleteByPathTime(string path, DateTime dateTime);
        List<DataEntry> GetDataEntriesByPath(string path);
        List<DataEntry> GetDataEntriesByPathTime(string path, DateTime dateTime);

        OperationStatus DataEntryInsert(List<DataEntry> dataEntries);
        OperationStatus DataEntryDeleteDuplicate(List<DataEntry> dataEntries);
        OperationStatus DatabaseGrooming();
    }
}