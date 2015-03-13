using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Foreshow.Helper.Model;
using log4net;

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
        public string CacheFileName { get; set; }
        public string HistoryFileName { get; set; }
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
        public string Message { get; set; }
    }

    public enum LogProcessState
    {
        [XmlEnum(Name = "Uninitialized")] Uninitialized = 0,

        [XmlEnum(Name = "Success")] Success = 1,

        [XmlEnum(Name = "Add")] Add = 10,

        [XmlEnum(Name = "Lock")] Lock = 20,


        [XmlEnum(Name = "Cached")] Cached = 30,

        [XmlEnum(Name = "Error")] Error = -1,

        [XmlEnum(Name = "Saved")] Saved = 40,

        [XmlEnum(Name = "Deleted")] Deleted = 50,
    }

    public static class ListLogFileIndexExtension
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (LogFileIndex));

        public static string GetCurrentFilename(this List<LogFileIndex> indexList, string fileName)
        {
            return indexList.First(c =>
                c.FileName.Equals(fileName) ||
                c.CurrentFileName.Equals(fileName)
                ).CurrentFileName;
        }

        public static LogFileIndex GetCurrentIndex(this List<LogFileIndex> indexList, string fileName)
        {
            try
            {
                Logger.Debug("GetCurrentIndex: for File {0}".FormatString(fileName));
                return indexList.FirstOrDefault(c =>
                c.FileName.Equals(fileName) ||
                c.CurrentFileName.Equals(fileName)
                )
                ;
            }
            catch (Exception exp)
            {
                Logger.Debug(indexList.ToJson());
                Logger.Error("GetCurrentIndex: Error", exp);
                return new LogFileIndex();
            }
            
        }

        public static void AddRange(this List<LogFileIndex> indexList,
            List<string> fileNames)
        {
            if (indexList.IsNull()) throw new NullReferenceException();

            foreach (string fileName in fileNames)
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
            try
            {
                if (!currentFile.IsEmpty())
                {
                    LogFileIndex updateIndex = indexList.First(
                        o => o.CurrentFileName.Equals(currentFile) ||
                             o.FileName.Equals(currentFile)
                        );
                    if (updateIndex.IsNotNull())
                    {
                        updateIndex =  updateIndex.UpdateCurrent(newFileName, state, message);
                        indexList.InsertOrUpdate(updateIndex);
                    }
                    else
                    {
                        Logger.Warn("UpdateCurrent: Cant found current File:{0}");
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateCurrent: Error", exp);
            }


            return indexList;
        }

        public static LogFileIndex UpdateCurrent(this LogFileIndex updateIndex,
            string newFileName, 
            LogProcessState state, 
            string message ="")
        {
            updateIndex.CurrentFileName = newFileName.IsEmpty() ? updateIndex.CurrentFileName : newFileName;
            updateIndex.State = state;
            updateIndex.HistoryList.Add(
                DateTime.Now, state, message);
            return updateIndex;
        }

        //http://stackoverflow.com/questions/8391885/storing-data-into-list-with-class
        public static void Add(this List<LogFileIndex> indexList,
            string fileName)
        {
            if (indexList.IsNull()) throw new NullReferenceException();

            var indexLog = new LogFileIndex
            {
                FileName = fileName,
                CurrentFileName = fileName,
                State = LogProcessState.Add,
                ModifiedTime = DateTime.Now,
                RetryTime = 0
            };
            indexLog.HistoryList.Add(indexLog.ModifiedTime, indexLog.State);
            indexList.Add(indexLog);
        }

        public static LogFileIndex Combine(this LogFileIndex logIndex, LogFileIndex currentIndex)
        {
            if (logIndex.IsNull()) logIndex = new LogFileIndex();
            if (currentIndex.IsNull()) return logIndex;

            logIndex.FileName = currentIndex.FileName;
            logIndex.CurrentFileName = currentIndex.CurrentFileName.IsEmpty()
                ? logIndex.CurrentFileName
                : currentIndex.CurrentFileName;
            logIndex.ModifiedTime = currentIndex.ModifiedTime.IsNull() ? DateTime.Now : currentIndex.ModifiedTime;
            logIndex.State = currentIndex.State.IsNull() ? logIndex.State : currentIndex.State;
            logIndex.RetryTime = currentIndex.RetryTime.IsNull() ? logIndex.RetryTime : currentIndex.RetryTime;
            logIndex.HistoryList.AddRange(currentIndex.HistoryList);
            logIndex.HistoryList.Add(currentIndex.ModifiedTime, currentIndex.State);
            return logIndex;
        }
        
        public static List<LogFileIndex> InsertOrUpdate(this List<LogFileIndex> logIndexList, LogFileIndex updateIndex)
        {
            try
            {
                IEnumerable<LogFileIndex> toUpdateIndex = logIndexList
                    .Where(f => f.FileName.Equals(updateIndex.FileName));
                Logger.Debug("InsertOrUpdate: toUpdateIndex: " + toUpdateIndex.ToJson());
                Logger.Debug("InsertOrUpdate: updateIndex: " + updateIndex.ToJson());
                if (toUpdateIndex.Any())
                {
                    //https://rajatmig29.wordpress.com/2012/09/26/search-for-item-in-list-and-update-it-using-linq/
                   return logIndexList.Where(
                        w => w.FileName.Equals(updateIndex.FileName)
                        )
                        .Select(i =>
                        {
                            i = updateIndex;
                            return i;
                        }
                        ).ToList();

//                  Logger.Debug("InsertOrUpdate: logIndexList: "+ logIndexList.ToJson());
                }
                else
                {
                    logIndexList.Add(updateIndex);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("updateIndex: " + updateIndex.ToJson());
                Logger.Error("InsertOrUpdate Error", exp);
            }

            return logIndexList;
        }


        public static void Add(this List<ProcessingHistory> processing,
            DateTime time, LogProcessState processState, string errorMessage = "")
        {
            if (processing.IsNull()) throw new NullReferenceException();

            var processingHistory = new ProcessingHistory
            {
                Time = time,
                ProcessSate = processState,
                Message = errorMessage
            };
            processing.Add(processingHistory);
        }
    }
}