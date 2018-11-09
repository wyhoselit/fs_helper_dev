// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ObjectExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Object Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using log4net;

namespace Foreshow.Helper
{

    #region

    #endregion

    /// <summary>
    ///     Object Extensions
    /// </summary>
    public static class ObjectExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static void CopyPropertiesFrom(this object mainObj, object fromObj)
        {
            fromObj.CopyPropertiesTo(mainObj);
        }

        /// <summary>
        ///     Extension for 'Object' that copies the properties to a destination object.
        /// </summary>
        /// <param name="copyFrom">The source.</param>
        /// <param name="copyTo">The destination.</param>
        public static void CopyPropertiesTo(this object copyFrom, object copyTo)
        {
            //http://stackoverflow.com/questions/930433/apply-properties-values-from-one-object-to-another-of-the-same-type-automaticall
            //object destObject = new object();
            //this.CopyProperties(destObject); // inside a class you want to copy from

            //Reflection.CopyProperties(this, destObject); // Same as above but directly calling the function

            //TestClass srcClass = new TestClass();
            //TestStruct destStruct = new TestStruct();
            //srcClass.CopyProperties(destStruct); // using the extension directly on a object

            //Reflection.CopyProperties(srcClass, destObject); // Same as above but directly calling the function

            ////so on and so forth.... your imagination is the limits :D
            //return srcClass;

            // If any this null throw an exception
            if (copyFrom == null || copyTo == null)
                throw new Exception("Source or/and Destination Objects are null");
            // Getting the Types of the objects
            var typeDest = copyTo.GetType();
            var typeSrc = copyFrom.GetType();
            // Collect all the valid properties to map
            var results = from srcProp in typeSrc.GetProperties()
                let targetProperty = typeDest.GetProperty(srcProp.Name)
                where srcProp.CanRead
                      && targetProperty != null
                      && (targetProperty.GetSetMethod(true) != null && !targetProperty.GetSetMethod(true).IsPrivate)
                      && (targetProperty.GetSetMethod().Attributes & MethodAttributes.Static) == 0
                      && targetProperty.PropertyType.IsAssignableFrom(srcProp.PropertyType)
                select new {sourceProperty = srcProp, targetProperty};
            //map the properties
            foreach (var props in results)
            {
                var propValue = props.sourceProperty.GetValue(copyFrom, null);
                if (propValue != null)
                {
                    props.targetProperty.SetValue(copyTo, propValue, null);
                }
            }
        }

        public static long MemorySize(this object obj)
        {
            //http://stackoverflow.com/questions/9324391/size-of-object-in-memory
            //            Profiler
            //Using a profiler would be the best.
            long stopBytes = 0;
            var startBytes = GC.GetTotalMemory(true);
            stopBytes = GC.GetTotalMemory(true);
            GC.KeepAlive(obj);
            return stopBytes - startBytes;
        }

        public static bool DeepCompare(this object obj, object another)
        {
            //http://stackoverflow.com/questions/10454519/best-way-to-compare-two-complex-object
            if (ReferenceEquals(obj, another)) return true;
            if ((obj == null) || (another == null)) return false;
            //Compare two object's class, return false if they are difference
            if (obj.GetType() != another.GetType()) return false;

            var result = true;
            //Get all properties of obj
            //And compare each other
            foreach (var property in obj.GetType().GetProperties())
            {
                var objValue = property.GetValue(obj);
                var anotherValue = property.GetValue(another);
                if (!objValue.Equals(anotherValue)) result = false;
            }

            return result;
        }

        public static bool CompareEx(this object obj, object another)
        {
            if (ReferenceEquals(obj, another)) return true;
            if ((obj == null) || (another == null)) return false;
            if (obj.GetType() != another.GetType()) return false;

            //properties: int, double, DateTime, etc, not class
            if (!obj.GetType().IsClass) return obj.Equals(another);

            var result = true;
            foreach (var property in obj.GetType().GetProperties())
            {
                var objValue = property.GetValue(obj);
                var anotherValue = property.GetValue(another);
                //Recursion
                if (!objValue.DeepCompare(anotherValue)) result = false;
            }
            return result;
        }

        public static string GetUniquePropertyName(this ExpandoObject expObject, string propName)
        {
            if (!((IDictionary<string, object>) expObject).ContainsKey(propName))
            {
                return propName;
            }
            propName = propName + "_1";
            return expObject.GetUniquePropertyName(propName);
        }

        public static object CreateDataShapedObject(this object source, params string[] lstOfFields)
        {
            if (lstOfFields.IsNull() || !lstOfFields.Any())
            {
                return source;
            }
            var propValue = source.ParseObjectProperties();

            // create a new ExpandoObject & dynamically create the properties for this object

            var objectToReturn = new ExpandoObject();
            foreach (var field in lstOfFields)
            {
                var propName = field.Trim();
                // need to include public and instance, b/c specifying a binding flag overwrites the
                // already-existing binding flags.
                var fieldValue = string.Empty;
                if (propValue.ContainsKey(propName))
                {
                    fieldValue = propValue[propName];
                }
                else
                {
                    foreach (var p in field.SplitMultiChar("+ "))
                    {
                        if (propValue.ContainsKey(p.Trim()))
                        {
                            fieldValue += propValue[p.Trim()] + ".";
                        }
                    }
                }


                // add the field to the ExpandoObject
                ((IDictionary<string, object>) objectToReturn).Add(objectToReturn.GetUniquePropertyName(propName),
                    fieldValue.Trim('.'));
            }

            return objectToReturn;
        }

        public static Version GetVersion(this Assembly assembly)
        {
            // assembly = Assembly.GetEntryAssembly();
            // this.GetType().Assembly
            return assembly.GetName().Version;
        }

        public static string GetFolder(this Assembly assembly)
        {
            //System.Reflection.Assembly.GetExecutingAssembly()
            var fullPath = assembly.GetFullPath();
            if (fullPath.IsEmpty())
            {
                return string.Empty;
            }

            return fullPath.GetFolder();
        }

        public static string GetFileName(this Assembly assembly)
        {
            var fullPath = assembly.GetFullPath();
            if (fullPath.IsEmpty())
            {
                return string.Empty;
            }

            return fullPath.GetFileName();
        }

        public static string GetFullPath(this Assembly assembly)
        {
            var codeBasePseudoUrl = assembly.CodeBase;
            if (codeBasePseudoUrl.IsNotNull())
            {
                return new Uri(codeBasePseudoUrl).LocalPath;
            }
            return string.Empty;
        }

        public static Dictionary<string, object> ToDictionaryObject(this IDictionary<string, string> dictionary)
        {
            return dictionary.ToDictionary(p => p.Key, p => p.Value as object);
        }

        public static Dictionary<string, string> ToDictionaryString(this IDictionary<string, object> dictionary)
        {
            return dictionary.ToDictionary(p => p.Key, p => (p.Value == null) ? string.Empty : p.Value.ToString());
        }

        public static ExpandoObject ToExpando(this IDictionary<string, string> dictionary)
        {
            return ToExpando(dictionary.ToDictionaryObject());
        }

        //public static ExpandoObject ToExpando(this IDictionary<string, object> dictionary)
        //{

        //    return ToExpando(dictionary as object);
        //https://gist.github.com/theburningmonk/2221646
        //var expando = new ExpandoObject();
        //var expandoDic = (IDictionary<string, object>)expando;

        //// go through the items in the dictionary and copy over the key value pairs)
        //foreach (var kvp in dictionary)
        //{
        //    // if the value can also be turned into an ExpandoObject, then do it!
        //    if (kvp.Value is IDictionary<string, object>)
        //    {
        //        var expandoValue = ((IDictionary<string, object>)kvp.Value).ToExpando();
        //        expandoDic.Add(kvp.Key, expandoValue);
        //    }
        //    else if (kvp.Value is ICollection)
        //    {
        //        // iterate through the collection and convert any strin-object dictionaries
        //        // along the way into expando objects
        //        var itemList = new List<object>();
        //        foreach (var item in (ICollection)kvp.Value)
        //        {
        //            if (item is IDictionary<string, object>)
        //            {
        //                var expandoItem = ((IDictionary<string, object>)item).ToExpando();
        //                itemList.Add(expandoItem);
        //            }
        //            else
        //            {
        //                itemList.Add(item);
        //            }
        //        }

        //        expandoDic.Add(kvp.Key, itemList);
        //    }
        //    else
        //    {
        //        expandoDic.Add(kvp);
        //    }
        //}

        //return expando;
        //}
        public static ExpandoObject ToExpando(this object obj)
        {
            IDictionary<string, object> expando = new ExpandoObject();

            foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(obj.GetType()))
            {
                expando.Add(property.Name, property.GetValue(obj));
            }

            return expando as ExpandoObject;
        }

        public static bool IsEqual<T>(this T orgObj, T compareObj)
        {
            return EqualityComparer<T>.Default.Equals(orgObj, compareObj);
        }

        public static T1 CopyFrom<T1, T2>(this T1 obj, T2 otherObject) where T1 : class where T2 : class
        {
            //http://stackoverflow.com/questions/1198886/c-sharp-using-reflection-to-copy-base-class-properties
            var srcFields =
                otherObject.GetType()
                    .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);

            var destFields =
                obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty);

            foreach (var property in srcFields)
            {
                var dest = destFields.FirstOrDefault(x => x.Name == property.Name);
                if (dest != null && dest.CanWrite)
                {
                    dest.SetValue(obj, property.GetValue(otherObject, null), null);
                }
            }

            return obj;
        }

        public static Type GetPropertyType(this object obj, string property)
        {
            try
            {
                var propertyInfo = obj.GetType()
                    .GetProperty(property, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (propertyInfo.IsNotNull())
                {
                    return propertyInfo.GetType();
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        ///     Returns a _private_ Property Value from a given Object. Uses Reflection.
        ///     Throws a ArgumentOutOfRangeException if the Property is not found.
        /// </summary>
        /// <typeparam name="T">Type of the Property</typeparam>
        /// <param name="obj">Object from where the Property Value is returned</param>
        /// <param name="propName">Propertyname as string.</param>
        /// <returns>PropertyValue</returns>
        public static T GetPrivatePropertyValue<T>(this object obj, string propName)
        {
            if (obj == null)
            {
                throw new ArgumentNullException("obj");
            }
            var pi = obj.GetType()
                .GetProperty(propName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (pi == null)
            {
                throw new ArgumentOutOfRangeException(
                    "propName",
                    string.Format("Property {0} was not found in Type {1}", propName, obj.GetType().FullName));
            }
            return (T) pi.GetValue(obj, null);
        }

        /// <summary>
        ///     Returns a private Field Value from a given Object. Uses Reflection.
        ///     Throws a ArgumentOutOfRangeException if the Property is not found.
        /// </summary>
        /// <typeparam name="T">Type of the Field</typeparam>
        /// <param name="obj">Object from where the Field Value is returned</param>
        /// <param name="propName">Field Name as string.</param>
        /// <returns>FieldValue</returns>
        public static T GetPrivateFieldValue<T>(this object obj, string propName)
        {
            if (obj == null)
            {
                throw new ArgumentNullException("obj");
            }
            var t = obj.GetType();
            FieldInfo fi = null;
            while (fi == null && t != null)
            {
                fi = t.GetField(propName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                t = t.BaseType;
            }
            if (fi == null)
            {
                throw new ArgumentOutOfRangeException(
                    "propName",
                    string.Format("Field {0} was not found in Type {1}", propName, obj.GetType().FullName));
            }
            return (T) fi.GetValue(obj);
        }

        /// <summary>
        ///     Sets a _private_ Property Value from a given Object. Uses Reflection.
        ///     Throws a ArgumentOutOfRangeException if the Property is not found.
        /// </summary>
        /// <typeparam name="T">Type of the Property</typeparam>
        /// <param name="obj">Object from where the Property Value is set</param>
        /// <param name="propName">Propertyname as string.</param>
        /// <param name="val">Value to set.</param>
        /// <returns>PropertyValue</returns>
        public static void SetPrivatePropertyValue<T>(this object obj, string propName, T val)
        {
            var t = obj.GetType();
            if (t.GetProperty(propName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance) == null)
            {
                throw new ArgumentOutOfRangeException(
                    "propName",
                    string.Format("Property {0} was not found in Type {1}", propName, obj.GetType().FullName));
            }
            t.InvokeMember(
                propName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetProperty | BindingFlags.Instance,
                null,
                obj,
                new object[] {val});
        }

        /// <summary>
        ///     Set a private Field Value on a given Object. Uses Reflection.
        /// </summary>
        /// <typeparam name="T">Type of the Field</typeparam>
        /// <param name="obj">Object from where the Property Value is returned</param>
        /// <param name="propName">Field name as string.</param>
        /// <param name="val">the value to set</param>
        /// <exception cref="ArgumentOutOfRangeException">if the Property is not found</exception>
        public static void SetPrivateFieldValue<T>(this object obj, string propName, T val)
        {
            if (obj == null)
            {
                throw new ArgumentNullException("obj");
            }
            var t = obj.GetType();
            FieldInfo fi = null;
            while (fi == null && t != null)
            {
                fi = t.GetField(propName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                t = t.BaseType;
            }
            if (fi == null)
            {
                throw new ArgumentOutOfRangeException(
                    "propName",
                    string.Format("Field {0} was not found in Type {1}", propName, obj.GetType().FullName));
            }
            fi.SetValue(obj, val);
        }

        public static object GetEnumerablePropertyValue(this object obj, string propertyName)
        {
            try
            {
                var pattern = @"^(.*)\[(\d+)\]|(.*)_(\d+)";
                if (propertyName.Match(pattern))
                {
                    var matches = propertyName.RegMatchs(pattern);
                    var match = matches[0];
                    //0 is the whole match               

                    var index = int.Parse(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value);
                    //the regex guarantees that the second group is an integer, so no further check is needed
                    var s = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[3].Value;
                    obj = obj.GetPropertyValue(s);

                    var enumerable = obj as IEnumerable;

                    var i = 0;
                    foreach (var value in enumerable)
                    {
                        if (i == index)
                        {
                            return value;
                        }
                        i++;
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error get Value. ".Add(propertyName), ex);
                return null;
            }

            //            pattern = @";
            //            if (propertyName.Match(pattern))
            //            {
            //                var matches = propertyName.RegMatchs(pattern);
            //                Match match = matches[0];
            //                //0 is the whole match
            //                int index = int.Parse(match.Groups[2].Value); //the regex guarantees that the second group is an integer, so no further check is needed
            //                var s = match.Groups[1].Value;
            //                obj = obj.GetPropertyValue(s);
            //
            //                var enumerable = obj as IEnumerable;
            //                var i = 0;
            //                foreach (var value in enumerable)
            //                {
            //                    if (i == index)
            //                        return value;
            //                    i++;
            //                }
            //                return null;
            //            }

            return null;
        }

        public static object GetPropertyValue(this object obj, string propertyName)
        {
            try
            {
                //http://stackoverflow.com/questions/95910/find-a-private-field-with-reflection
                //http://stackoverflow.com/questions/5031288/i-need-to-access-a-non-public-member-highlighted-item-of-a-combo-box

                ////http://stackoverflow.com/questions/2535287/getting-nested-object-property-value-using-reflection

                foreach (var s in propertyName.Split('.'))
                {
                    object matchObj = null;

                    if (s.Match(@"^(.*)\[(\d+)\]|(.*)_(\d+)"))
                    {
                        matchObj = obj.GetEnumerablePropertyValue(s);
                    }
                    else
                    {
                        var prop = obj.GetType()
                            .GetProperty(
                                s,
                                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
                                | BindingFlags.IgnoreCase);
                        if (prop.IsNotNull())
                        {
                            matchObj = prop.GetValue(obj, null);
                        }
                        if (prop.IsNull())
                        {
                            var type = obj.GetType()
                                .GetField(
                                    s,
                                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
                                    | BindingFlags.IgnoreCase);
                            if (type.IsNotNull())
                            {
                                matchObj = type.GetValue(obj);
                            }
                        }
                    }
                    //no property match @ current.
                    if (matchObj.IsNull())
                    {
                        return null;
                    }
                    obj = matchObj;
                }
                if (obj.IsNotNull())
                {
                    return obj;
                }

                return null;

                //http://stackoverflow.com/questions/264745/bindingflags-ignorecase-not-working-for-type-getproperty
            }
            catch (Exception exp)
            {
                Logger.Error("Get Property error: ".Add(obj.ToJsonNullIgnore(), exp.Message));
                return null;
            }
        }

        /// <summary>
        ///     The get properties.
        /// </summary>
        /// <param name="obj">
        ///     The obj.
        /// </param>
        /// <returns>
        ///     The <see cref="PropertyInfo[]" />.
        /// </returns>
        public static PropertyInfo[] GetProperties(this object obj)
        {
            return obj.GetType().GetProperties();
        }

        public static List<PropertyInfo> GetAllPropertInfo(this object obj)
        {
            return
                obj.GetType()
                    .GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .OrderBy(pi => pi.Name)
                    .ToList();
        }

        public static List<FieldInfo> GetAllFieldInfo(this object obj)
        {
            return
                obj.GetType()
                    .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .OrderBy(pi => pi.Name)
                    .ToList();
        }

        public static string PropertiesToString(this object obj, int indent = 0)
        {
            if (obj == null)
            {
                return string.Empty;
            }
            var propString = string.Empty;
            var indentString = new string(' ', indent);
            var objType = obj.GetType();
            var properties = objType.GetProperties();
            foreach (var property in properties)
            {
                var propValue = property.GetValue(obj, null);
                if (property.PropertyType.Assembly == objType.Assembly && !property.PropertyType.IsEnum)
                {
                    propString = propString.Add("{0}{1}:".FormatString(indentString, property.Name));
                    propString = propString.Add(propValue.PropertiesToString(indent + 2));
                }
                else
                {
                    propString = propString.Add("{0}{1}: {2}".FormatString(indentString, property.Name, propValue));
                }
            }
            return propString;
        }
    }
}