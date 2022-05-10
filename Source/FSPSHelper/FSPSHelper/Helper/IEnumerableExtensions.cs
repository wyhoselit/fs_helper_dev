using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FSPSHelper.Helper
{
    public static class IEnumerableExtensions
    {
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
                                    thisValue += dataDic[p.Trim()] + ".";
                                }
                            }
                            thisValue = thisValue?.ToString().Trim('.');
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
                                    thisValue += dataDic[p.Trim()] + ".";
                                }
                            }
                        }
                        array[itemCounter, pCount] = thisValue.ToString().Trim('.');
                        pCount++;
                    }

                    itemCounter++;
                });
            return array;
        }
    }
}
