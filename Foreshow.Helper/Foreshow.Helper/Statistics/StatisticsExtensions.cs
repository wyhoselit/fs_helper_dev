// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatisticsExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Statistics Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    #endregion

    /// <summary>
    ///     Statistics Extensions
    /// </summary>
    public static class StatisticsExtensions
    {
        // http://www.remondo.net/calculate-quartiles-interquartilerange-csharp/
        // http://www.remondo.net/calculate-mean-median-mode-averages-csharp/
        // http://www.remondo.net/calculate-the-variance-and-standard-deviation-in-csharp/

        /// <summary>
        /// Firsts the quartile.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double FirstQuartile(this IEnumerable<double> list)
        {
            if (list.Count() < 4)
            {
                return default(double);
            }

            return GetQuartile(list, 0.25);
        }

        /// <summary>
        /// Thirds the quartile.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double ThirdQuartile(this IEnumerable<double> list)
        {
            if (list.Count() < 4)
            {
                return default(double);
            }

            return GetQuartile(list, 0.75);
        }

        /// <summary>
        /// Middles the quartile.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double MiddleQuartile(this IEnumerable<double> list)
        {
            if (list.Count() < 4)
            {
                return default(double);
            }

            return GetQuartile(list, 0.50);
        }

        /// <summary>
        /// Inters the quartile range.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double InterQuartileRange(this IEnumerable<double> list)
        {
            if (list.Count() < 4)
            {
                return default(double);
            }

            return list.ThirdQuartile() - list.FirstQuartile();
        }

        /// <summary>
        /// Gets the quartile.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <param name="quartile">
        /// The quartile.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        private static double GetQuartile(IEnumerable<double> list, double quartile)
        {
            list = list.OrderBy(n => n);

            // We call the lower bound value the Lower Quartile and the upper 
            // bound value the Upper Quartle. 
            // The Middle Quartile is also know as the median, 
            // as discussed in another example. 
            // The InterQuartile Range (IQR) is simply the difference between 
            // the Upper Quartile and the Lower Quartile.
            double result;

            // Get roughly the Index
            var index = quartile * (list.Count() + 1);

            // Get the remainder of that index value if exists
            var remainder = index % 1;

            // Get the integer value of that index
            index = Math.Floor(index) - 1;
            if (remainder.Equals(0))
            {
                // we have an integer value, no interpolation needed
                result = list.ElementAt((int)index);
            }
            else
            {
                // we need to interpolate
                var value = list.ElementAt((int)index);
                var interpolationValue = value.Interpolate(list.ElementAt((int)(index + 1)), remainder);
                result = value + interpolationValue;
            }

            return result;
        }

        /// <summary>
        /// Interpolates the specified a.
        /// </summary>
        /// <param name="a">
        /// A.
        /// </param>
        /// <param name="b">
        /// The b.
        /// </param>
        /// <param name="remainder">
        /// The remainder.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        private static double Interpolate(this double a, double b, double remainder)
        {
            return (b - a) * remainder;
        }

        /// <summary>
        /// Means the specified list.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double Mean(this IEnumerable<double> list)
        {
            return list.Average();
        }

        // http://stackoverflow.com/questions/5275115/add-a-median-method-to-a-list
        // https://msdn.microsoft.com/en-us/office/office365/api/bb548647(v=vs.95)
        /// <summary>
        /// Means the specified list.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the source.
        /// </typeparam>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <param name="transform">
        /// The transform.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double Mean<TSource>(this IEnumerable<TSource> list, Func<TSource, double> transform)
        {
            // Whenever you hear someone mention the average, 
            // they most often talk about the arithmetic mean. 
            // If we have a sequence of numbers, we add them all up and divide it 
            // by the total count of numbers in the sequence.
            return list.Select(transform).Mean();
        }

        /// <summary>
        /// Medians the specified list.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the source.
        /// </typeparam>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <param name="transform">
        /// The transform.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double Median<TSource>(this IEnumerable<TSource> list, Func<TSource, double> transform)
        {
            return list.Select(transform).Median();
        }

        /// <summary>
        /// Medians the specified list doubles.
        /// </summary>
        /// <param name="listDoubles">
        /// The list doubles.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double Median(this IEnumerable<double> listDoubles)
        {
            // he median divides the ordered sequence of numbers in an upper 
            // and a lower section. It takes the value in the middle of the list. 
            // If the list has an even number of values it takes the mean average of 
            // the two values in the middle of the sequence.
            var orderList = listDoubles.OrderBy(n => n).ToList();

            var listSize = orderList.Count;
            double result;
            if (listSize != 2)
            {
                if (listSize % 2 == 0)
                {
                    // even
                    var midIndex = listSize / 2;
                    result = (orderList.ElementAt(midIndex - 1) + orderList.ElementAt(midIndex)) / 2;
                }
                else
                {
                    // odd
                    var element = (double)listSize / 2;
                    element = Math.Round(element, MidpointRounding.AwayFromZero);
                    result = orderList.ElementAt((int)(element - 1));
                }
            }
            else
            {
                result = (orderList.ElementAt(0) + orderList.ElementAt(1)) / 2;
            }

            return result;
        }

        /// <summary>
        /// Modeses the specified list.
        /// </summary>
        /// <typeparam name="TSource">
        /// The type of the source.
        /// </typeparam>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <param name="transform">
        /// The transform.
        /// </param>
        /// <returns>
        /// The <see cref="IEnumerable"/>.
        /// </returns>
        public static IEnumerable<double> Modes<TSource>(
            this IEnumerable<TSource> list, 
            Func<TSource, double> transform)
        {
            return list.Select(transform).Modes();
        }

        /// <summary>
        /// Modeses the specified list.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="IEnumerable"/>.
        /// </returns>
        public static IEnumerable<double> Modes(this IEnumerable<double> list)
        {
            // The mode gives us the value that is the most frequent in a given 
            // sequence of numbers. If there are more than one we get a list of 
            // mode values
            var modesList =
                list.GroupBy(v => v)
                    .Select(valueCluster => new { Value = valueCluster.Key, Occurence = valueCluster.Count(), })
                    .ToList();
            var maxOccurence = modesList.Max(g => g.Occurence);
            return modesList.Where(x => x.Occurence == maxOccurence && maxOccurence > 1).Select(x => x.Value);
        }

        /// <summary>
        /// Variances the specified list.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double Variance(this IEnumerable<double> list)
        {
            var numbers = list.ToList();

            // We first have to calculate the mean average as shown in the previous example.
            var mean = numbers.Mean(x => x);

            // Then we compute the variance, which is defined as the squared differences 
            // from the mean average. 
            // We do this by subtracting the mean of each number in the dataset 
            // and square the result (why square?). 
            // http://www.mathsisfun.com/data/standard-deviation.html#WhySquare
            // The sum of the results divided by the count of all numbers 
            // in the dataset is the variance.
            var result = numbers.Sum(number => Math.Pow(number - mean, 2.0));
            return result / numbers.Count;
        }

        /// <summary>
        /// Standards the deviation.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double StandardDeviation(this IEnumerable<double> list)
        {
            // From there it's one step to the standard deviation. 
            // We simply by taking the square root of the variance. 
            // This gives us a nice spread estimation of the dataset.
            return Math.Sqrt(list.Variance());
        }
    }
}