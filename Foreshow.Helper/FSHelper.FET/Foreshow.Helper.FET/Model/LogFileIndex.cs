// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogFileIndex.cs" company="">
//   
// </copyright>
// <summary>
//   The log file index.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;

    using Foreshow.Helper.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The log file index.
    /// </summary>
    [Serializable]
    public class LogFileIndex
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LogFileIndex"/> class.
        /// </summary>
        public LogFileIndex()
        {
            HistoryList = new List<ProcessingHistory>();
            UpdateToDb = false;
        }

        /// <summary>
        /// Gets or sets the file name.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the current file name.
        /// </summary>
        public string CurrentFileName { get; set; }

        /// <summary>
        /// Gets or sets the cache file name.
        /// </summary>
        public string CacheFileName { get; set; }

        /// <summary>
        /// Gets or sets the history file name.
        /// </summary>
        public string HistoryFileName { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        public LogProcessState State { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether update to db.
        /// </summary>
        public bool UpdateToDb { get; set; }

        /// <summary>
        /// Gets or sets the modified time.
        /// </summary>
        public DateTime ModifiedTime { get; set; }

        /// <summary>
        /// Gets or sets the retry time.
        /// </summary>
        public int RetryTime { get; set; }

        /// <summary>
        /// Gets or sets the history list.
        /// </summary>
        public List<ProcessingHistory> HistoryList { get; set; }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }

    /// <summary>
    /// The processing history.
    /// </summary>
    [Serializable]
    public class ProcessingHistory
    {
        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// Gets or sets the process sate.
        /// </summary>
        public LogProcessState ProcessSate { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        public string Message { get; set; }
    }

    /// <summary>
    /// The log process state.
    /// </summary>
    [Serializable]
    public enum LogProcessState
    {
        /// <summary>
        /// The uninitialized.
        /// </summary>
        [XmlEnum(Name = "Uninitialized")]
        Uninitialized = 0, 

        /// <summary>
        /// The success.
        /// </summary>
        [XmlEnum(Name = "Success")]
        Success = 1, 

        /// <summary>
        /// The add.
        /// </summary>
        [XmlEnum(Name = "Add")]
        Add = 10, 

        /// <summary>
        /// The lock.
        /// </summary>
        [XmlEnum(Name = "Lock")]
        Lock = 20, 

        /// <summary>
        /// The cached.
        /// </summary>
        [XmlEnum(Name = "Cached")]
        Cached = 30, 

        /// <summary>
        /// The error.
        /// </summary>
        [XmlEnum(Name = "Error")]
        Error = -1, 

        /// <summary>
        /// The saved.
        /// </summary>
        [XmlEnum(Name = "Saved")]
        Saved = 40, 

        /// <summary>
        /// The deleted.
        /// </summary>
        [XmlEnum(Name = "Deleted")]
        Deleted = 50, 
    }

    /// <summary>
    /// The list log file index extension.
    /// </summary>
    public static class ListLogFileIndexExtension
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(LogFileIndex));

        /// <summary>
        /// The get current filename.
        /// </summary>
        /// <param name="indexList">
        /// The index list.
        /// </param>
        /// <param name="fileName">
        /// The file name.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string GetCurrentFilename(this List<LogFileIndex> indexList, string fileName)
        {
            return
                indexList.First(c => c.FileName.Equals(fileName) || c.CurrentFileName.Equals(fileName)).CurrentFileName;
        }

        /// <summary>
        /// The get current index.
        /// </summary>
        /// <param name="indexList">
        /// The index list.
        /// </param>
        /// <param name="fileName">
        /// The file name.
        /// </param>
        /// <returns>
        /// The <see cref="LogFileIndex"/>.
        /// </returns>
        public static LogFileIndex GetCurrentIndex(this List<LogFileIndex> indexList, string fileName)
        {
            try
            {
                // Logger.Debug("GetCurrentIndex: for File {0}".FormatString(fileName));
                return indexList.FirstOrDefault(c => c.FileName.Equals(fileName) || c.CurrentFileName.Equals(fileName));
            }
            catch (Exception exp)
            {
                Logger.Debug("GetCurrentIndex: " + indexList.ToJson());
                Logger.Debug("GetCurrentIndex: for File {0}".FormatString(fileName));
                Logger.Error("GetCurrentIndex: Error", exp);
                return new LogFileIndex();
            }
        }

        /// <summary>
        /// The add range.
        /// </summary>
        /// <param name="indexList">
        /// The index list.
        /// </param>
        /// <param name="fileNames">
        /// The file names.
        /// </param>
        /// <exception cref="NullReferenceException">
        /// </exception>
        public static void AddRange(this List<LogFileIndex> indexList, List<string> fileNames)
        {
            if (indexList.IsNull())
            {
                throw new NullReferenceException();
            }

            foreach (var fileName in fileNames)
            {
                indexList.Add(fileName);
            }
        }

        /// <summary>
        /// The update current.
        /// </summary>
        /// <param name="indexList">
        /// The index list.
        /// </param>
        /// <param name="currentFile">
        /// The current file.
        /// </param>
        /// <param name="newFileName">
        /// The new file name.
        /// </param>
        /// <param name="state">
        /// The state.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<LogFileIndex> UpdateCurrent(
            this List<LogFileIndex> indexList, 
            string currentFile, 
            string newFileName, 
            LogProcessState state, 
            string message)
        {
            try
            {
                if (!currentFile.IsEmpty())
                {
                    var updateIndex =
                        indexList.First(o => o.CurrentFileName.Equals(currentFile) || o.FileName.Equals(currentFile));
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

        /// <summary>
        /// The update current.
        /// </summary>
        /// <param name="updateIndex">
        /// The update index.
        /// </param>
        /// <param name="newFileName">
        /// The new file name.
        /// </param>
        /// <param name="state">
        /// The state.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <returns>
        /// The <see cref="LogFileIndex"/>.
        /// </returns>
        public static LogFileIndex UpdateCurrent(
            this LogFileIndex updateIndex, 
            string newFileName, 
            LogProcessState state, 
            string message = "")
        {
            updateIndex.CurrentFileName = newFileName.IsEmpty() ? updateIndex.CurrentFileName : newFileName;
            updateIndex.State = state;
            updateIndex.ModifiedTime = DateTime.Now;
            updateIndex.HistoryList.Add(DateTime.Now, state, message);
            return updateIndex;
        }

        // http://stackoverflow.com/questions/8391885/storing-data-into-list-with-class
        /// <summary>
        /// The add.
        /// </summary>
        /// <param name="indexList">
        /// The index list.
        /// </param>
        /// <param name="fileName">
        /// The file name.
        /// </param>
        /// <exception cref="NullReferenceException">
        /// </exception>
        public static void Add(this List<LogFileIndex> indexList, string fileName)
        {
            if (indexList.IsNull())
            {
                throw new NullReferenceException();
            }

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

        /// <summary>
        /// The combine.
        /// </summary>
        /// <param name="logIndex">
        /// The log index.
        /// </param>
        /// <param name="currentIndex">
        /// The current index.
        /// </param>
        /// <returns>
        /// The <see cref="LogFileIndex"/>.
        /// </returns>
        public static LogFileIndex Combine(this LogFileIndex logIndex, LogFileIndex currentIndex)
        {
            if (logIndex.IsNull())
            {
                logIndex = new LogFileIndex();
            }

            if (currentIndex.IsNull())
            {
                return logIndex;
            }

            logIndex.FileName = currentIndex.FileName;
            logIndex.CurrentFileName = currentIndex.CurrentFileName;
            logIndex.ModifiedTime = currentIndex.ModifiedTime.IsNull() ? DateTime.Now : currentIndex.ModifiedTime;
            logIndex.State = currentIndex.State.IsNull() ? logIndex.State : currentIndex.State;
            logIndex.RetryTime = currentIndex.RetryTime.IsNull() ? logIndex.RetryTime : currentIndex.RetryTime;
            logIndex.HistoryList = currentIndex.HistoryList;
            logIndex.CacheFileName = currentIndex.CacheFileName;
            logIndex.HistoryFileName = currentIndex.HistoryFileName;

            // logIndex.HistoryList.Add(currentIndex.ModifiedTime, currentIndex.State);
            return logIndex;
        }

        /// <summary>
        /// The replace.
        /// </summary>
        /// <param name="logIndex">
        /// The log index.
        /// </param>
        /// <param name="currentIndex">
        /// The current index.
        /// </param>
        /// <returns>
        /// The <see cref="LogFileIndex"/>.
        /// </returns>
        public static LogFileIndex Replace(this LogFileIndex logIndex, LogFileIndex currentIndex)
        {
            if (currentIndex.IsNull())
            {
                return new LogFileIndex();
            }

            return currentIndex;
        }

        /// <summary>
        /// The insert or update.
        /// </summary>
        /// <param name="logIndexList">
        /// The log index list.
        /// </param>
        /// <param name="updateIndex">
        /// The update index.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<LogFileIndex> InsertOrUpdate(this List<LogFileIndex> logIndexList, LogFileIndex updateIndex)
        {
            try
            {
                var toUpdateIndex = logIndexList.Where(f => f.FileName.Equals(updateIndex.FileName));

                // Logger.Debug("InsertOrUpdate: toUpdateIndex: " + toUpdateIndex.ToJson());
                // Logger.Debug("InsertOrUpdate: updateIndex: " + updateIndex.ToJson());
                if (toUpdateIndex.Any())
                {
                    // https://rajatmig29.wordpress.com/2012/09/26/search-for-item-in-list-and-update-it-using-linq/
                    // https://social.msdn.microsoft.com/Forums/en-US/79c3c2b6-236b-40ca-a2e0-0f1fd11b4e67/linq-to-object-update-properties?forum=linqprojectgeneral
                    // logIndexList = 
                    // logIndexList.Where( o => o.FileName != updateIndex.FileName)
                    // .Concat(
                    // logIndexList.Where(
                    // w => w.FileName.Equals(updateIndex.FileName)
                    // )
                    // .Select(i =>
                    // {
                    // i = updateIndex;
                    // return i;
                    // }
                    // )
                    // )
                    // .ToList();
                    logIndexList.Where(w => w.FileName.Equals(updateIndex.FileName)).Select(
                        i =>
                            {
                                i.Combine(updateIndex);

                                // i.Replace(updateIndex);
                                return i;
                            }).ToList();

                    // http://stackoverflow.com/questions/19930450/conditional-updating-a-list-using-linq
                    // logIndexList
                    // .Where(w => w.FileName.Equals(updateIndex.FileName))
                    // .ToList()
                    // .ForEach(i =>
                    // {
                    // i = updateIndex;
                    // return i;
                    // }
                    // );

                    // Logger.Debug("InsertOrUpdate: logIndexList: "+ logIndexList.ToJson());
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

        /// <summary>
        /// The add.
        /// </summary>
        /// <param name="processing">
        /// The processing.
        /// </param>
        /// <param name="time">
        /// The time.
        /// </param>
        /// <param name="processState">
        /// The process state.
        /// </param>
        /// <param name="errorMessage">
        /// The error message.
        /// </param>
        /// <exception cref="NullReferenceException">
        /// </exception>
        public static void Add(
            this List<ProcessingHistory> processing, 
            DateTime time, 
            LogProcessState processState, 
            string errorMessage = "")
        {
            if (processing.IsNull())
            {
                throw new NullReferenceException();
            }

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