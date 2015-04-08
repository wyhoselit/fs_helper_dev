#region

using System.Collections.Generic;
using System.Linq;

#endregion

namespace Foreshow.Helper
{
    /// <summary>
    ///     Enumerable Extensions
    /// </summary>
    public static class IEnumerableExtensions
    {
        /// <summary>
        ///     Ins the sets of.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source">The source.</param>
        /// <param name="max">The maximum.</param>
        /// <returns></returns>
        public static IEnumerable<List<T>> InSetsOf<T>(this IEnumerable<T> source, int max)
        {
            //http://stackoverflow.com/questions/3773403/linq-partition-list-into-lists-of-8-members
            var toReturn = new List<T>(max);
            foreach (var item in source)
            {
                toReturn.Add(item);
                if (toReturn.Count == max)
                {
                    yield return toReturn;
                    toReturn = new List<T>(max);
                }
            }
            if (toReturn.Any())
            {
                yield return toReturn;
            }
        }
    }
}