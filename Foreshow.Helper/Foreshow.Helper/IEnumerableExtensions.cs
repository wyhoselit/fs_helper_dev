// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IEnumerableExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Enumerable Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;
using log4net;

namespace Foreshow.Helper
{

    #region

    #endregion

    /// <summary>
    ///     Enumerable Extensions
    /// </summary>
    public static class IEnumerableExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly MethodInfo OrderByMethod =
            typeof (Queryable).GetMethods()
                .Where(method => method.Name == "OrderBy")
                .Where(method => method.GetParameters().Length == 2)
                .Single();

        // http://stackoverflow.com/questions/3471899/how-to-convert-linq-results-to-hashset-or-hashedset
        public static HashSet<T> ToHashSet<T>(this IEnumerable<T> source)
        {
            return new HashSet<T>(source);
        }

        /// <summary>
        ///     IEnumerable
        ///     <MyNode>
        ///         tree = ....
        ///         var res = tree.Flatten(node => node.Elements);
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <param name="getChildren"></param>
        /// <returns></returns>
        public static IEnumerable<T> Flatten<T>(
            this IEnumerable<T> items,
            Func<T, IEnumerable<T>> getChildren)
        {
            //http://stackoverflow.com/questions/11830174/how-to-flatten-tree-via-linq
            var stack = new Stack<T>();
            foreach (var item in items)
                stack.Push(item);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                yield return current;

                var children = getChildren(current);
                if (children == null) continue;

                foreach (var child in children)
                    stack.Push(child);
            }
        }

        public static IEnumerable<T> Expand<T>(
            this IEnumerable<T> source, Func<T, IEnumerable<T>> elementSelector)
        {
            var stack = new Stack<IEnumerator<T>>();
            var e = source.GetEnumerator();
            try
            {
                while (true)
                {
                    while (e.MoveNext())
                    {
                        var item = e.Current;
                        yield return item;
                        var elements = elementSelector(item);
                        if (elements == null) continue;
                        stack.Push(e);
                        e = elements.GetEnumerator();
                    }
                    if (stack.Count == 0) break;
                    e.Dispose();
                    e = stack.Pop();
                }
            }
            finally
            {
                e.Dispose();
                while (stack.Count != 0) stack.Pop().Dispose();
            }
        }

        public static IEnumerable<Tuple<T, int>> FlattenWithLevel<T>(
            this IEnumerable<T> items,
            Func<T, IEnumerable<T>> getChilds)
        {
            var stack = new Stack<Tuple<T, int>>();
            foreach (var item in items)
                stack.Push(new Tuple<T, int>(item, 1));

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                yield return current;
                foreach (var child in getChilds(current.Item1))
                    stack.Push(new Tuple<T, int>(child, current.Item2 + 1));
            }
        }

        public static List<T> ApplySort<T>(this IEnumerable<T> source, string sort, string splitBy = ",")
        {
            return new List<T>(source.AsQueryable().ApplySort(sort, splitBy));
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="sort"></param>
        /// <param name="splitBy"></param>
        /// <returns></returns>
        public static IQueryable<T> ApplySort<T>(this IQueryable<T> source, string sort, string splitBy = ",")
        {
            //http://buffered.io/posts/net-fu-signing-an-unsigned-assembly-without-delay-signing/
            try
            {
                if (source == null)
                {
                    return source;
                }

                if (sort == null)
                {
                    return source;
                }

                // split the sort string
                var lstSort = sort.Split(splitBy);

                // run through the sorting options and apply them - in reverse
                // order, otherwise results will come out sorted by the last 
                // item in the string first!

                var result = source;
                foreach (var s in lstSort.Reverse())
                {
                    try
                    {
                        result = s.StartsWith("-") ? result.OrderBy(s.Remove(0, 1) + " descending") : result.OrderBy(s);
                    }
                    catch (Exception exp)
                    {
                        Logger.Error("Sort Error for " + s, exp);
                    }
                }
                return result;
            }
            catch (Exception exp)
            {
                Logger.Error($"ApplySort Error: {sort}", exp);
                return source;
            }
        }

        /// <summary>
        ///     To2DArray(x => x.Id, x => x.Name, x=> x.Age)
        ///     http://www.itdevspace.com/2013/05/c-convert-list-ienumerable-to-2d-multi.html
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lines"></param>
        /// <param name="lambdas"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        /// <summary>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="lstOfFields"></param>
        /// <returns></returns>
        public static List<object> DataShapedObject<T>(this IEnumerable<T> source, params string[] lstOfFields)
        {
            if (source == null)
            {
                return new List<object>();
            }
            var listToReturn = new List<object>();

            var enumerable = source as List<T> ?? source.ToList();
            var typeProperty = typeof (T).GetProperties().Select(s => s.Name).ToArray();
            if (lstOfFields.IsNull() || !lstOfFields.Any())
            {
                lstOfFields = typeProperty.OrderBy(s => s).ToArray();
            }
            enumerable.ForEach(item => { listToReturn.Add(item.CreateDataShapedObject(lstOfFields)); });
            return listToReturn;
        }

        /// <summary>
        ///     Ins the sets of.
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <param name="source">
        ///     The source.
        /// </param>
        /// <param name="max">
        ///     The maximum.
        /// </param>
        /// <returns>
        ///     The <see cref="IEnumerable" />.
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

        /// <summary>
        ///     var items = new[] { new MyObj { MyProperty = "ABC123" },
        ///     new MyObj { MyProperty = "123ABC" },
        ///     new MyObj { MyProperty = "123ABC456" },
        ///     };
        ///     var matches = items.MatchesWildcard(item => item.MyProperty, "???ABC");
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sequence"></param>
        /// <param name="expression"></param>
        /// <param name="pattern"></param>
        /// <returns></returns>
        public static IEnumerable<T> MatchesWildcard<T>(
            this IEnumerable<T> sequence,
            Func<T, string> expression,
            string pattern)
        {
            var regEx = WildcardToRegex(pattern);

            return sequence.Where(item => Regex.IsMatch(expression(item), regEx));
        }

        public static IQueryable<TSource> OrderByProperty<TSource>(this IQueryable<TSource> source, string propertyName)
        {
            //http://stackoverflow.com/questions/2841585/create-linq-to-entities-orderby-expression-on-the-fly
            var parameter = Expression.Parameter(typeof (TSource), "posting");
            Expression orderByProperty = Expression.Property(parameter, propertyName);

            var lambda = Expression.Lambda(orderByProperty, parameter);
            Logger.Debug("lambda: ".Add(lambda));
            var genericMethod = OrderByMethod.MakeGenericMethod(typeof (TSource), orderByProperty.Type);
            var ret = genericMethod.Invoke(null, new object[] {source, lambda});
            return (IQueryable<TSource>) ret;
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        public static object[,] To2DArray<T>(this IEnumerable<T> source, params string[] fields)
        {
            if (source == null)
            {
                return new object[0, 0];
                //throw new ArgumentNullException("source");
            }

            var enumerable = source as List<T> ?? source.ToList();
            var typeProperty = enumerable[0].ParseObjectProperties().Select(s => s.Key).ToArray();
            if (fields.IsNull() || !fields.Any())
            {
                fields = typeProperty.OrderBy(s => s).ToArray();
            }
            var array = new object[enumerable.Count(), fields.Count()*2];
            var itemCounter = 0;
            enumerable.ForEach(
                item =>
                {
                    var pCount = 0;
                    var dataDic = item.ParseObjectProperties();

                    foreach (var property in fields)
                    {
                        array[itemCounter, pCount] = $"{pCount + 2}:{property}";
                        pCount++;
                        object thisValue = null;
                        if (dataDic.ContainsKey(property.Trim()))
                        {
                            thisValue = dataDic[property.Trim()];
                        }
                        else
                        {
                            foreach (var p in property.SplitMultiChar("+ "))
                            {
                                if (dataDic.ContainsKey(p.Trim()))
                                {
                                    thisValue += dataDic[p.Trim()] + "|";
                                }
                            }
                            thisValue = thisValue?.ToString().Trim('|');
                        }
                        //if (property.Match("+"))
                        //{
                        //}
                        //else
                        //{
                        //    thisValue = dataDic.ContainsKey(property) ? dataDic[property] : string.Empty;
                        //}

                        array[itemCounter, pCount] = thisValue;
                        pCount++;
                    }

                    itemCounter++;
                });

            return array;
        }

        /// <summary>
        ///     http://stackoverflow.com/questions/25633527/transpose-a-listt-using-c-sharp
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static T[,] To2DArray<T>(this List<List<T>> source)
        {
            //http://stackoverflow.com/questions/678178/how-can-i-convert-a-list-to-a-multi-dimensional-array
            //http://stackoverflow.com/questions/9774901/how-to-convert-list-of-arrays-into-a-multidimensional-array

            if (source == null)
            {
                return new T[0, 0];
            }

            var max = source.Select(l => l).Max(l => l.Count());

            var result = new T[source.Count, max];

            for (var i = 0; i < source.Count; i++)
            {
                for (var j = 0; j < source[i].Count(); j++)
                {
                    result[i, j] = source[i][j]; //(source[i][j]).IsNull() ? string.Empty.Convert<T>() : 
                }
            }

            return result;
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        public static string[,] To2DArrayString<T>(this IEnumerable<T> source, params string[] fields)
        {
            if (source == null)
            {
                return new string[0, 0];
            }

            var enumerable = source as List<T> ?? source.ToList();

            //var typeProperty = typeof(T).GetAllPropertInfo().Select(s => s.Name).ToArray();
            var typeProperty = enumerable[0].ParseObjectProperties().Select(s => s.Key).ToArray();

            if (fields.IsNull() || !fields.Any())
            {
                fields = typeProperty.OrderBy(s => s).ToArray();
            }
            var array = new string[enumerable.Count(), fields.Count()*2];
            var itemCounter = 0;

            enumerable.ForEach(
                item =>
                {
                    var pCount = 0;
                    var dataDic = item.ParseObjectProperties();

                    foreach (var property in fields)
                    {
                        array[itemCounter, pCount] = $"{pCount + 2}:{property}";
                        pCount++;

                        var thisValue = string.Empty;
                        if (dataDic.ContainsKey(property))
                        {
                            thisValue = dataDic[property];
                        }
                        else
                        {
                            foreach (var p in property.SplitMultiChar("+ "))
                            {
                                if (dataDic.ContainsKey(p.Trim()))
                                {
                                    thisValue += dataDic[p.Trim()] + "|";
                                }
                            }
                        }
                        array[itemCounter, pCount] = thisValue.ToString().Trim('|');
                        pCount++;
                    }

                    itemCounter++;
                });
            return array;
        }

        // public static IEnumerable<IEnumerable<T>> Transpose<T>(this IEnumerable<IEnumerable<T>> source)
        // {
        // //http://www.tek-tips.com/viewthread.cfm?qid=1676010
        // //http://sasa.svn.sourceforge.net/viewvc/sasa/trunk/Sasa/Linq/Enumerable.cs?view=markup
        //     return from row in source
        //            from col in row.Select((x, i) => new KeyValuePair<int, T>(i, x))
        //            group col.Value by col.Key into c
        //            select c as IEnumerable<T>;
        // }

        // //public static void ForEach<T>(this IEnumerable enumeration, Action action)
        // //{
        // //    foreach (T item in enumeration)
        // //    {
        // //        action(item);
        // //    }
        // //}
        // private static readonly MethodInfo GetValueMethod =
        //(from m in typeof(PropertyInfo).GetMethods()
        // where m.Name == "GetValue" && !m.IsAbstract
        // select m).First();

        // private static readonly ConstantExpression NullObjectArrayExpression =
        //     Expression.Constant(null, typeof(object[]));

        // public static IEnumerable Transpose<T>(this IEnumerable<T> source)
        // {
        //     if (source == null)
        //     {
        //         throw new ArgumentNullException("source");
        //     }

        //     return TransposeCore(source);
        // }

        // private static Delegate CreateSelectorFunc<T>(IEnumerable<T> source)
        // {
        //     T[] list = source.ToArray();
        //     DynamicProperty[] dynamicProperties =
        //         list.Select(i => new DynamicProperty(i.ToString(), typeof(object))).ToArray();

        //     Type transposedType = ClassFactory.Instance.GetDynamicClass(dynamicProperties);

        //     ParameterExpression propParam = Expression.Parameter(typeof(PropertyInfo), "prop");

        //     var bindings = new MemberBinding[list.Length];
        //     for (int i = 0; i < list.Length; i++)
        //     {
        //         //bug "Incorrect number of arguments supplied for call to method 'System.Object GetValue(System.Object) /// with null value
        //         try
        //         {
        //             MethodCallExpression getter =
        //             Expression.Call(
        //                 propParam,
        //                 GetValueMethod,
        //                 Expression.Constant(list[i]),
        //                 NullObjectArrayExpression
        //                 );

        //             bindings[i] = Expression.Bind(transposedType.GetProperty(dynamicProperties[i].Name), getter);
        //         }
        //         catch
        //         {
        //             //bindings[i] = Expression.Bind(transposedType.GetProperty(dynamicProperties[i].Name),); ;
        //         }
        //     }

        //     LambdaExpression selector =
        //         Expression.Lambda(
        //             Expression.MemberInit(
        //                 Expression.New(transposedType),
        //                 bindings),
        //             propParam);

        //     return selector.Compile();
        // }

        // private static IEnumerable TransposeCore<T>(IEnumerable<T> source)
        // {
        //     List<PropertyInfo> properties = typeof(T).GetProperties().ToList();
        //     Delegate selector = CreateSelectorFunc(source);

        //     foreach (PropertyInfo property in properties)
        //     {
        //         yield return selector.DynamicInvoke(property);
        //     }
        // }
        /// <summary>
        ///     The to delimited string.
        /// </summary>
        /// <param name="source">
        ///     The source.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToDelimitedString<T>(this IEnumerable<T> source)
        {
            return source.ToDelimitedString(x => x.ToString(), CultureInfo.CurrentCulture.TextInfo.ListSeparator);
        }

        // http://stackoverflow.com/questions/1340128/overriding-tostring-of-listmyclass
        // // if you've already overridden ToString in your MyClass object...
        // Console.WriteLine(list.ToDelimitedString());
        //// if you don't have a custom ToString method in your MyClass object...
        // Console.WriteLine(list.ToDelimitedString(x => x.Property1 + "-" + x.Property2));
        //// ...
        /// <summary>
        ///     The to delimited string.
        /// </summary>
        /// <param name="source">
        ///     The source.
        /// </param>
        /// <param name="converter">
        ///     The converter.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToDelimitedString<T>(this IEnumerable<T> source, Func<T, string> converter)
        {
            return source.ToDelimitedString(converter, CultureInfo.CurrentCulture.TextInfo.ListSeparator);
        }

        /// <summary>
        ///     The to delimited string.
        /// </summary>
        /// <param name="source">
        ///     The source.
        /// </param>
        /// <param name="separator">
        ///     The separator.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToDelimitedString<T>(this IEnumerable<T> source, string separator)
        {
            return source.ToDelimitedString(x => x.ToString(), separator);
        }

        /// <summary>
        ///     The to delimited string.
        /// </summary>
        /// <param name="source">
        ///     The source.
        /// </param>
        /// <param name="converter">
        ///     The converter.
        /// </param>
        /// <param name="separator">
        ///     The separator.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToDelimitedString<T>(
            this IEnumerable<T> source,
            Func<T, string> converter,
            string separator)
        {
            return string.Join(separator, source.Select(converter).ToArray());
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <param name="list">
        ///     The list.
        /// </param>
        /// <param name="splitBy">
        ///     The split by.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToString<T>(this IList<T> list, string splitBy)
        {
            return string.Join(splitBy, list);
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <param name="list">
        ///     The list.
        /// </param>
        /// <param name="splitBy">
        ///     The split by.
        /// </param>
        /// <param name="limitLength">
        ///     The limit length.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToString<T>(this IList<T> list, string splitBy, int limitLength)
        {
            return string.Join(splitBy, list).Left(limitLength);
        }

        public static string WildcardToRegex(string pattern)
        {
            //http://stackoverflow.com/questions/3102250/linq-search-using-wildcards-character-like
            return "^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$";
        }
    }
}