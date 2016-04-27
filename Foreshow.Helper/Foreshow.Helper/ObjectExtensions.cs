// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ObjectExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Object Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.Text.RegularExpressions;
    using System.Xml.Serialization;

    using Foreshow.Helper.Model;

    using log4net;

    using Newtonsoft.Json;

    #endregion

    /// <summary>
    ///     Object Extensions
    /// </summary>
    public static class ObjectExtensions
    {
        public static object CreateDataShapedObject(this Object source, params string[] lstOfFields)
        {
            if (lstOfFields.IsNull() || !lstOfFields.Any())
            {
                return source;
            }
            var propValue = source.ParseObjectProperties();

            // create a new ExpandoObject & dynamically create the properties for this object

            ExpandoObject objectToReturn = new ExpandoObject();
            foreach (var field in lstOfFields)
            {
                var propName = field.Trim();
                // need to include public and instance, b/c specifying a binding flag overwrites the
                // already-existing binding flags.
                var fieldValue = new object();

                if (propValue.ContainsKey(propName))
                {
                    fieldValue = propValue[propName];
                }

                // add the field to the ExpandoObject
                ((IDictionary<String, Object>)objectToReturn).Add(propName, fieldValue);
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
            PropertyInfo[] srcFields =
                otherObject.GetType()
                    .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);

            PropertyInfo[] destFields =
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

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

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
            PropertyInfo pi = obj.GetType()
                .GetProperty(propName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (pi == null)
            {
                throw new ArgumentOutOfRangeException(
                    "propName",
                    string.Format("Property {0} was not found in Type {1}", propName, obj.GetType().FullName));
            }
            return (T)pi.GetValue(obj, null);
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
            Type t = obj.GetType();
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
            return (T)fi.GetValue(obj);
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
            Type t = obj.GetType();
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
                new object[] { val });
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
            Type t = obj.GetType();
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
                    Match match = matches[0];
                    //0 is the whole match               

                    int index = int.Parse(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value);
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
                return String.Empty;
            }
            string propString = String.Empty;
            string indentString = new string(' ', indent);
            Type objType = obj.GetType();
            PropertyInfo[] properties = objType.GetProperties();
            foreach (PropertyInfo property in properties)
            {
                object propValue = property.GetValue(obj, null);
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

        /// <summary>
        ///     This method clones all of the items and serializable properties of the current collection by
        ///     serializing the current object to memory, then deserializing it as a new object. This will
        ///     ensure that all references are cleaned up.
        /// </summary>
        /// <param name="oRecordToCopy">
        ///     The o Record To Copy.
        /// </param>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        /// <remarks>
        /// </remarks>
        public static T CreateSerializedCopy<T>(this T oRecordToCopy)
        {
            // Exceptions are handled by the caller
            // http://stackoverflow.com/questions/8568073/make-new-object-from-another-object-without-change-in-new-one-when-i-changed-in
            if (oRecordToCopy == null)
            {
                return default(T);
            }

            if (!oRecordToCopy.GetType().IsSerializable)
            {
                throw new ArgumentException(oRecordToCopy.GetType() + " is not serializable");
            }

            var oFormatter = new BinaryFormatter();

            using (var oStream = new MemoryStream())
            {
                oFormatter.Serialize(oStream, oRecordToCopy);
                oStream.Position = 0;
                return (T)oFormatter.Deserialize(oStream);
            }
        }

        public static byte[] Serialize(this Object o)
        {
            //You’ll need to add the [Serializable] attribute to your model.
            //https://azure.microsoft.com/en-us/blog/mvc-movie-app-with-azure-redis-cache-in-15-minutes/
            if (o == null)
            {
                return null;
            }
            var binaryFormatter = new BinaryFormatter();
            try
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    binaryFormatter.Serialize(memoryStream, o);
                    byte[] objectDataAsStrem = memoryStream.ToArray();
                    return objectDataAsStrem;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Object Serialize Error".Add("", exp.Message), exp);
                return null;
            }
        }

        public static T Deserialize<T>(this byte[] stream)
        {
            if (stream == null)
            {
                return default(T);
            }

            BinaryFormatter binaryFormatter = new BinaryFormatter();
            try
            {
                using (MemoryStream memoryStream = new MemoryStream(stream))
                {
                    T result = (T)binaryFormatter.Deserialize(memoryStream);
                    return result;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Object DeSerialize Error".Add("", exp.Message), exp);
                return default(T);
            }
        }

        /// <summary>
        ///     Writes the given object instance to a binary file.
        ///     <para>
        ///         Object type (and all child types) must be decorated with the [Serializable] attribute.
        ///     </para>
        ///     <para>
        ///         To prevent a variable from being serialized, decorate it with the [NonSerialized] attribute; cannot be
        ///         applied to properties.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object being written to the Binary file.
        /// </typeparam>
        /// <param name="objectToWrite">
        ///     The object instance to write to the Binary file.
        /// </param>
        /// <param name="filePath">
        ///     The file path to write the object instance to.
        /// </param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public static OperationStatus WriteBinaryFile<T>(this T objectToWrite, string filePath, bool append = false)
        {
            return WriteToBinaryFile(filePath, objectToWrite, append);
        }

        /// <summary>
        ///     Reads the binary file.
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path.
        /// </param>
        /// <returns>
        ///     T.
        /// </returns>
        public static T ReadBinaryFile<T>(this string filePath)
        {
            return ReadFromBinaryFile<T>(filePath);
        }

        // http://stackoverflow.com/questions/16352879/write-list-of-objects-to-a-file
        /// <summary>
        ///     Writes the given object instance to a binary file.
        ///     <para>
        ///         Object type (and all child types) must be decorated with the [Serializable] attribute.
        ///     </para>
        ///     <para>
        ///         To prevent a variable from being serialized, decorate it with the [NonSerialized] attribute; cannot be
        ///         applied to properties.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object being written to the XML file.
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path to write the object instance to.
        /// </param>
        /// <param name="objectToWrite">
        ///     The object instance to write to the XML file.
        /// </param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public static OperationStatus WriteToBinaryFile<T>(string filePath, T objectToWrite, bool append = false)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                using (Stream stream = File.Open(filePath, append ? FileMode.Append : FileMode.Create))
                {
                    var binaryFormatter = new BinaryFormatter();
                    binaryFormatter.Serialize(stream, objectToWrite);
                }
            }
            catch (Exception exp)
            {
                opStatus = OperationStatus.CreateFromException("save Binary File Exception for " + filePath, exp);
            }

            return opStatus;
        }

        /// <summary>
        ///     Reads an object instance from a binary file.
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object to read from the XML.
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path to read the object instance from.
        /// </param>
        /// <returns>
        ///     Returns a new instance of the object read from the binary file.
        /// </returns>
        public static T ReadFromBinaryFile<T>(string filePath)
        {
            // try
            // {
            using (Stream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                var binaryFormatter = new BinaryFormatter();
                stream.Position = 0;
                return (T)binaryFormatter.Deserialize(stream);
            }

            // }
            // catch (Exception exp)
            // {
            // OperationStatus.CreateFromException("Error ReadFromBinaryFile  {0} ".FormatString(filePath), exp);
            // //throw;
            // return (T);
            // }
        }

        /// <summary>
        ///     Writes the given object instance to an XML file.
        ///     <para>
        ///         Only Public properties and variables will be written to the file. These can be any type though, even other
        ///         classes.
        ///     </para>
        ///     <para>
        ///         If there are public properties/variables that you do not want written to the file, decorate them with the
        ///         [XmlIgnore] attribute.
        ///     </para>
        ///     <para>
        ///         Object type must have a parameterless constructor.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object being written to the file.
        /// </typeparam>
        /// <param name="objectToWrite">
        ///     The object instance to write to the file.
        /// </param>
        /// <param name="filePath">
        ///     The file path to write the object instance to.
        /// </param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public static OperationStatus WriteXmlFile<T>(this T objectToWrite, string filePath, bool append = false)
            where T : new()
        {
            return WriteToXmlFile(filePath, objectToWrite, append);
        }

        /// <summary>
        ///     Writes the given object instance to an XML file.
        ///     <para>
        ///         Only Public properties and variables will be written to the file. These can be any type though, even other
        ///         classes.
        ///     </para>
        ///     <para>
        ///         If there are public properties/variables that you do not want written to the file, decorate them with the
        ///         [XmlIgnore] attribute.
        ///     </para>
        ///     <para>
        ///         Object type must have a parameterless constructor.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object being written to the file.
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path to write the object instance to.
        /// </param>
        /// <param name="objectToWrite">
        ///     The object instance to write to the file.
        /// </param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public static OperationStatus WriteToXmlFile<T>(string filePath, T objectToWrite, bool append = false)
            where T : new()
        {
            var optStatus = new OperationStatus { Status = true };
            TextWriter writer = null;
            try
            {
                var thisFolder = filePath.GetFolder();

                if (!thisFolder.IsEmpty() && !Directory.Exists(thisFolder))
                {
                    Directory.CreateDirectory(thisFolder);
                }

                var serializer = new XmlSerializer(typeof(T));
                writer = new StreamWriter(filePath, append);
                serializer.Serialize(writer, objectToWrite);
            }
            catch (Exception exp)
            {
                optStatus = OperationStatus.CreateFromException("save XML Exception for " + filePath, exp);
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                }
            }

            return optStatus;
        }

        /// <summary>
        ///     Reads an object instance from an XML file.
        ///     <para>
        ///         Object type must have a parameterless constructor.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object to read from the file.
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path to read the object instance from.
        /// </param>
        /// <returns>
        ///     Returns a new instance of the object read from the XML file.
        /// </returns>
        public static T ReadXmlFile<T>(this string filePath) where T : new()
        {
            return ReadFromXmlFile<T>(filePath);
        }

        /// <summary>
        ///     Reads an object instance from an XML file.
        ///     <para>
        ///         Object type must have a parameterless constructor.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object to read from the file.
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path to read the object instance from.
        /// </param>
        /// <returns>
        ///     Returns a new instance of the object read from the XML file.
        /// </returns>
        public static T ReadFromXmlFile<T>(string filePath) where T : new()
        {
            TextReader reader = null;
            try
            {
                var serializer = new XmlSerializer(typeof(T));
                reader = new StreamReader(filePath);
                return (T)serializer.Deserialize(reader);
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
        }

        /// <summary>
        ///     Writes the given object instance to a Json file.
        ///     <para>
        ///         Object type must have a parameterless constructor.
        ///     </para>
        ///     <para>
        ///         Only Public properties and variables will be written to the file. These can be any type though, even other
        ///         classes.
        ///     </para>
        ///     <para>
        ///         If there are public properties/variables that you do not want written to the file, decorate them with the
        ///         [JsonIgnore] attribute.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object being written to the file.
        /// </typeparam>
        /// <param name="objectToWrite">
        ///     The object instance to write to the file.
        /// </param>
        /// <param name="filePath">
        ///     The file path to write the object instance to.
        /// </param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        /// <param name="jsonFormat">
        ///     The json format.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public static OperationStatus WriteJsonFile<T>(
            this T objectToWrite,
            string filePath,
            bool append = false,
            JsonFormatting jsonFormat = JsonFormatting.None) where T : new()
        {
            return WriteToJsonFile(filePath, objectToWrite, append, jsonFormat);
        }

        /// <summary>
        ///     Writes the given object instance to a Json file.
        ///     <para>
        ///         Object type must have a parameterless constructor.
        ///     </para>
        ///     <para>
        ///         Only Public properties and variables will be written to the file. These can be any type though, even other
        ///         classes.
        ///     </para>
        ///     <para>
        ///         If there are public properties/variables that you do not want written to the file, decorate them with the
        ///         [JsonIgnore] attribute.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object being written to the file.
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path to write the object instance to.
        /// </param>
        /// <param name="objectToWrite">
        ///     The object instance to write to the file.
        /// </param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        /// <param name="jsonFormat">
        ///     The json format.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public static OperationStatus WriteToJsonFile<T>(
            string filePath,
            T objectToWrite,
            bool append = false,
            JsonFormatting jsonFormat = JsonFormatting.None) where T : new()
        {
            var optStatus = new OperationStatus { Status = true };

            TextWriter writer = null;
            try
            {
                var thisFolder = filePath.GetFolder();

                if (!thisFolder.IsEmpty() && !Directory.Exists(thisFolder))
                {
                    Directory.CreateDirectory(thisFolder);
                }

                if (thisFolder.IsEmpty() || Directory.Exists(thisFolder))
                {
                    var contentsToWriteToFile = JsonConvert.SerializeObject(objectToWrite, jsonFormat.ToFormatting());
                    writer = new StreamWriter(filePath, append);
                    writer.Write(contentsToWriteToFile);
                }
                else
                {
                    optStatus.Message = "WriteToJsonFile: No Directory Found. " + filePath;
                    optStatus.Status = false;
                    Logger.Warn("WriteToJsonFile: No Directory Found. ".AddString(filePath));
                }
            }
            catch (Exception exp)
            {
                optStatus = OperationStatus.CreateFromException("save Json Exception for " + filePath, exp);
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                }

                // ((IDisposable)writer).Dispose();
            }

            return optStatus;
        }

        /// <summary>
        ///     Reads an object instance from an Json file.
        ///     <para>
        ///         Object type must have a parameterless constructor.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object to read from the file.
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path to read the object instance from.
        /// </param>
        /// <returns>
        ///     Returns a new instance of the object read from the Json file.
        /// </returns>
        public static T ReadJsonFile<T>(this string filePath) where T : new()
        {
            return ReadFromJsonFile<T>(filePath);
        }

        /// <summary>
        ///     Reads an object instance from an Json file.
        ///     <para>
        ///         Object type must have a parameterless constructor.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of object to read from the file.
        /// </typeparam>
        /// <param name="filePath">
        ///     The file path to read the object instance from.
        /// </param>
        /// <returns>
        ///     Returns a new instance of the object read from the Json file.
        /// </returns>
        public static T ReadFromJsonFile<T>(string filePath) where T : new()
        {
            TextReader reader = null;
            try
            {
                reader = new StreamReader(filePath);
                var fileContents = reader.ReadToEnd();
                return JsonConvert.DeserializeObject<T>(fileContents);
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
        }
    }
}