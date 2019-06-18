// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StringExtensions.cs" company="">
//
// </copyright>
// <summary>
//   String Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Foreshow.Helper.Model;
using log4net;
using Microsoft.Win32;

namespace Foreshow.Helper
{

    #region

    #endregion

    /// <summary>
    ///     String Extensions
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public static string IsoToUtf8(this string data)
        {
            return EncodeConvert(data,Encoding.GetEncoding("ISO-8859-1"),Encoding.UTF8); 
        }

        public static string EncodeConvert(this string data, Encoding fromEncoding , Encoding toEncoding = null)
        {
            if(toEncoding == null) toEncoding = Encoding.UTF8;

            var fromBytes = fromEncoding.GetBytes(data);
            var toBytes = Encoding.Convert(fromEncoding, toEncoding, fromBytes);
            return toEncoding.GetString(toBytes);
        }
        public static string StringToBinary(this string data)
        {
            StringBuilder sb = new StringBuilder();

            foreach (char c in data.ToCharArray())
            {
                sb.Append(System.Convert.ToString(c, 2).PadLeft(8, '0'));
            }
            return sb.ToString();
        }
        public static string EncodeBinaryToUtf8(this string data)
        {
            return data.StringToBinary().BinaryToUtf8();
        }
        public static string BinaryToUtf8(this string data)
        {
            List<Byte> byteList = new List<Byte>();
            try
            {

                for (int i = 0; i < data.Length; i += 8)
                {
                    byteList.Add(System.Convert.ToByte(data.Substring(i, 8), 2));
                }
            }
            catch (Exception exp)
            {
                
                Logger.Error($"BinaryToUtf8: {data} Error",exp);
            }
            return Encoding.UTF8.GetString(byteList.ToArray());
        }
        public static string BinaryToASCII(this string data)
        {
            List<Byte> byteList = new List<Byte>();

            for (int i = 0; i < data.Length; i += 4)
            {
                byteList.Add(System.Convert.ToByte(data.Substring(i, 4), 2));
            }
            return Encoding.ASCII.GetString(byteList.ToArray());
        }
        public static bool FastCompare(this string val, string compareTo, bool caseSensitive = false)
        {
            if (val.IsNull() && compareTo.IsNull()) return true;
            if (val.IsNull() || compareTo.IsNull()) return false;

            //http://cc.davelozinski.com/c-sharp/fastest-way-to-compare-strings
            //http://cc.davelozinski.com/c-sharp/fastest-collection-for-string-lookups
            //This method performs a case-sensitive comparison using ordinal sort rules.For more information about word, string, and ordinal sorts, see System.Globalization.CompareOptions.To perform a case-insensitive comparison using ordinal sort rules, call the Compare(String, String, StringComparison) method with the comparisonType argument set to StringComparison.OrdinalIgnoreCase.
            if (caseSensitive)
                return string.CompareOrdinal(val, compareTo) == 0;
            return string.Equals(val, compareTo, StringComparison.OrdinalIgnoreCase);
        }

        public static string UrlUnescape(this string val)
        {
            if (val == null) return null;
            try
            {
                return Uri.UnescapeDataString(val);
            }
            catch (Exception exp)
            {
                Logger.Debug("UnescapeDataString Error:", exp);
                return val;
            }
        }

        /// <summary>
        ///     Adds the specified string.
        /// </summary>
        /// <param name="str">
        ///     The string.
        /// </param>
        /// <param name="args">
        ///     The arguments.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Add(this string str, params object[] args)
        {
            if(str == null)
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

        public static void AddRange<T, S>(this Dictionary<T, S> source, Dictionary<T, S> collection)
        {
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

        /// <summary>
        ///     The add spaces to sentence.
        /// </summary>
        /// <param name="text">
        ///     The text.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string AddSpacesToSentence(this string text)
        {
            // http://stackoverflow.com/questions/272633/add-spaces-before-capital-letters
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var newText = new StringBuilder(text.Length*2);
            newText.Append(text[0]);
            for (var i = 1; i < text.Length; i++)
            {
                if (char.IsUpper(text[i]) && text[i - 1] != ' ')
                {
                    newText.Append(' ');
                }

                newText.Append(text[i]);
            }

            return newText.ToString();
        }

        /// <summary>
        ///     The add spaces tosentence linq.
        /// </summary>
        /// <param name="text">
        ///     The text.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string AddSpacesTosentenceLinq(this string text)
        {
            return string.Concat(text.Select(x => char.IsUpper(x) ? " " + x : x.ToString())).TrimStart(' ');
        }

        /// <summary>
        ///     The add spaces to sentence reg.
        /// </summary>
        /// <param name="text">
        ///     The text.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string AddSpacesToSentenceReg(this string text)
        {
            return Regex.Replace(text, @"((?<=\p{Ll})\p{Lu})|((?!\A)\p{Lu}(?>\p{Ll}))", " $0");
        }

        /// <summary>
        ///     Adds the string.
        /// </summary>
        /// <param name="str">
        ///     The string.
        /// </param>
        /// <param name="args">
        ///     The arguments.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string AddString(this string str, params object[] args)
        {
            var sb = new StringBuilder();
            sb.Append(str);
            foreach (var add in args)
            {
                sb.Append(add);
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Changes the new line.
        /// </summary>
        /// <param name="s">
        ///     The s.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ChangeNewLine(this string s)
        {
            return Regex.Replace(s, @"\n", Environment.NewLine);
        }

        /// <summary>
        ///     Determines whether [contains] [the specified target].
        /// </summary>
        /// <param name="target">
        ///     The target.
        /// </param>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="comparison">
        ///     The comparison.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public static bool Contains(this string target, string value, StringComparison comparison)
        {
            // http://stackoverflow.com/questions/3107765/how-to-ignore-the-case-sensitivity-in-liststring
            return target.IndexOf(value, comparison) >= 0;
        }

        /// <summary>
        ///     Converts the specified input.
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <param name="input">
        ///     The input.
        /// </param>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        public static T Convert<T>(this string input)
        {
            // http://stackoverflow.com/questions/2961656/generic-tryparse
            var converter = TypeDescriptor.GetConverter(typeof (T));
            if (converter.IsNotNull() && !input.IsEmpty())
            {
                // Cast ConvertFromString(string text) : object to (T)
                return (T) converter.ConvertFromString(input);
            }

            return default(T);
        }

        /// <summary>
        ///     Converts the whitespaces to single spaces.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ConvertWhitespacesToSingleSpaces(this string value)
        {
            return Regex.Replace(value, @"\s+", " ");
        }

        /// <summary>
        ///     Ends the with.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="values">
        ///     The values.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public static bool EndWith(this string value, IEnumerable<string> values)
        {
            // http://stackoverflow.com/questions/1641499/how-can-i-use-linq-to-to-determine-if-this-string-endswith-a-value-from-a-colle
            // , StringComparison.OrdinalIgnoreCase
            return values.Any(value.EndsWith);
        }

        /// <summary>
        ///     Extensions the specified value.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Extension(this string value)
        {
            var extension = Path.GetExtension(value);
            return extension != null ? extension : string.Empty;
        }

        /// <summary>
        ///     Formats the specified format.
        /// </summary>
        /// <param name="format">
        ///     The format.
        /// </param>
        /// <param name="provider">
        ///     The provider.
        /// </param>
        /// <param name="args">
        ///     The arguments.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Format(this string format, IFormatProvider provider, params object[] args)
        {
            return string.Format(provider, format, args);
        }

        /// <summary>
        ///     Formats the current.
        /// </summary>
        /// <param name="format">
        ///     The format.
        /// </param>
        /// <param name="args">
        ///     The arguments.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string FormatCurrent(this string format, params object[] args)
        {
            return string.Format(CultureInfo.CurrentCulture, format, args);
        }

        /// <summary>
        ///     Formats the invariant.
        /// </summary>
        /// <param name="format">
        ///     The format.
        /// </param>
        /// <param name="args">
        ///     The arguments.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string FormatInvariant(this string format, params object[] args)
        {
            return string.Format(CultureInfo.InvariantCulture, format, args);
        }

        /// <summary>
        ///     Formats the string.
        /// </summary>
        /// <param name="format">
        ///     The format.
        /// </param>
        /// <param name="args">
        ///     The arguments.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string FormatString(this string format, params object[] args)
        {
            try
            {
                return string.Format(format, args);
            }
            catch (Exception)
            {
                return format;
            }
        }

        /// <summary>
        ///     Gets the bytes.
        /// </summary>
        /// <param name="str">
        ///     The string.
        /// </param>
        /// <returns>
        ///     The <see cref="byte[]" />.
        /// </returns>
        public static byte[] GetBytes(this string str)
        {
            // http://stackoverflow.com/questions/472906/converting-a-string-to-byte-array-without-using-an-encoding-byte-by-byte
            var bytes = new byte[str.Length*sizeof (char)];
            Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);
            return bytes;
        }

        /// <summary>
        ///     Gets the name of the file.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="splitWith">
        ///     The split with.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetFileName(this string value, string splitWith = @"\")
        {
            if (value.IsEmpty())
            {
                return string.Empty;
            }
            // http://msdn.microsoft.com/en-us/library/system.io.path.getfilename.aspx
            return Path.GetFileName(value.Replace(splitWith, @"/"));
        }

        /// <summary>
        ///     The get file name without extension.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="splitWith">
        ///     The split with.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetFileNameWithoutExtension(this string value, string splitWith = @"\")
        {
            if (value.IsEmpty())
            {
                return string.Empty;
            }
            // http://msdn.microsoft.com/en-us/library/system.io.path.getfilename.aspx
            return Path.GetFileNameWithoutExtension(value.Replace(splitWith, @"/"));
        }

        /// <summary>
        ///     Gets the folder.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetFolder(this string value)
        {
            if (value.IsEmpty())
            {
                return string.Empty;
            }
            // http://msdn.microsoft.com/en-us/library/system.io.path.getdirectoryname(v=vs.110).aspx
            return Path.GetDirectoryName(value);
        }

        /// <summary>
        ///     The get mime mapping.
        /// </summary>
        /// <param name="fileName">
        ///     The file name.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetMimeMapping(this string fileName)
        {
            var mimeType = MimeMapping.GetMimeMapping(fileName);
            return mimeType;
        }

        /// <summary>
        ///     Gets the string.
        /// </summary>
        /// <param name="bytes">
        ///     The bytes.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetString(this byte[] bytes)
        {
            var chars = new char[bytes.Length/sizeof (char)];
            Buffer.BlockCopy(bytes, 0, chars, 0, bytes.Length);
            return new string(chars);
        }

        public static string GetUniqueKey(this int maxSize)
        {
            var chars = new char[62];
            chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
            var data = new byte[1];
            using (var crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetNonZeroBytes(data);
                data = new byte[maxSize];
                crypto.GetNonZeroBytes(data);
            }
            var result = new StringBuilder(maxSize);
            foreach (var b in data)
            {
                result.Append(chars[b%(chars.Length)]);
            }
            return result.ToString();
        }

        public static string GetUniqueUpperKey(this int maxSize)
        {
            var chars = new char[36];
            chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
            var data = new byte[1];
            using (var crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetNonZeroBytes(data);
                data = new byte[maxSize];
                crypto.GetNonZeroBytes(data);
            }
            var result = new StringBuilder(maxSize);
            foreach (var b in data)
            {
                result.Append(chars[b%(chars.Length)]);
            }
            return result.ToString();
        }

        /// <summary>
        ///     Determines whether the specified s is empty.
        /// </summary>
        /// <param name="s">
        ///     The s.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public static bool IsEmpty(this string s)
        {
            if (s.IsNull())
            {
                return true;
            }

            return string.IsNullOrEmpty(s.Trim());
        }

        /// <summary>
        ///     Determines whether the specified soure list is equal.
        /// </summary>
        /// <param name="soureList">
        ///     The soure list.
        /// </param>
        /// <param name="targetList">
        ///     The target list.
        /// </param>
        /// <param name="stringComparer">
        ///     The string comparer.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public static bool IsEqual(this List<string> soureList, List<string> targetList, StringComparer stringComparer)
        {
            // http://www.dotnetperls.com/sequenceequal
            if (soureList.Count != targetList.Count)
            {
                return false;
            }

            return soureList.OrderBy(o => o).SequenceEqual(targetList.OrderBy(o => o), stringComparer);
        }

        /// <summary>
        ///     Determines whether the specified s is integer.
        /// </summary>
        /// <param name="s">
        ///     The s.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public static bool IsInteger(this string s)
        {
            var regularExpression = new Regex("^-[0-9]+$|^[0-9]+$");
            return regularExpression.Match(s).Success;
        }

        /// <summary>
        ///     Determines whether [is path rooted] [the specified path].
        /// </summary>
        /// <param name="path">
        ///     The path.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public static bool IsPathRooted(this string path)
        {
            return Path.IsPathRooted(path);
        }

        /// <summary>
        ///     Joins the specified s list.
        /// </summary>
        /// <param name="sList">
        ///     The s list.
        /// </param>
        /// <param name="joinBy">
        ///     The join by.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Join(this List<string> sList, string joinBy = ",")
        {
            try
            {
                return sList.Any() ? string.Join(joinBy, sList) : string.Empty;
            }
            catch (Exception)
            {
                return sList.ToString();
            }
        }

        /// <summary>
        ///     The join format.
        /// </summary>
        /// <param name="list">
        ///     The list.
        /// </param>
        /// <param name="separator">
        ///     The separator.
        /// </param>
        /// <param name="formatString">
        ///     The format string.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string JoinFormat<T>(this IEnumerable<T> list, string separator, string formatString)
        {
            // http://stackoverflow.com/questions/10347455/string-format-with-string-join
            formatString = string.IsNullOrWhiteSpace(formatString) ? "{0}" : formatString;
            return string.Join(separator, list.Select(item => string.Format(formatString, item)));
        }

        /// <summary>
        ///     Labels the by left character.
        /// </summary>
        /// <param name="strList">
        ///     The string list.
        /// </param>
        /// <param name="numleftChar">
        ///     The numleft character.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<LabeledString> LabelByLeftChar(this List<string> strList, int numleftChar)
        {
            numleftChar = numleftChar < 1 ? 1 : numleftChar;

            var labeledList =
                strList.GroupBy(s => s.Length > numleftChar ? s.Left(numleftChar) : s)
                    .Select(g => new LabeledString {Label = g.Key, Count = g.Count(), Members = g.ToList()})
                    .ToList();
            return labeledList;
        }

        /// <summary>
        ///     Labels the by left percent.
        /// </summary>
        /// <param name="strList">
        ///     The string list.
        /// </param>
        /// <param name="leftPercent">
        ///     The left percent.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<LabeledString> LabelByLeftPercent(this List<string> strList, int leftPercent)
        {
            leftPercent = leftPercent < 1 ? 1 : leftPercent;
            leftPercent = leftPercent > 100 ? 100 : leftPercent;

            var labeledList =
                strList.GroupBy(s => s.Left(leftPercent*s.Length/100))
                    .Select(g => new LabeledString {Label = g.Key, Count = g.Count(), Members = g.ToList()})
                    .ToList();
            return labeledList;
        }

        /// <summary>
        ///     Lefts the specified s.
        /// </summary>
        /// <param name="s">
        ///     The s.
        /// </param>
        /// <param name="count">
        ///     The count.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Left(this string s, int count)
        {
            return s.Length > count ? s.Substring(0, count) : s;
        }

        /// <summary>
        ///     Matches the specified value.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="pattern">
        ///     The pattern.
        /// </param>
        /// <param name="regOptions"></param>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public static bool Match(this string value, string pattern, RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
            if (value == null)
            {
                value = string.Empty;
            }

            var regex = new Regex(pattern, regOptions);
            return regex.IsMatch(value);
        }

        /// <summary>
        ///     Mids the specified s.
        /// </summary>
        /// <param name="s">
        ///     The s.
        /// </param>
        /// <param name="index">
        ///     The index.
        /// </param>
        /// <param name="count">
        ///     The count.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Mid(this string s, int index, int count)
        {
            try
            {
                return s.Substring(index, count);
            }
            catch (Exception)
            {
                return s;
            }
        }

        /// <summary>
        ///     MIMEs the type.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string MimeType(this string value)
        {
            // http://www.csharpfriends.com/Forums/ShowPost.aspx?PostID=46068
            // http://petrocel.wordpress.com/2008/01/09/how-to-get-the-content-typemimetype-of-a-file-c/
            var mime = "application/octetstream";

            var ext = value.Extension();
            var rk = Registry.ClassesRoot.OpenSubKey(ext);
            if (rk != null && rk.GetValue("Content Type") != null)
            {
                mime = rk.GetValue("Content Type").ToString();
            }

            return mime;
        }

        public static string MultipleReplace(
            this string text,
            string replacements,
            string mainSplit = ":",
            string subSplit = ",",
            RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
            return text.MultipleReplace(replacements.ReplaceDictionary(mainSplit, subSplit), regOptions);
        }

        public static string MultipleReplace(
            this string text,
            Dictionary<string, string> replacements,
            RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
            //https://github.com/ChrisEelmaa/StackOverflow/blob/master/FastReplacer.cs

            //http://stackoverflow.com/questions/12007358/alternative-to-string-replace-multiple-times
            //return Regex.Replace(text,
            //            "(" + String.Join("|", replacements.Keys.ToArray()) + ")",
            //            delegate(Match m) { return replacements[m.Value]; }
            //            );
            if (replacements.IsNull() || !replacements.Any())
            {
                return text;
            }

            var retVal = text;
            foreach (var textToReplace in replacements.Keys)
            {
                retVal = retVal.RegReplace(textToReplace, replacements[textToReplace], regOptions);
            }
            return retVal;
        }

        public static TOut ParseOrDefault<TOut>(this string input)
        {
            //http://stackoverflow.com/questions/1654871/generic-tryparse-extension-method
            return input.ParseOrDefault(default(TOut));
        }

        public static TOut ParseOrDefault<TOut>(this string input, TOut defaultValue)
        {
            var type = typeof (TOut);
            var parseMethod = type.GetMethod("Parse", new[] {typeof (string)});

            if (parseMethod != null)
            {
                var value = parseMethod.Invoke(null, new[] {input});
                return (value is TOut ? (TOut) value : defaultValue);
            }
            return defaultValue;
        }

        /// <summary>
        ///     Pathes the combine.
        /// </summary>
        /// <param name="path">
        ///     The path.
        /// </param>
        /// <param name="path2">
        ///     The path2.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string PathCombine(this string path, string path2)
        {
            return Path.Combine(path, path2);
        }

        /// <summary>
        ///     Randoms the specified string.
        /// </summary>
        /// <param name="str">
        ///     The string.
        /// </param>
        /// <param name="number">
        ///     The number.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Random(this string str, int number)
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var result = new string(Enumerable.Repeat(chars, number).Select(s => s[random.Next(s.Length)]).ToArray());
            return str + result;
        }

        public static Match RegMatch(
            this string value,
            string pattern,
            RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
            if (value == null)
            {
                value = string.Empty;
            }
            var regex = new Regex(pattern, regOptions);
            return regex.Match(value);
        }

        public static MatchCollection RegMatchs(
            this string value,
            string pattern,
            RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
            if (value == null)
            {
                value = string.Empty;
            }
            var regex = new Regex(pattern, regOptions);
            return regex.Matches(value);
        }

        /// <summary>
        ///     Regs the replace.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="pattern">
        ///     The pattern.
        /// </param>
        /// <param name="replacement">
        ///     The replacement.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string RegReplace(this string value, string pattern, string replacement)
        {
            if (value == null)
            {
                value = string.Empty;
            }
            try
            {
                var regex = new Regex(pattern);
                return regex.Replace(value, replacement);
            }
            catch (Exception)
            {
                return value;
            }
        }

        /// <summary>
        ///     The reg replace.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="pattern">
        ///     The pattern.
        /// </param>
        /// <param name="replacement">
        ///     The replacement.
        /// </param>
        /// <param name="regOptions">
        ///     The reg options.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string RegReplace(
            this string value,
            string pattern,
            string replacement,
            RegexOptions regOptions = RegexOptions.IgnoreCase)
        {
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

        /// <summary>
        ///     Repeats the specified string.
        /// </summary>
        /// <param name="str">
        ///     The string.
        /// </param>
        /// <param name="multiplier">
        ///     The multiplier.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Repeat(this string str, int multiplier)
        {
            return string.Concat(Enumerable.Repeat(str, multiplier));
        }

        public static Dictionary<string, string> ReplaceDictionary(
            this string replaceList,
            string mainSplit = ":",
            string subSplit = ",")
        {
            var stringsToReplace = new Dictionary<string, string>();
            if (replaceList.IsEmpty())
            {
                return stringsToReplace;
            }

            foreach (var replace in replaceList.Split(mainSplit))
            {
                stringsToReplace.AddRange(replace.ToDictionary(subSplit));
            }
            return stringsToReplace;
        }

        /// <summary>
        ///     Rights the specified s.
        /// </summary>
        /// <param name="s">
        ///     The s.
        /// </param>
        /// <param name="count">
        ///     The count.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string Right(this string s, int count)
        {
            try
            {
                return s.Substring(s.Length - count, count);
            }
            catch (Exception)
            {
                return s;
            }
        }

        public static  string[] SplitMultiChar(this string str, string splitList)
        {
            return str.IsNull() ? string.Empty.Split() : str.Split(splitList.ToCharArray(), StringSplitOptions.None);
        }
        /// <summary>
        ///     Splits the specified string.
        /// </summary>
        /// <param name="str">
        ///     The string.
        /// </param>
        /// <param name="splitter">
        ///     The splitter.
        /// </param>
        /// <returns>
        ///     The <see cref="string[]" />.
        /// </returns>
        public static string[] Split(this string str, string splitter)
        {
            // http://stackoverflow.com/questions/2245442/c-sharp-split-a-string-by-another-string
            return str.IsNull() ? string.Empty.Split() : str.Split(new[] {splitter}, StringSplitOptions.None);
        }

        public static List<string> SplitQuote(this string input, string splitby = " ")
        {
            //tring input = "one \"two two\" three \"four four\" five six";
            var replace = new[] {'"', '\''};
            var parts =
                Regex.Matches(input, @"[\""'].+?[\""']|[^"+ splitby + "]+")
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

        public static string[] SplitReg(this string str, string splitter = " ")
        {
            if (splitter.IsEmpty()) return new[] {str};
            //http://stackoverflow.com/questions/4780728/regex-split-string-preserving-quotes/4780801#4780801
            var replace = new[] {'"', '\'', '[', ']', '(', ')', '|', '#'};

            return
                Regex.Split(str, "(?<=^[^\"]*(?:\"[^\"]*\"[^\"]*)*)" + splitter + "(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)")
                    .Select(s => s.Trim(replace))
                    .ToArray();
            // (?<=      # Assert that it's possible to match this before the current position (positive lookbehind):
            // ^        # The start of the string
            // [^"]*    # Any number of non-quote characters
            // (?:      # Match the following group...
            //  "[^"]*  # a quote, followed by any number of non-quote characters
            //  "[^"]*  # the same
            // )*       # ...zero or more times (so 0, 2, 4, ... quotes will match)
            //)         # End of lookbehind assertion.
            //[ ]       # Match a space
            //(?=       # Assert that it's possible to match this after the current position (positive lookahead):
            // (?:      # Match the following group...
            //  [^"]*"  # see above
            //  [^"]*"  # see above
            // )*       # ...zero or more times.
            // [^"]*    # Match any number of non-quote characters
            // $        # Match the end of the string
            //)         # End of lookahead assertion
        }

        public static bool StringFilter(this string value, string filter, string splitBy = "", bool matchExactly = false)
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
                        return (filter.StartsWith("!")) ? !value.Match(filter) : (value.Match(filter));
                    }
                    catch (Exception exp)
                    {
                        Logger.Warn($"StringFilter: {filter} error use escape",exp);
                        filter = Regex.Escape(filter);
                        if (matchExactly) filter = $"^{filter}$";
                        return (filter.StartsWith("!")) ? !value.Match(filter) : (value.Match(filter));
                    }
                   
                }
                var trueFilter = filter.Trim().SplitQuote(splitBy).Where(s => !s.StartsWith("!")).ToList();
                var notFilter =
                    filter.Trim().SplitQuote(splitBy).Where(s => s.StartsWith("!")).Select(s => s.TrimStart('!')).ToList();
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
                    else
                    {
                        if (!trueFilter.Any(f => value.Match(f)))
                        {
                            return false;
                        }

                        return !notFilter.Any(f => value.Match(f));
                    }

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
            catch (Exception exp)
            {
                Logger.Error($"StringFilter: v=[{value}] \nfilter=[{filter}] splitby=[{splitBy}]",exp);
            }

            return false;
        }

        public static Dictionary<string, string> ToDictionary(this string replace, string splitby = ":")
        {
            var stringsToReplace = new Dictionary<string, string>();

            if (replace.IsEmpty())
            {
                return stringsToReplace;
            }
            var replaceSplit = replace.Split(splitby);

            var key = replaceSplit[0];
            var value = (replaceSplit.Count() > 1) ? replace.Replace(key + splitby, "") : string.Empty;
            stringsToReplace.Add(key, value);
            return stringsToReplace;
        }

        /// <summary>
        ///     To the display bandwidth.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToDisplayBandwidth(this object value, string type = "b/s")
        {
            return value.IsNull() ? string.Empty : value.ToDisplayNumber(type);
        }

        /// <summary>
        ///     The to display number.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="rateBy">
        ///     1024
        ///     The rate by.
        /// </param>
        /// <param name="round">2</param>
        /// <param name="format">#.#</param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToDisplayNumber(
            this object value,
            string type = "b/s",
            double rateBy = 1024,
            int round = 2,
            string format = "#")
        {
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

        /// <summary>
        ///     Simple text to HTML format.
        /// </summary>
        /// <param name="s">
        ///     The sting to convert.
        /// </param>
        /// <returns>
        ///     html coded string.
        /// </returns>
        public static string ToHtml(this string s)
        {
            s = HttpUtility.HtmlEncode(s);
            s = s.Replace(@"\n", Environment.NewLine);

            // var html = String.Empty;
            // foreach (var l in s.Split(Environment.NewLine))
            // {
            // html.Add("<p>{0}</p>".FormatString(l));
            // }
            s = s.Replace(Environment.NewLine, "<BR />" + Environment.NewLine);
            s = s.Replace("  ", " &nbsp;");
            return s;
        }

        /// <summary>
        ///     To the integer.
        /// </summary>
        /// <param name="s">
        ///     The s.
        /// </param>
        /// <returns>
        ///     The <see cref="int" />.
        /// </returns>
        public static int ToInteger(this string s)
        {
            var integerValue = 0;
            int.TryParse(s, out integerValue);
            return integerValue;
        }

        /// <summary>
        ///     The to not empty lines.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="string[]" />.
        /// </returns>
        public static string[] ToNotEmptyLines(this string value)
        {
            return value.Split(new[] {Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>
        ///     To the secure.
        /// </summary>
        /// <param name="current">
        ///     The current.
        /// </param>
        /// <returns>
        ///     The <see cref="SecureString" />.
        /// </returns>
        public static SecureString ToSecure(this string current)
        {
            if (!current.IsNotNull())
            {
                return null;
            }

            var secure = new SecureString();
            foreach (var c in current)
            {
                secure.AppendChar(c);
            }

            return secure;
        }

        public static string ToUtf8(this string str)
        {
            var encoder = new UTF8Encoding();
            var bytes = Encoding.UTF8.GetBytes(str);
            return encoder.GetString(bytes);
        }
        public static string ToDefaultToUtf8(this string str)
        {
            return Encoding.UTF8.GetString(
                         Encoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(str))
                        //Encoding.Default.GetBytes(str)
                        );
        }
        public static string ToUtf8ToDefault(this string str)
        {
            return Encoding.Default.GetString(
                         Encoding.Convert(Encoding.UTF8, Encoding.Default, Encoding.UTF8.GetBytes(str))
                        //Encoding.Default.GetBytes(str)
                        );
        }
        public static string ToUtf8ToANSI(this string str)
        {
            //https://bytes.com/topic/c-sharp/answers/865205-how-convert-utf8-file-into-ansi
            Encoding ansi = Encoding.GetEncoding(1252);
            return ansi.GetString(
                         Encoding.Convert(Encoding.UTF8, ansi, Encoding.UTF8.GetBytes(str))
                        //Encoding.Default.GetBytes(str)
                        );
        }

        public static string ToUTF8toASCII(this string text)
        {
            System.Text.Encoding utf8 = System.Text.Encoding.UTF8;
            Byte[] encodedBytes = utf8.GetBytes(text);
            Byte[] convertedBytes =
                    Encoding.Convert(Encoding.UTF8, Encoding.ASCII, encodedBytes);
            System.Text.Encoding ascii = System.Text.Encoding.ASCII;

            return ascii.GetString(convertedBytes);
        }

        // This is the extension method.
        // The first parameter takes the "this" modifier
        // and specifies the type for which the method is defined.
        /// <summary>
        ///     Trims the and reduce.
        /// </summary>
        /// <param name="str">
        ///     The string.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string TrimAndReduce(this string str)
        {
            return ConvertWhitespacesToSingleSpaces(str).Trim();
        }

        /// <summary>
        ///     The trim string array.
        /// </summary>
        /// <param name="array">
        ///     The array.
        /// </param>
        /// <returns>
        ///     The <see cref="string[]" />.
        /// </returns>
        public static string[] TrimStringArray(this IEnumerable<string> array)
        {
            return array.Select(item => item.Trim()).ToArray();
        }

        public static string TruncString(this string org, int threshold)
        {
            return (org.Length > threshold) ? org.Substring(0, threshold) + "..." : org;
        }

        public static string TruncStringWithLast(this string org, int threshold, int last = 5)
        {
            try
            {
                return (org.Length > threshold)
                    ? org.Substring(0, threshold - last) + "..." + org.Substring(org.Length - last, last)
                    : org;
            }
            catch (Exception)
            {
                return org.TruncString(threshold);
            }
        }

        public static bool TryParseOrDefault<TOut>(this string input, out TOut output)
        {
            return input.TryParseOrDefault(out output, default(TOut));
        }

        public static bool TryParseOrDefault<TOut>(this string input, out TOut output, TOut defaultValue)
        {
            output = defaultValue;

            var type = typeof (TOut);
            var parseMethod = type.GetMethod("TryParse", new[] {typeof (string), typeof (TOut).MakeByRefType()});

            if (parseMethod != null)
            {
                object[] parameters = {input, output};
                var value = parseMethod.Invoke(null, parameters);

                if (value is bool)
                {
                    var successful = (bool) value;
                    if (successful)
                    {
                        output = (TOut) parameters[1];
                        return true;
                    }
                }
            }
            return false;
        }

        public static string UnicodeToUTF8(this string strFrom)
        {
            //http://stackoverflow.com/questions/8707759/how-to-convert-a-string-to-utf8
            byte[] bytSrc;
            byte[] bytDestination;
            var strTo = string.Empty;

            bytSrc = Encoding.Unicode.GetBytes(strFrom);
            bytDestination = Encoding.Convert(Encoding.Unicode, Encoding.ASCII, bytSrc);
            strTo = Encoding.ASCII.GetString(bytDestination);

            return strTo;
        }

        public static string Utf16ToUtf8(this string utf16String)
        {
            //http://stackoverflow.com/questions/6198744/convert-string-utf-16-to-utf-8-in-c-sharp
            // Get UTF16 bytes and convert UTF16 bytes to UTF8 bytes
            var utf16Bytes = Encoding.Unicode.GetBytes(utf16String);
            var utf8Bytes = Encoding.Convert(Encoding.Unicode, Encoding.UTF8, utf16Bytes);

            // Return UTF8 bytes as ANSI string
            return Encoding.Default.GetString(utf8Bytes);
        }

        public static string Utf16ToUtf8FillByte(this string utf16String)
        {
            /**************************************************************
             * Every .NET string will store text with the UTF16 encoding, *
             * known as Encoding.Unicode. Other encodings may exist as    *
             * Byte-Array or incorrectly stored with the UTF16 encoding.  *
             *                                                            *
             * UTF8 = 1 bytes per char                                    *
             *    ["100" for the ansi 'd']                                *
             *    ["206" and "186" for the russian 'κ']                   *
             *                                                            *
             * UTF16 = 2 bytes per char                                   *
             *    ["100, 0" for the ansi 'd']                             *
             *    ["186, 3" for the russian 'κ']                          *
             *                                                            *
             * UTF8 inside UTF16                                          *
             *    ["100, 0" for the ansi 'd']                             *
             *    ["206, 0" and "186, 0" for the russian 'κ']             *
             *                                                            *
             * We can use the convert encoding function to convert an     *
             * UTF16 Byte-Array to an UTF8 Byte-Array. When we use UTF8   *
             * encoding to string method now, we will get a UTF16 string. *
             *                                                            *
             * So we imitate UTF16 by filling the second byte of a char   *
             * with a 0 byte (binary 0) while creating the string.        *
             **************************************************************/

            // Storage for the UTF8 string
            var utf8String = string.Empty;

            // Get UTF16 bytes and convert UTF16 bytes to UTF8 bytes
            var utf16Bytes = Encoding.Unicode.GetBytes(utf16String);
            var utf8Bytes = Encoding.Convert(Encoding.Unicode, Encoding.UTF8, utf16Bytes);

            // Fill UTF8 bytes inside UTF8 string
            for (var i = 0; i < utf8Bytes.Length; i++)
            {
                // Because char always saves 2 bytes, fill char with 0
                var utf8Container = new byte[2] {utf8Bytes[i], 0};
                utf8String += BitConverter.ToChar(utf8Container, 0);
            }

            // Return UTF8
            return utf8String;
        }
    }
}