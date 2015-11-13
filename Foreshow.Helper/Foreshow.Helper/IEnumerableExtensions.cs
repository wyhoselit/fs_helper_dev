// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IEnumerableExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Enumerable Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;

    #endregion

    /// <summary>
    ///     Enumerable Extensions
    /// </summary>
    public static class IEnumerableExtensions
    {

       
            private static readonly MethodInfo OrderByMethod =
                typeof(Queryable).GetMethods()
                    .Where(method => method.Name == "OrderBy")
                    .Where(method => method.GetParameters().Length == 2)
                    .Single();

            public static IQueryable<TSource> OrderByProperty<TSource>
                (this IQueryable<TSource> source, string propertyName)
            {
                //http://stackoverflow.com/questions/2841585/create-linq-to-entities-orderby-expression-on-the-fly
                ParameterExpression parameter = Expression.Parameter(typeof(TSource), "posting");
                Expression orderByProperty = Expression.Property(parameter, propertyName);

                LambdaExpression lambda = Expression.Lambda(orderByProperty, new[] { parameter });
                Console.WriteLine(lambda);
                MethodInfo genericMethod = OrderByMethod.MakeGenericMethod
                    (new[] { typeof(TSource), orderByProperty.Type });
                object ret = genericMethod.Invoke(null, new object[] { source, lambda });
                return (IQueryable<TSource>)ret;
            }
       
        /// <summary>
        /// The to string.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <param name="splitBy">
        /// The split by.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string ToString<T>(this IList<T> list, string splitBy)
        {
            return string.Join(splitBy, list);
        }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <param name="splitBy">
        /// The split by.
        /// </param>
        /// <param name="limitLength">
        /// The limit length.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string ToString<T>(this IList<T> list, string splitBy, int limitLength)
        {
            return string.Join(splitBy, list).Left(limitLength);
        }

        /// <summary>
        /// Ins the sets of.
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <param name="source">
        /// The source.
        /// </param>
        /// <param name="max">
        /// The maximum.
        /// </param>
        /// <returns>
        /// The <see cref="IEnumerable"/>.
        /// </returns>
        public static IEnumerable<List<T>> InSetsOf<T>(this IEnumerable<T> source, int max)
        {
            // http://stackoverflow.com/questions/3773403/linq-partition-list-into-lists-of-8-members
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

        // http://stackoverflow.com/questions/1340128/overriding-tostring-of-listmyclass
        // // if you've already overridden ToString in your MyClass object...
        // Console.WriteLine(list.ToDelimitedString());
        //// if you don't have a custom ToString method in your MyClass object...
        // Console.WriteLine(list.ToDelimitedString(x => x.Property1 + "-" + x.Property2));
        //// ...

        /// <summary>
        /// The to delimited string.
        /// </summary>
        /// <param name="source">
        /// The source.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string ToDelimitedString<T>(this IEnumerable<T> source)
        {
            return source.ToDelimitedString(x => x.ToString(), CultureInfo.CurrentCulture.TextInfo.ListSeparator);
        }

        /// <summary>
        /// The to delimited string.
        /// </summary>
        /// <param name="source">
        /// The source.
        /// </param>
        /// <param name="converter">
        /// The converter.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string ToDelimitedString<T>(this IEnumerable<T> source, Func<T, string> converter)
        {
            return source.ToDelimitedString(converter, CultureInfo.CurrentCulture.TextInfo.ListSeparator);
        }

        /// <summary>
        /// The to delimited string.
        /// </summary>
        /// <param name="source">
        /// The source.
        /// </param>
        /// <param name="separator">
        /// The separator.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string ToDelimitedString<T>(this IEnumerable<T> source, string separator)
        {
            return source.ToDelimitedString(x => x.ToString(), separator);
        }

        /// <summary>
        /// The to delimited string.
        /// </summary>
        /// <param name="source">
        /// The source.
        /// </param>
        /// <param name="converter">
        /// The converter.
        /// </param>
        /// <param name="separator">
        /// The separator.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string ToDelimitedString<T>(
            this IEnumerable<T> source, 
            Func<T, string> converter, 
            string separator)
        {
            return string.Join(separator, source.Select(converter).ToArray());
        }
    }
}