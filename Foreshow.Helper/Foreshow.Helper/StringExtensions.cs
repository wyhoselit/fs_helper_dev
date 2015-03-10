using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace Foreshow.Helper
{
    public static class StringExtensions
    {
        public static bool IsEqual(this List<string> soureList, List<string> targetList, StringComparer stringComparer)
        {
            //http://www.dotnetperls.com/sequenceequal
            if(soureList.Count != targetList.Count) return false;

            return soureList.OrderBy(o => o).SequenceEqual(
                targetList.OrderBy(o => o), stringComparer
                );
        }
        
        public static bool Contains(this string target, string value, StringComparison comparison)
        {
            //http://stackoverflow.com/questions/3107765/how-to-ignore-the-case-sensitivity-in-liststring
            return target.IndexOf(value, comparison) >= 0;
        }

        public static List<LabeledString> LabelByLeftPercent(this List<string> strList, int leftPercent)
        {
            leftPercent = leftPercent < 1 ? 1 : leftPercent;
            leftPercent = leftPercent > 100 ? 100 : leftPercent;
            
            var labeledList = strList.GroupBy(
                s => s.Left(leftPercent*s.Length/100)
                ).Select(g => new LabeledString
                {
                    Label = g.Key,
                    Count = g.Count(),
                    Members = g.ToList()
                }).ToList();
            return labeledList;
        } 
        public static List<LabeledString> LabelByLeftChar(this List<string> strList, int numleftChar)
        {
            numleftChar = numleftChar < 1 ? 1 : numleftChar;

            var labeledList = strList.GroupBy(
                s => s.Length >numleftChar? s.Left(numleftChar): s
                ).Select(g => new LabeledString
                {
                    Label = g.Key,
                    Count = g.Count(),
                    Members = g.ToList()
                }).ToList();
            return labeledList;
        } 
        public static string[] Split(this string str, string splitter)
        {
        //http://stackoverflow.com/questions/2245442/c-sharp-split-a-string-by-another-string
            return str.Split(new[] { splitter }, StringSplitOptions.None);
        }

        public static bool IsPathRooted(this string path)
        {
            return Path.IsPathRooted(path);
        }
        public static string GetFolder(this string value)
        {
            //http://msdn.microsoft.com/en-us/library/system.io.path.getdirectoryname(v=vs.110).aspx
            return Path.GetDirectoryName(value);
        }

        public static string GetFileName(this string value, string splitWith = @"\")
        {
            //http://msdn.microsoft.com/en-us/library/system.io.path.getfilename.aspx
            return Path.GetFileName(value.Replace(splitWith, @"/"));
        }

        public static bool EndWith(this string value, IEnumerable<string> values)
        {
            //http://stackoverflow.com/questions/1641499/how-can-i-use-linq-to-to-determine-if-this-string-endswith-a-value-from-a-colle
            //, StringComparison.OrdinalIgnoreCase
            return values.Any(value.EndsWith);
        }


        public static T Convert<T>(this string input)
        {
            //http://stackoverflow.com/questions/2961656/generic-tryparse
            TypeConverter converter = TypeDescriptor.GetConverter(typeof (T));
            if (converter.IsNotNull() && !input.IsEmpty())
            {
                //Cast ConvertFromString(string text) : object to (T)
                return (T) converter.ConvertFromString(input);
            }
            return default(T);
        }

        public static string ToDisplayBandwidth(this object value, string type = "b/s")
        {
            //http://stackoverflow.com/questions/3738232/displaying-bandwidth-speed-in-a-user-friendly-format
            var ordinals = new[] {"", "K", "M", "G", "T", "P", "E"};
            double rate;
            bool parsed = double.TryParse(value.ToString(), out rate);
            if (parsed)
            {
                int ordinal = 0;
                while (rate > 1024)
                {
                    rate /= 1024;
                    ordinal++;
                }
                return "{0} {1}{2}".FormatString(Math.Round(rate, 2, MidpointRounding.AwayFromZero), ordinals[ordinal],
                    type);
            }
            return "{0} {1}".FormatString(value.ToString(), type);
        }

        public static byte[] GetBytes(this string str)
        {
            //http://stackoverflow.com/questions/472906/converting-a-string-to-byte-array-without-using-an-encoding-byte-by-byte
            var bytes = new byte[str.Length*sizeof (char)];
            Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);
            return bytes;
        }

        public static string GetString(this byte[] bytes)
        {
            var chars = new char[bytes.Length/sizeof (char)];
            Buffer.BlockCopy(bytes, 0, chars, 0, bytes.Length);
            return new String(chars);
        }

        public static string AddString(this string str, params object[] args)
        {
            var sb = new StringBuilder();
            sb.Append(str);
            foreach (object add in args)
            {
                sb.Append(add);
            }
            return sb.ToString();
        }

        
        public static string Add(this string str, params object[] args )
        {
            var sb = new StringBuilder();
            sb.Append(str + "\n");

            foreach (object add in args)
            {
                    sb.Append(add + "\n");
            }
            return sb.ToString();
        }

        public static string Repeat(this string str, int multiplier)
        {
            return String.Concat(Enumerable.Repeat(str, multiplier));
        }

        public static List<string> JsonToList(this string str)
        {
            return str.IsNull() ? new List<string>() : JsonConvert.DeserializeObject<List<string>>(str);
        }


        public static Formatting ToFormatting(this JsonFormatting value)
        {
            switch (value)
            {
                case JsonFormatting.Indented:
                    return Formatting.Indented;
                case JsonFormatting.None:
                default:
                    return Formatting.None;

            }
        }

        public static string ToJson(this Object obj, JsonFormatting format = JsonFormatting.None)
        {
            try
            {

                return obj.IsNull() ? String.Empty : JsonConvert.SerializeObject(obj, format.ToFormatting());
            }
            catch (Exception ex)
            {
                OperationStatus optStatus = OperationStatus.CreateFromException("Json Serialize Exception", ex);
                return "Obj Type: {0}\nError: {1}\n".FormatString(
                    obj.GetType().Name
                    , optStatus.ToJson()
                    );
            }
        }

        public static string Random(this string str, int number)
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var result = new string(
                Enumerable.Repeat(chars, number)
                    .Select(s => s[random.Next(s.Length)])
                    .ToArray());
            return str + result;
        }

        public static SecureString ToSecure(this string current)
        {
            if (!current.IsNotNull()) return null;
            var secure = new SecureString();
            foreach (char c in current.ToCharArray()) secure.AppendChar(c);
            return secure;
        }

        // This is the extension method.
        // The first parameter takes the "this" modifier
        // and specifies the type for which the method is defined.
        public static string TrimAndReduce(this string str)
        {
            return ConvertWhitespacesToSingleSpaces(str).Trim();
        }

        public static string ConvertWhitespacesToSingleSpaces(this string value)
        {
            return Regex.Replace(value, @"\s+", " ");
        }

        public static string Join(this List<string> sList, string joinBy = ",")
        {
            try
            {
                if (!sList.IsNull())
                {

                    return String.Join(joinBy, sList);
                }
                else
                {
                    return String.Empty;
                }
            }
            catch (Exception)
            {
                return sList.ToString();
            }
        }

        public static string Left(this string s, int count)
        {
            return s.Substring(0, count);
        }

        public static string Right(this string s, int count)
        {
            return s.Substring(s.Length - count, count);
        }

        public static string Mid(this string s, int index, int count)
        {
            return s.Substring(index, count);
        }

        public static int ToInteger(this string s)
        {
            int integerValue = 0;
            int.TryParse(s, out integerValue);
            return integerValue;
        }

        public static bool IsInteger(this string s)
        {
            var regularExpression = new Regex("^-[0-9]+$|^[0-9]+$");
            return regularExpression.Match(s).Success;
        }

        public static bool IsEmpty(this string s)
        {
            if (s.IsNull()) return true;
            return String.IsNullOrEmpty(s.Trim());
        }

        public static string ChangeNewLine(this string s)
        {
            return Regex.Replace(s, @"\n", Environment.NewLine);
        }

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

        public static string Format(this string format, IFormatProvider provider, params object[] args)
        {
            return String.Format(provider, format, args);
        }

        public static string FormatInvariant(this string format, params object[] args)
        {
            return String.Format(CultureInfo.InvariantCulture, format, args);
        }

        public static string FormatCurrent(this string format, params object[] args)
        {
            return String.Format(CultureInfo.CurrentCulture, format, args);
        }

        public static bool Match(this string value, string pattern)
        {
            var regex = new Regex(pattern);
            return regex.IsMatch(value);
        }

        public static string RegReplace(this string value, string pattern, string replacement)
        {
            var regex = new Regex(pattern);
            return regex.Replace(value, replacement);
        }

        public static string Extension(this string value)
        {
            string extension = Path.GetExtension(value);
            return extension != null ? extension.ToLower() : "";
        }

        public static string PathCombine(this string path, string path2)
        {
            return Path.Combine(path, path2);
        }

        public static string MimeType(this string value)
        {
            //http://www.csharpfriends.com/Forums/ShowPost.aspx?PostID=46068
            //http://petrocel.wordpress.com/2008/01/09/how-to-get-the-content-typemimetype-of-a-file-c/
            string mime = "application/octetstream";

            var ext = value.Extension();
            RegistryKey rk = Registry.ClassesRoot.OpenSubKey(ext);
            if (rk != null && rk.GetValue("Content Type") != null)
                mime = rk.GetValue("Content Type").ToString();

            return mime;
        }
    }
}