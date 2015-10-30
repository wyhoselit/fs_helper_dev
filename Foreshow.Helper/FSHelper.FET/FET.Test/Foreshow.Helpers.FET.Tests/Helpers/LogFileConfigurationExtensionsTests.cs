// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogFileConfigurationExtensionsTests.cs" company="">
//   
// </copyright>
// <summary>
//   The log file configuration extensions tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers.Tests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Foreshow.Helper.FET.Model;
    using Foreshow.Helper.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The log file configuration extensions tests.
    /// </summary>
    [TestClass]
    public class LogFileConfigurationExtensionsTests
    {
        /// <summary>
        /// The config.
        /// </summary>
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
                                                                  {
                                                                      LogFolder =
                                                                          @"SampleLog\Traffic"
                                                                  };

        /// <summary>
        /// The raw engine.
        /// </summary>
        private RawAsyncEngine rawEngine = new RawAsyncEngine(CONFIG);

        /// <summary>
        /// The add or update current file test.
        /// </summary>
        [TestMethod()]
        [TestCategory("Traffic.Log.Index")]
        public void AddOrUpdateCurrentFileTest()
        {
            var logFileName = "SampleLog\\Traffic\\A20140311.1500+0800-20140311.1505+0800_timeseriesraw.csv";
            var getIndex = CONFIG.GetIndexFile();

            var currentLog = getIndex.GetCurrentIndex(logFileName);

            CONFIG.AddOrUpdateCurrentFile(
                currentLog.CurrentFileName, 
                logFileName + "." + LogProcessState.Lock.ToString(), 
                LogProcessState.Lock, 
                "Test");

            getIndex = CONFIG.GetIndexFile();
            Console.WriteLine("{0} : Info", logFileName);
            Console.WriteLine(getIndex.GetCurrentIndex(logFileName).ToJson(JsonFormatting.Indented));
        }

        /// <summary>
        /// The update index file test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Log.Index")]
        public void UpdateIndexFileTest()
        {
            CONFIG.LogFileFilter.Add(".delme");
            var indexFile = rawEngine.Configuration.GetIndexFile();

            Assert.AreEqual(true, File.Exists(rawEngine.Configuration.IndexFile));

            Console.WriteLine("Current Index Context");
            Console.WriteLine(
                rawEngine.Configuration.IndexFile.ReadJsonFile<List<LogFileIndex>>().ToJson(JsonFormatting.Indented));
        }

        // [TestMethod]
        /// <summary>
        /// The test updatelist.
        /// </summary>
        public void TestUpdatelist()
        {
            var list = new List<Myclass>
                           {
                               new Myclass { name = "di", age = 0 }, 
                               new Myclass { name = "marks", age = 0 }, 
                               new Myclass { name = "grade", age = 0 }
                           };
            list.Where(w => w.name == "di").ToList().ForEach(i => i.age = 10);
            list.ForEach(i => Console.WriteLine(i.name + ":" + i.age));

            var updateClass = new Myclass { name = "marks", age = 5 };
            list.Where(w => w.name == updateClass.name).Select(
                i =>
                    {
                        i.name = updateClass.name;
                        i.age = updateClass.age;
                        return i;
                    }).ToList();

            list.ForEach(i => Console.WriteLine(i.name + ":" + i.age));
        }

        /// <summary>
        /// The log file process test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Log.Index")]
        public void LogFileProcessTest()
        {
            var indexFiles = rawEngine.Configuration.GetIndexFile();

            Console.WriteLine("Number of index: #{0}", indexFiles.Count);

            var currentFile = indexFiles[0].CurrentFileName;
            Console.WriteLine("current file name: {0}", indexFiles[0].FileName);

            var processFile = rawEngine.Configuration.LogFileProcess(currentFile, LogProcessState.Lock);

            Console.WriteLine("LockFile: {0}", processFile);

            Assert.AreEqual(true, File.Exists(processFile));

            processFile = rawEngine.Configuration.LogFileProcess(processFile, LogProcessState.Success);

            Console.WriteLine("Success File: {0}", processFile);

            Assert.AreEqual(true, File.Exists(processFile));

            processFile = rawEngine.Configuration.LogFileProcess(processFile, LogProcessState.Saved);

            Console.WriteLine("Save File: {0}", processFile);

            Assert.AreEqual(true, File.Exists(processFile));

            processFile = rawEngine.Configuration.LogFileProcess(processFile, LogProcessState.Add);

            Console.WriteLine("Add File: {0}", processFile);

            Assert.AreEqual(true, File.Exists(processFile));

            // Assert.Fail();
        }

        /// <summary>
        /// The clean history test.
        /// </summary>
        [TestMethod()]
        public void CleanHistoryTest()
        {
            rawEngine.Configuration.CleanHistory();
            rawEngine.Configuration.LogFolderInformation();
        }

        /// <summary>
        /// The save index file test.
        /// </summary>
        [TestMethod()]
        public void SaveIndexFileTest()
        {
            var emptyEngine = new RawAsyncEngine();
            emptyEngine.Configuration.LogIndex = new List<LogFileIndex>();
            emptyEngine.Configuration.SaveIndexFile();
        }

        /// <summary>
        /// The myclass.
        /// </summary>
        private class Myclass
        {
            /// <summary>
            /// Gets or sets the name.
            /// </summary>
            public string name { get; set; }

            /// <summary>
            /// Gets or sets the age.
            /// </summary>
            public decimal age { get; set; }
        }
    }
}