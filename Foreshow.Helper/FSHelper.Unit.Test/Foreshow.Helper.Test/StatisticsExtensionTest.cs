// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatisticsExtensionTest.cs" company="">
//   
// </copyright>
// <summary>
//   The statistics extension test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Test
{
    #region

    using System;
    using System.Linq;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The statistics extension test.
    /// </summary>
    [TestClass]
    [Ignore]
    public class StatisticsExtensionTest
    {
        // Ideal list count: x = 4n + 3
        /// <summary>
        /// The _test data ideal.
        /// </summary>
        private readonly double[] _testDataIdeal = new[]
                                                       {
                                                           19.0, 19.0, 20.0, 21.0, 22.0, 22.0, 22.0, 23.0, 23.0, 24.0, 
                                                           25.0
                                                       };

        /// <summary>
        /// The _test data large spread.
        /// </summary>
        private readonly double[] _testDataLargeSpread = { 10.9, 7.3, 1.2, 75.3, 2.3, 4.4, 1.9, 2.1, 53.0, 2.8 };

        /// <summary>
        /// The _test data not ideal.
        /// </summary>
        private readonly double[] _testDataNotIdeal = new[] { 10.9, 7.3, 1.2, 75.3, 2.3, 4.4, 1.9, 2.1, 53.0, 2.8 };

        /// <summary>
        /// The _test data small spread.
        /// </summary>
        private readonly double[] _testDataSmallSpread = { 1.9, 1.3, 1.2, 0.3, 2.3, 0.4, 1.9, 2.1, 2.0, 1.8 };

        /// <summary>
        /// The binomial probability fair.
        /// </summary>
        [TestMethod]
        [TestCategory("BinomialProbability")]
        public void BinomialProbabilityFair()
        {
            const int trials = 10;
            const double successProbability = 0.5;
            const int successes = 5;

            var result = trials.BinomialProbability(successProbability, successes);

            Assert.AreEqual(expected: 0.24609375, actual: result);
            Console.WriteLine("Binomial Probability fair coin is {0}", result);
        }

        /// <summary>
        /// The binomial probability loaded.
        /// </summary>
        [TestMethod]
        [TestCategory("BinomialProbability")]
        public void BinomialProbabilityLoaded()
        {
            const int trials = 10;
            const double successProbability = 0.8;
            const int successes = 5;

            var result = trials.BinomialProbability(successProbability, successes);

            Assert.AreEqual(expected: 0.026424115199999976, actual: result);
            Console.WriteLine("Binomial Probability loaded coin is {0}", result);
        }

        /// <summary>
        /// The factorial_ one.
        /// </summary>
        [TestMethod]
        [TestCategory("BinomialProbability")]
        public void Factorial_One()
        {
            var result = 1.Factorial();

            Assert.AreEqual(expected: 1, actual: result);
            Console.WriteLine("Factorial of 1 is {0}", result);
        }

        /// <summary>
        /// The factorial_ five.
        /// </summary>
        [TestMethod]
        [TestCategory("BinomialProbability")]
        public void Factorial_Five()
        {
            var result = 5.Factorial();

            Assert.AreEqual(expected: 120, actual: result);
            Console.WriteLine("Factorial of 5 is {0}", result);
        }

        /// <summary>
        /// The factorial_ zero.
        /// </summary>
        [TestMethod]
        [TestCategory("BinomialProbability")]
        public void Factorial_Zero()
        {
            var result = 0.Factorial();

            Assert.AreEqual(expected: 1, actual: result);
            Console.WriteLine("Factorial of 0 is {0}", result);
        }

        /// <summary>
        /// The factorial_ minus one.
        /// </summary>
        [TestMethod]
        [TestCategory("BinomialProbability")]
        public void Factorial_MinusOne()
        {
            var result = -1.Factorial();

            Assert.AreEqual(expected: -1, actual: result);
            Console.WriteLine("Factorial of -1 is {0}", result);
        }

        /// <summary>
        /// The probability of having cancer given test is positive.
        /// </summary>
        [TestMethod]
        [TestCategory("BayesTheoremTests")]
        public void ProbabilityOfHavingCancerGivenTestIsPositive()
        {
            // PRIOR BELIEVE: P(C)
            // Estimated probability that you have cancer 
            const double prior = 0.01;

            // EVIDENCE: P(Pos|C) sensitivity
            // The probability that the testresult is positive
            // if you have cancer 
            const double sensitivity = 0.9;

            // COMPLEMENTAIRY EVIDENCE: P(Neg|C') specitivity
            // The probability that the testresult is negative
            // if you don't have cancer
            const double specificity = 0.8;

            // POSTERIOR: P(C|Pos) 
            // The probability that someone has cancer
            // if the test is positive
            var result = prior.BayesTheorem(sensitivity, specificity);

            Assert.AreEqual(0.04347826086956523, result);
            Console.WriteLine("Probability of {0:0.00}%", result * 100);
        }

        /// <summary>
        /// The lower quartile on ideal list.
        /// </summary>
        [TestMethod]
        [TestCategory("QuartilesTests")]
        public void LowerQuartileOnIdealList()
        {
            var result = _testDataIdeal.FirstQuartile();

            Assert.AreEqual(expected: 20.0, actual: result);
            Console.WriteLine("Lower quartile (xL): {0}", result);
        }

        /// <summary>
        /// The lower quartile on no t ideal list.
        /// </summary>
        [TestMethod]
        [TestCategory("QuartilesTests")]
        public void LowerQuartileOnNoTIdealList()
        {
            var result = _testDataNotIdeal.FirstQuartile();

            Assert.AreEqual(expected: 2.05, actual: result);
            Console.WriteLine("Lower quartile (xL): {0}", result);
        }

        /// <summary>
        /// The upper quartile on ideal list.
        /// </summary>
        [TestMethod]
        [TestCategory("QuartilesTests")]
        public void UpperQuartileOnIdealList()
        {
            var result = _testDataIdeal.ThirdQuartile();

            Assert.AreEqual(expected: 23.0, actual: result);
            Console.WriteLine("Upper quartile (xU): {0}", result);
        }

        /// <summary>
        /// The upper quartile on no t ideal list.
        /// </summary>
        [TestMethod]
        [TestCategory("QuartilesTests")]
        public void UpperQuartileOnNoTIdealList()
        {
            var result = _testDataNotIdeal.ThirdQuartile();

            Assert.AreEqual(expected: 21.425, actual: result);
            Console.WriteLine("Upper quartile (xU): {0}", result);
        }

        /// <summary>
        /// The middle quartile on ideal list.
        /// </summary>
        [TestMethod]
        [TestCategory("QuartilesTests")]
        public void MiddleQuartileOnIdealList()
        {
            var result = _testDataIdeal.MiddleQuartile();

            Assert.AreEqual(expected: 22.0, actual: result);
            Console.WriteLine("Middle quartile / median (xm): {0}", result);
        }

        /// <summary>
        /// The middle quartile on no t ideal list.
        /// </summary>
        [TestMethod]
        [TestCategory("QuartilesTests")]
        public void MiddleQuartileOnNoTIdealList()
        {
            var result = _testDataNotIdeal.OrderBy(n => n).MiddleQuartile();

            Assert.AreEqual(expected: 3.6, actual: result);
            Console.WriteLine("Middle quartile / median (xm): {0}", result);
        }

        /// <summary>
        /// The inter quartile range on ideal list.
        /// </summary>
        [TestMethod]
        [TestCategory("QuartilesTests")]
        public void InterQuartileRangeOnIdealList()
        {
            var result = _testDataIdeal.OrderBy(n => n).InterQuartileRange();

            Assert.AreEqual(expected: 3.0, actual: result);
            Console.WriteLine("InterQuartile Range is {0}", result);
        }

        /// <summary>
        /// The inter quartile range on no t ideal list.
        /// </summary>
        [TestMethod]
        [TestCategory("QuartilesTests")]
        public void InterQuartileRangeOnNoTIdealList()
        {
            var result = _testDataNotIdeal.OrderBy(n => n).InterQuartileRange();

            Assert.AreEqual(expected: 19.375, actual: result);
            Console.WriteLine("InterQuartile Range is {0}", result);
        }

        /// <summary>
        /// The mean on list of double should return mean.
        /// </summary>
        [TestMethod]
        [TestCategory("AveragesTests")]
        public void MeanOnListOfDoubleShouldReturnMean()
        {
            var list = new[] { 1.0, 2.4, 3.2, 4.9, 5.5, 6.3, 7.2 };

            var result = list.Mean();

            Assert.AreEqual(4.3571428571428568, result);
            Console.WriteLine("Mean is {0}", result);
        }

        /// <summary>
        /// The median on odd list of double should return median.
        /// </summary>
        [TestMethod]
        [TestCategory("AveragesTests")]
        public void MedianOnOddListOfDoubleShouldReturnMedian()
        {
            var list = new[] { 1.0, 2.4, 3.2, 4.9, 5.5, 6.3, 7.2 };

            var result = list.Median();

            Assert.AreEqual(4.9, result);
            Console.WriteLine("Median is {0}", result);
        }

        /// <summary>
        /// The median on even list of double should return median.
        /// </summary>
        [TestMethod]
        [TestCategory("AveragesTests")]
        public void MedianOnEvenListOfDoubleShouldReturnMedian()
        {
            var list = new[] { 1.0, 2.4, 3.2, 4.9, 5.5, 6.3, 7.2, 8.3 };

            var result = list.Median();

            Assert.AreEqual(5.2, result);
            Console.WriteLine("Median is {0}", result);
        }

        /// <summary>
        /// The mode on list of double should return two modes.
        /// </summary>
        [TestMethod]
        [TestCategory("AveragesTests")]
        public void ModeOnListOfDoubleShouldReturnTwoModes()
        {
            var list = new[] { 1.0, 2.4, 3.2, 1.0, 4.9, 5.5, 6.3, 7.2, 2.4, 8.3 };

            var result = list.Modes();

            Assert.AreEqual(1.0, result.ElementAt(0));
            Assert.AreEqual(2.4, result.ElementAt(1));
            Console.WriteLine("Modes are {0}, {1}", result.ElementAt(0), result.ElementAt(1));
        }

        /// <summary>
        /// The mode on list of double should return one modes.
        /// </summary>
        [TestMethod]
        [TestCategory("AveragesTests")]
        public void ModeOnListOfDoubleShouldReturnOneModes()
        {
            var list = new[] { 1.0, 2.4, 3.2, 4.9, 5.5, 6.3, 7.2, 2.4, 8.3 };

            var result = list.Modes();

            Assert.AreEqual(2.4, result.ElementAt(0));
            Console.WriteLine("Mode is {0}", result.ElementAt(0));
        }

        /// <summary>
        /// The mode on list of double should return no modes.
        /// </summary>
        [TestMethod]
        [TestCategory("AveragesTests")]
        public void ModeOnListOfDoubleShouldReturnNoModes()
        {
            var list = new[] { 1.0, 2.4, 3.2, 4.9, 5.5, 6.3, 7.2, 2.5, 8.3 };

            var result = list.Modes();

            Assert.AreEqual(0, result.Count());
        }

        /// <summary>
        /// The mean on empty list should throw exception.
        /// </summary>
        [TestMethod]
        [TestCategory("AveragesTests")]
        [ExpectedException(typeof(InvalidOperationException))]
        public void MeanOnEmptyListShouldThrowException()
        {
            var list = new double[] { };

            list.Mean(m => m);
        }

        /// <summary>
        /// The median on empty list should throw exception.
        /// </summary>
        [TestMethod]
        [TestCategory("AveragesTests")]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void MedianOnEmptyListShouldThrowException()
        {
            var list = new double[] { };

            list.Median();
        }

        /// <summary>
        /// The variance on large spread list should return valid.
        /// </summary>
        [TestMethod]
        [TestCategory("SpreadTest")]
        public void VarianceOnLargeSpreadListShouldReturnValid()
        {
            var result = _testDataLargeSpread.Variance();
            Assert.AreEqual(609.45959999999991, result);
            Console.WriteLine("Variance is {0}", result);
        }

        /// <summary>
        /// The variance on small spread list should return valid.
        /// </summary>
        [TestMethod]
        [TestCategory("SpreadTest")]
        public void VarianceOnSmallSpreadListShouldReturnValid()
        {
            var result = _testDataSmallSpread.Variance();

            Assert.AreEqual(0.44360000000000011, result);
            Console.WriteLine("Variance is {0}", result);
        }

        /// <summary>
        /// The standard deviation on large spread list should return valid.
        /// </summary>
        [TestMethod]
        [TestCategory("SpreadTest")]
        public void StandardDeviationOnLargeSpreadListShouldReturnValid()
        {
            var result = _testDataLargeSpread.StandardDeviation();

            Assert.AreEqual(24.687235568204066, result);
            Console.WriteLine("Standard Deviation is {0}", result);
        }

        /// <summary>
        /// The standard deviation on small spread list should return valid.
        /// </summary>
        [TestMethod]
        [TestCategory("SpreadTest")]
        public void StandardDeviationOnSmallSpreadListShouldReturnValid()
        {
            var result = _testDataSmallSpread.StandardDeviation();

            Assert.AreEqual(0.66603303221386856, result);
            Console.WriteLine("Standard Deviation is {0}", result);
        }
    }
}