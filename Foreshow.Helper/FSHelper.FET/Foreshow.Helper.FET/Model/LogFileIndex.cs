#region

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Foreshow.Helper.Model;
using log4net;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class LogFileIndex
    {
        public LogFileIndex()
        {
            HistoryList = new List<ProcessingHistory>();
            UpdateToDb = false;
        }

        public string FileName { get; set; }
        public string CurrentFileName { get; set; }
        public string CacheFileName { get; set; }
        public string HistoryFileName { get; set; }
        public LogProcessState State { get; set; }
        public bool UpdateToDb { get; set; }

        public DateTime ModifiedTime { get; set; }
        public int RetryTime { get; set; }

        public List<ProcessingHistory> HistoryList { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }

    [Serializable]
    public class ProcessingHistory
    {
        public DateTime Time { get; set; }
        public LogProcessState ProcessSate { get; set; }
        public string Message { get; set; }
    }

    [Serializable]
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
//                Logger.Debug("GetCurrentIndex: for File {0}".FormatString(fileName));
                return indexList.FirstOrDefault(c =>
                    c.FileName.Equals(fileName) ||
                    c.CurrentFileName.Equals(fileName)
                    )
                    ;
            }
            catch (Exception exp)
            {
                Logger.Debug("GetCurrentIndex: " + indexList.ToJson());
                Logger.Debug("GetCurrentIndex: for File {0}".FormatString(fileName));
                Logger.Error("GetCurrentIndex: Error", exp);
                return new LogFileIndex();
            }
        }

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
            try
            {
                if (!currentFile.IsEmpty())
                {
                    var updateIndex = indexList.First(
                        o => o.CurrentFileName.Equals(currentFile) ||
                             o.FileName.Equals(currentFile)
                        );
                    if (updateIndex.IsNotNull())
                    {
                        updateIndex = updateIndex.UpdateCurrent(newFileName, state, message);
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
            string message = "")
        {
            updateIndex.CurrentFileName = newFileName.IsEmpty() ? updateIndex.CurrentFileName : newFileName;
            updateIndex.State = state;
            updateIndex.ModifiedTime = DateTime.Now;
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
            logIndex.CurrentFileName = currentIndex.CurrentFileName;
            logIndex.ModifiedTime = currentIndex.ModifiedTime.IsNull() ? DateTime.Now : currentIndex.ModifiedTime;
            logIndex.State = currentIndex.State.IsNull() ? logIndex.State : currentIndex.State;
            logIndex.RetryTime = currentIndex.RetryTime.IsNull() ? logIndex.RetryTime : currentIndex.RetryTime;
            logIndex.HistoryList = currentIndex.HistoryList;
            logIndex.CacheFileName = currentIndex.CacheFileName;
            logIndex.HistoryFileName = currentIndex.HistoryFileName;
            //logIndex.HistoryList.Add(currentIndex.ModifiedTime, currentIndex.State);
            return logIndex;
        }

        public static LogFileIndex Replace(this LogFileIndex logIndex, LogFileIndex currentIndex)
        {
            if (currentIndex.IsNull()) return new LogFileIndex();
            return currentIndex;
        }

        public static List<LogFileIndex> InsertOrUpdate(this List<LogFileIndex> logIndexList, LogFileIndex updateIndex)
        {
            try
            {
                var toUpdateIndex = logIndexList
                    .Where(f => f.FileName.Equals(updateIndex.FileName));
//                Logger.Debug("InsertOrUpdate: toUpdateIndex: " + toUpdateIndex.ToJson());
//                Logger.Debug("InsertOrUpdate: updateIndex: " + updateIndex.ToJson());
                if (toUpdateIndex.Any())
                {
                    //https://rajatmig29.wordpress.com/2012/09/26/search-for-item-in-list-and-update-it-using-linq/
                    //https://social.msdn.microsoft.com/Forums/en-US/79c3c2b6-236b-40ca-a2e0-0f1fd11b4e67/linq-to-object-update-properties?forum=linqprojectgeneral
//                    logIndexList = 
//                        logIndexList.Where( o => o.FileName != updateIndex.FileName)
//                        .Concat(
//                            logIndexList.Where(
//                            w => w.FileName.Equals(updateIndex.FileName)
//                            )
//                            .Select(i =>
//                            {
//                                i = updateIndex;
//                                return i;
//                            }
//                            )
//                        )
//                        .ToList();
                    logIndexList.Where(
                        w => w.FileName.Equals(updateIndex.FileName)
                        )
                        .Select(i =>
                        {
                            i.Combine(updateIndex);
                            //i.Replace(updateIndex);
                            return i;
                        }
                        ).ToList();
//                    http://stackoverflow.com/questions/19930450/conditional-updating-a-list-using-linq
//                    
//                    logIndexList
//                            .Where(w => w.FileName.Equals(updateIndex.FileName))
//                            .ToList()
//                            .ForEach(i =>
//                            {
//                                i = updateIndex;
//                                return i;
//                            }
//                    );

                    //Logger.Debug("InsertOrUpdate: logIndexList: "+ logIndexList.ToJson());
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