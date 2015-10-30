// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusEngineTests.cs" company="">
//   
// </copyright>
// <summary>
//   The log status engine tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers.Tests
{
    #region

    using System;

    using Foreshow.Helper.FET.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The log status engine tests.
    /// </summary>
    [TestClass()]
    public class LogStatusEngineTests
    {
        /// <summary>
        /// The config.
        /// </summary>
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
                                                                  {
                                                                      LogFolder =
                                                                          @"SampleLog\LogStatus"
                                                                  };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly LogStatusEngine _engine = new LogStatusEngine(CONFIG);

        /// <summary>
        /// The get log status nodes test.
        /// </summary>
        [TestMethod()]
        public void GetLogStatusNodesTest()
        {
            var nodes = _engine.GetLogStatusNodes();
            Assert.AreNotEqual(0, nodes.Count);

            Console.WriteLine("LogStatus Nodes Info: {0}", nodes.Information);
        }
    }
}