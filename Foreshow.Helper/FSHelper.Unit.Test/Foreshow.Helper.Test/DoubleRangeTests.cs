// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DoubleRangeTests.cs" company="">
//   
// </copyright>
// <summary>
//   The double range tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Test
{
    #region

    using System;

    using Foreshow.Helper.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The double range tests.
    /// </summary>
    [TestClass]
    [Ignore]
    public class DoubleRangeTests
    {
        /// <summary>
        /// The double range test.
        /// </summary>
        [TestMethod]
        [TestCategory("Helper.Range")]
        public void DoubleRangeTest()
        {
            double? numnull = null;
            var range = new DoubleRange(numnull, numnull);

            CheckRange(numnull, range);
            CheckRange(5, range);

            range.Start = 5;
            CheckRange(1, range, false);
            CheckRange(-1, range, false);

            range.End = 10;
            CheckRange(7, range);

            // Range include test.
            CheckRange(range, range);
            var range2 = new DoubleRange(2, 5);
            CheckRange(range2, range, false);

            range2.Start = null;
            range2.End = null;
            CheckRange(range2, range, true);

            range2.Start = 10;
            range2.End = null;
            range.Start = 5;
            range.End = null;
            CheckRange(range2, range, true);
        }

        /// <summary>
        /// The check range.
        /// </summary>
        /// <param name="num">
        /// The num.
        /// </param>
        /// <param name="range">
        /// The range.
        /// </param>
        /// <param name="except">
        /// The except.
        /// </param>
        public void CheckRange(double? num, DoubleRange range, bool except = true)
        {
            Console.WriteLine(" Number: {0}, Range: {1}", num, range);
            Assert.AreEqual(except, range.Includes(num));
            Console.WriteLine("in Range? Except:{0} Actual: {1}", except, range.Includes(num));
        }

        /// <summary>
        /// The check range.
        /// </summary>
        /// <param name="compareRange">
        /// The compare range.
        /// </param>
        /// <param name="range">
        /// The range.
        /// </param>
        /// <param name="except">
        /// The except.
        /// </param>
        public void CheckRange(DoubleRange compareRange, DoubleRange range, bool except = true)
        {
            Console.WriteLine(" search: {0}, Range: {1}", compareRange, range);
            Assert.AreEqual(except, range.Includes(compareRange));
            Console.WriteLine("in Range? Except:{0} Actual: {1}", except, range.Includes(compareRange));
            Console.WriteLine("Overlap? Actual: {0}", range.Overlap(compareRange, range));
            Console.WriteLine("Intersection: {0}", range.GetIntersection(compareRange, range));

            Console.WriteLine("\n\n");
        }
    }
}