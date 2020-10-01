using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Z.Expressions;

namespace FSPSHelper.Helper
{
    public static class StringExtensions
    {
        public static double Formula(this string formula, double val)
        {
            //20 10 01
            var values = new Dictionary<string, object>
            {
                {"v", val},
                {"val", val},
                {"value", val}
            };

            var result = Formula(formula, values);
            if (result != double.NaN) return result;

            return val;
        }


        public static double Formula(this string formula, Dictionary<string, object> values)
        {
            //20 10 01
            try
            {
                //https://dotnetfiddle.net/COq6FC/
                return Eval.Execute<double>(formula, values);
                //Logger.Debug(formula +":"+ p.Value + ":" + thisformula+"="+val);
            }
            catch (Exception)
            {
                //Console.WriteLine(e);
                return double.NaN;
            }
        }

        public static double Formula(this string formula, params object[] values)
        {
            //20 10 01
            try
            {
                return Eval.Execute<double>(formula, values);
                //Logger.Debug(formula +":"+ p.Value + ":" + thisformula+"="+val);
            }
            catch (Exception)
            {
                //Console.WriteLine(e);
                return double.NaN;
            }
        }


        public static void AddRange<T, S>(this Dictionary<T, S> source, Dictionary<T, S> collection)
        {
            //20 09 29
            //http://stackoverflow.com/questions/3982448/adding-a-dictionary-to-another
            if (collection == null)
            {
                return;
                throw new ArgumentNullException("Collection is null");
            }

            foreach (var item in collection)
            {
                if (!source.ContainsKey(item.Key))
                {
                    source.Add(item.Key, item.Value);
                }
            }
        }


        public static string[] SplitMultiChar(this string str, string splitList)
        {
            //20 09 29
            return str.IsNull() ? string.Empty.Split() : str.Split(splitList.ToCharArray(), StringSplitOptions.None);
        }

        public static MatchCollection RegMatchs(
            this string value,
            string pattern,
            RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
            //20 09 29
            if (value == null)
            {
                value = string.Empty;
            }

            var regex = new Regex(pattern, regOptions);
            return regex.Matches(value);
        }

        public static string Add(this string str, params object[] args)
        {
            //20 09 29
            if (str == null)
            {
                str = string.Empty;
            }

            var sb = new StringBuilder(str);

            // if(!str.IsEmpty())
            // sb.AppendLine(str);
            foreach (var add in args)
            {
                if (!add.ToString().Trim().IsEmpty())
                {
                    sb.AppendLine(add.ToString());
                }
            }

            return sb.ToString();
        }


        public static string JoinFormat<T>(this IEnumerable<T> list, string separator, string formatString)
        {
            //20 09 28
            // http://stackoverflow.com/questions/10347455/string-format-with-string-join
            formatString = string.IsNullOrWhiteSpace(formatString) ? "{0}" : formatString;
            return string.Join(separator, list.Select(item => string.Format(formatString, item)));
        }

        public static string[] Split(this string str, string splitter)
        {
            //20 09 25
            // http://stackoverflow.com/questions/2245442/c-sharp-split-a-string-by-another-string
            return str.IsNull() ? string.Empty.Split() : str.Split(new[] {splitter}, StringSplitOptions.None);
        }

        public static string AddString(this string str, params object[] args)
        {
            //20 09 25
            var sb = new StringBuilder();
            sb.Append(str);
            foreach (var add in args)
            {
                sb.Append(add);
            }

            return sb.ToString();
        }


        public static string ToDisplayNumber(
            this object value,
            string type = "b/s",
            double rateBy = 1024,
            int round = 2,
            string format = "#")
        {
            //20 09 25
            try
            {
                if (value.IsNull())
                {
                    return string.Empty;
                }

                // http://stackoverflow.com/questions/3738232/displaying-bandwidth-speed-in-a-user-friendly-format
                var ordinals = new[] {string.Empty, "K", "M", "G", "T", "P", "E"};
                double rate;
                var parsed = double.TryParse(value.ToString(), out rate);
                if (parsed)
                {
                    if (rateBy == 1)
                    {
                        return "{0}{1}".FormatString(
                            Math.Round(rate, round, MidpointRounding.AwayFromZero).ToString(format),
                            type);
                    }

                    var ordinal = 0;
                    while (rate > rateBy)
                    {
                        rate /= rateBy;
                        ordinal++;
                    }

                    return "{0}{1}{2}".FormatString(
                        Math.Round(rate, round, MidpointRounding.AwayFromZero).ToString(format),
                        ordinals[ordinal],
                        type);
                }

                return "{0}{1}".FormatString(value.ToString(), type);
            }
            catch (Exception)
            {
                return value.ToString();
            }
        }

        public static string FormatString(this string format, params object[] args)
        {
            // 20 09 25
            try
            {
                return string.Format(format, args);
            }
            catch (Exception)
            {
                return format;
            }
        }

        public static string RegReplace(
            this string value,
            string pattern,
            string replacement,
            RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
            //
            if (value == null)
            {
                value = string.Empty;
            }

            try
            {
                return Regex.Replace(value, pattern, replacement, regOptions);
            }
            catch (Exception)
            {
                return value;
            }
        }

        public static bool Match(this string value, string pattern, RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
            if (value == null)
            {
                value = string.Empty;
            }

            var regex = new Regex(pattern, regOptions);
            return regex.IsMatch(value);
        }

        public static List<string> SplitQuote(this string input, string splitby = " ")
        {
            //tring input = "one \"two two\" three \"four four\" five six";
            var replace = new[] {'"', '\''};
            var parts =
                Regex.Matches(input, @"[\""'].+?[\""']|[^" + splitby + "]+")
                    .Cast<Match>()
                    .Select(m => m.Value.Trim(replace))
                    .ToList();

            //var parts =
            //    Regex.Matches(input, @"[\""].+?[\""]|[^ ]+")
            //        .Cast<Match>()
            //        .Select(m => m.Value.TrimStart('"').TrimEnd('"'))
            //        .ToList();
            return parts;
        }

        public static bool StringFilter(this string value, string filter, string splitBy = "",
            bool matchExactly = false)
        {
            try
            {
                //if(value.IsEmpty()) return true;
                if (filter.IsNull() || !filter.Any())
                {
                    return true;
                }
                //var escapeFilter = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                //escapeFilter["["] = ".";
                //escapeFilter[Regex.Escape("[")] = ".";
                //escapeFilter["]"] = ".";
                //escapeFilter[Regex.Escape(@"\")] = ".";
                //filter = filter.MultipleReplace(escapeFilter);

                if (splitBy.Equals(string.Empty))
                {
                    try
                    {
                        if (matchExactly) filter = $"^{filter}$";
                        return filter.StartsWith("!") ? !value.Match(filter) : value.Match(filter);
                    }
                    catch (Exception exp)
                    {
                        filter = Regex.Escape(filter);
                        if (matchExactly) filter = $"^{filter}$";
                        return filter.StartsWith("!") ? !value.Match(filter) : value.Match(filter);
                    }
                }

                var trueFilter = filter.Trim().SplitQuote(splitBy).Where(s => !s.StartsWith("!")).ToList();
                var notFilter =
                    filter.Trim().SplitQuote(splitBy).Where(s => s.StartsWith("!")).Select(s => s.TrimStart('!'))
                        .ToList();
                if (notFilter.Any() && trueFilter.Any())
                {
                    if (matchExactly)
                    {
                        if (!trueFilter.Any(f => value.Match($"^{f}$")))
                        {
                            return false;
                        }

                        return !notFilter.Any(f => value.Match($"^{f}$"));
                    }

                    if (!trueFilter.Any(f => value.Match(f)))
                    {
                        return false;
                    }

                    return !notFilter.Any(f => value.Match(f));
                }

                if (trueFilter.Any())
                {
                    return matchExactly
                        ? trueFilter.Any(f => value.Match($"^{f}$"))
                        : trueFilter.Any(f => value.Match(f));
                }

                if (notFilter.Any())
                {
                    return matchExactly
                        ? !notFilter.Any(f => value.Match($"^{f}$"))
                        : !notFilter.Any(f => value.Match(f));
                }
            }
            catch (Exception)
            {
            }

            return false;
        }

        public static bool IsNotEmpty(this string s)
        {
            return !IsEmpty(s);
        }

        public static bool IsEmpty(this string s)
        {
            if (s.IsNull())
            {
                return true;
            }

            return string.IsNullOrEmpty(s.Trim());
        }

        public static string ToCamelCase(this string str)
        {
            if (!string.IsNullOrEmpty(str) && str.Length > 1)
            {
                return char.ToLowerInvariant(str[0]) + str.Substring(1);
            }

            return str;
        }
    }
}