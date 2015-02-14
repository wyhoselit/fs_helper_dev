using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;

namespace Foreshow.Helper.FET.Model
{
    public class LogFileIndex
    {
        public LogFileIndex()
        {
            HistoryList = new List<ProcessingHistory>();
        }
        public string FileName { get; set; }
        public string CurrentFileName { get; set; }
        public LogProcessState State { get; set; }
        public DateTime ModifiedTime { get; set; }
        public int RetryTime { get; set; }
        
        public List<ProcessingHistory> HistoryList { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }



    public class ProcessingHistory
    {
        public DateTime Time { get; set; }
        public LogProcessState ProcessSate { get; set; }
        public string ErrorMessage { get; set; }
    }

    public enum LogProcessState
    {
        [XmlEnum(Name = "Uninitialized")] Uninitialized = 0,

        [XmlEnum(Name = "Success")] Success = 1,

        [XmlEnum(Name = "Add")] Add = 10,

        [XmlEnum(Name = "Lock")] Lock = 20,

        [XmlEnum(Name = "Error")] Error = -1,

        [XmlEnum(Name = "Backup")] Backup = 40,

        [XmlEnum(Name = "Deleted")] Deleted = 50,
    }

    public static class ListLogFileIndexExtension
    {

        public static void AddRange(this List<LogFileIndex> indexList,
            List<string> fileNames)
        {
            if (indexList.IsNull()) throw new NullReferenceException();

            foreach (var fileName in fileNames)
            {
                indexList.Add(fileName);
            }

        }

        public static List<LogFileIndex> UpdateCurrent(this List<LogFileIndex> indexList
            , string currentFile
            , string newFileName
            , LogProcessState state
            , string message)
        {
            if (!currentFile.IsEmpty())
            {

                var updateIndex = indexList.First(o => o.CurrentFileName == currentFile);
                updateIndex.CurrentFileName = newFileName.IsEmpty() ? updateIndex.CurrentFileName: newFileName;
                updateIndex.State = state;
                updateIndex.HistoryList.Add(
                    DateTime.Now,state,message);
                indexList.InsertOrUpdate(updateIndex);
            }

            return indexList;
        }
        //http://stackoverflow.com/questions/8391885/storing-data-into-list-with-class
        public static void Add(this List<LogFileIndex> indexList,
            string fileName)
        {
            if(indexList.IsNull()) throw new NullReferenceException();

            var indexLog = new LogFileIndex
            {
                FileName = fileName,
                CurrentFileName = fileName,
                State = LogProcessState.Add,
                ModifiedTime = DateTime.Now,
                RetryTime = 0
            };
            indexLog.HistoryList.Add(indexLog.ModifiedTime,indexLog.State);
            indexList.Add(indexLog);
        }

        public static LogFileIndex Combine(this LogFileIndex logIndex, LogFileIndex currentIndex)
        {
            if(logIndex.IsNull() ) logIndex = new LogFileIndex();
            if (currentIndex.IsNull()) return logIndex;

            logIndex.FileName = currentIndex.FileName;
            logIndex.CurrentFileName = currentIndex.CurrentFileName.IsEmpty() ? logIndex.CurrentFileName: currentIndex.CurrentFileName ;
            logIndex.ModifiedTime = currentIndex.ModifiedTime.IsNull() ? DateTime.Now : currentIndex.ModifiedTime;
            logIndex.State = currentIndex.State.IsNull()? logIndex.State: currentIndex.State;
            logIndex.RetryTime = currentIndex.RetryTime.IsNull()? logIndex.RetryTime: currentIndex.RetryTime;
            logIndex.HistoryList.AddRange( currentIndex.HistoryList );
            logIndex.HistoryList.Add(currentIndex.ModifiedTime,currentIndex.State);
            return logIndex;
        }
        
        public static List<LogFileIndex> InsertOrUpdate(this List<LogFileIndex> logIndexList, LogFileIndex logIndex)
        {
            var toUpdateIndex = logIndexList.Where(f => f.FileName == logIndex.FileName);

            if (toUpdateIndex.Any())
            {
                //https://rajatmig29.wordpress.com/2012/09/26/search-for-item-in-list-and-update-it-using-linq/
                logIndexList.Where(f => f.FileName == logIndex.FileName)
                .Select(u =>
                {
                    u = logIndex; //if caller need to call Combine by itself. in here replace it.
                    return u;
                }).ToList();
            }
            else
            {
                logIndexList.Add(logIndex);
            }

            return logIndexList;
        }
        

        public static void Add(this List<ProcessingHistory> processing,
           DateTime time,LogProcessState processState, string errorMessage="")
        {
            if (processing.IsNull()) throw new NullReferenceException();

            var processingHistory = new ProcessingHistory
            {
               Time = time,
               ProcessSate = processState,
               ErrorMessage = errorMessage
            };
            processing.Add(processingHistory);
        }
    }
}