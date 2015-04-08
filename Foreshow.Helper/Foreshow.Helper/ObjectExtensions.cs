#region

using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using Foreshow.Helper.Model;
using log4net;
using Newtonsoft.Json;

#endregion

namespace Foreshow.Helper
{
    /// <summary>
    ///     Object Extensions
    /// </summary>
    public static class ObjectExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (ObjectExtensions));

        /// <summary>
        ///     This method clones all of the items and serializable properties of the current collection by
        ///     serializing the current object to memory, then deserializing it as a new object. This will
        ///     ensure that all references are cleaned up.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public static T CreateSerializedCopy<T>(this T oRecordToCopy)
        {
            // Exceptions are handled by the caller
            //http://stackoverflow.com/questions/8568073/make-new-object-from-another-object-without-change-in-new-one-when-i-changed-in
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
                return (T) (oFormatter.Deserialize(oStream));
            }
        }


        /// <summary>
        ///     Writes the given object instance to a binary file.
        ///     <para>Object type (and all child types) must be decorated with the [Serializable] attribute.</para>
        ///     <para>
        ///         To prevent a variable from being serialized, decorate it with the [NonSerialized] attribute; cannot be
        ///         applied to properties.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">The type of object being written to the Binary file.</typeparam>
        /// <param name="filePath">The file path to write the object instance to.</param>
        /// <param name="objectToWrite">The object instance to write to the Binary file.</param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        public static void WriteBinaryFile<T>(this T objectToWrite, string filePath, bool append = false)
        {
            WriteToBinaryFile(filePath, objectToWrite, append);
        }

        /// <summary>
        ///     Reads the binary file.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath">The file path.</param>
        /// <returns>T.</returns>
        public static T ReadBinaryFile<T>(this string filePath)
        {
            return ReadFromBinaryFile<T>(filePath);
        }

        //http://stackoverflow.com/questions/16352879/write-list-of-objects-to-a-file
        /// <summary>
        ///     Writes the given object instance to a binary file.
        ///     <para>Object type (and all child types) must be decorated with the [Serializable] attribute.</para>
        ///     <para>
        ///         To prevent a variable from being serialized, decorate it with the [NonSerialized] attribute; cannot be
        ///         applied to properties.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">The type of object being written to the XML file.</typeparam>
        /// <param name="filePath">The file path to write the object instance to.</param>
        /// <param name="objectToWrite">The object instance to write to the XML file.</param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        public static void WriteToBinaryFile<T>(string filePath, T objectToWrite, bool append = false)
        {
            using (Stream stream = File.Open(filePath, append ? FileMode.Append : FileMode.Create))
            {
                var binaryFormatter = new BinaryFormatter();
                binaryFormatter.Serialize(stream, objectToWrite);
            }
        }


        /// <summary>
        ///     Reads an object instance from a binary file.
        /// </summary>
        /// <typeparam name="T">The type of object to read from the XML.</typeparam>
        /// <param name="filePath">The file path to read the object instance from.</param>
        /// <returns>Returns a new instance of the object read from the binary file.</returns>
        public static T ReadFromBinaryFile<T>(string filePath)
        {
            //try
            //{
            using (Stream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                var binaryFormatter = new BinaryFormatter();
                stream.Position = 0;
                return (T) binaryFormatter.Deserialize(stream);
            }
            //}
            //catch (Exception exp)
            //{
            //    OperationStatus.CreateFromException("Error ReadFromBinaryFile  {0} ".FormatString(filePath), exp);
            //    //throw;
            //    return (T);
            //}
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
        ///     <para>Object type must have a parameterless constructor.</para>
        /// </summary>
        /// <typeparam name="T">The type of object being written to the file.</typeparam>
        /// <param name="filePath">The file path to write the object instance to.</param>
        /// <param name="objectToWrite">The object instance to write to the file.</param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        public static void WriteXmlFile<T>(this T objectToWrite, string filePath, bool append = false) where T : new()
        {
            WriteToXmlFile(filePath, objectToWrite, append);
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
        ///     <para>Object type must have a parameterless constructor.</para>
        /// </summary>
        /// <typeparam name="T">The type of object being written to the file.</typeparam>
        /// <param name="filePath">The file path to write the object instance to.</param>
        /// <param name="objectToWrite">The object instance to write to the file.</param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        public static void WriteToXmlFile<T>(string filePath, T objectToWrite, bool append = false) where T : new()
        {
            TextWriter writer = null;
            try
            {
                var serializer = new XmlSerializer(typeof (T));
                writer = new StreamWriter(filePath, append);
                serializer.Serialize(writer, objectToWrite);
            }
            finally
            {
                if (writer != null)
                    writer.Close();
            }
        }

        /// <summary>
        ///     Reads an object instance from an XML file.
        ///     <para>Object type must have a parameterless constructor.</para>
        /// </summary>
        /// <typeparam name="T">The type of object to read from the file.</typeparam>
        /// <param name="filePath">The file path to read the object instance from.</param>
        /// <returns>Returns a new instance of the object read from the XML file.</returns>
        public static T ReadXmlFile<T>(this string filePath) where T : new()
        {
            return ReadFromXmlFile<T>(filePath);
        }

        /// <summary>
        ///     Reads an object instance from an XML file.
        ///     <para>Object type must have a parameterless constructor.</para>
        /// </summary>
        /// <typeparam name="T">The type of object to read from the file.</typeparam>
        /// <param name="filePath">The file path to read the object instance from.</param>
        /// <returns>Returns a new instance of the object read from the XML file.</returns>
        public static T ReadFromXmlFile<T>(string filePath) where T : new()
        {
            TextReader reader = null;
            try
            {
                var serializer = new XmlSerializer(typeof (T));
                reader = new StreamReader(filePath);
                return (T) serializer.Deserialize(reader);
            }
            finally
            {
                if (reader != null)
                    reader.Close();
            }
        }

        /// <summary>
        ///     Writes the given object instance to a Json file.
        ///     <para>Object type must have a parameterless constructor.</para>
        ///     <para>
        ///         Only Public properties and variables will be written to the file. These can be any type though, even other
        ///         classes.
        ///     </para>
        ///     <para>
        ///         If there are public properties/variables that you do not want written to the file, decorate them with the
        ///         [JsonIgnore] attribute.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">The type of object being written to the file.</typeparam>
        /// <param name="objectToWrite">The object instance to write to the file.</param>
        /// <param name="filePath">The file path to write the object instance to.</param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        /// <param name="jsonFormat">The json format.</param>
        public static void WriteJsonFile<T>(this T objectToWrite, string filePath, bool append = false,
            JsonFormatting jsonFormat = JsonFormatting.None) where T : new()
        {
            WriteToJsonFile(filePath, objectToWrite, append, jsonFormat);
        }

        /// <summary>
        ///     Writes the given object instance to a Json file.
        ///     <para>Object type must have a parameterless constructor.</para>
        ///     <para>
        ///         Only Public properties and variables will be written to the file. These can be any type though, even other
        ///         classes.
        ///     </para>
        ///     <para>
        ///         If there are public properties/variables that you do not want written to the file, decorate them with the
        ///         [JsonIgnore] attribute.
        ///     </para>
        /// </summary>
        /// <typeparam name="T">The type of object being written to the file.</typeparam>
        /// <param name="filePath">The file path to write the object instance to.</param>
        /// <param name="objectToWrite">The object instance to write to the file.</param>
        /// <param name="append">
        ///     If false the file will be overwritten if it already exists. If true the contents will be appended
        ///     to the file.
        /// </param>
        /// <param name="jsonFormat">The json format.</param>
        public static void WriteToJsonFile<T>(string filePath, T objectToWrite, bool append = false,
            JsonFormatting jsonFormat = JsonFormatting.None) where T : new()
        {
            TextWriter writer = null;
            try
            {
                if (Directory.Exists(filePath.GetFolder()))
                {
                    var contentsToWriteToFile = JsonConvert.SerializeObject(objectToWrite, jsonFormat.ToFormatting());
                    writer = new StreamWriter(filePath, append);
                    writer.Write(contentsToWriteToFile);
                }
                else
                {
                    Logger.Warn("WriteToJsonFile: No Directory Found. ".AddString(
                        filePath
                        ));
                }
            }
            finally
            {
                if (writer != null)
                    writer.Close();
            }
        }

        /// <summary>
        ///     Reads an object instance from an Json file.
        ///     <para>Object type must have a parameterless constructor.</para>
        /// </summary>
        /// <typeparam name="T">The type of object to read from the file.</typeparam>
        /// <param name="filePath">The file path to read the object instance from.</param>
        /// <returns>Returns a new instance of the object read from the Json file.</returns>
        public static T ReadJsonFile<T>(this string filePath) where T : new()
        {
            return ReadFromJsonFile<T>(filePath);
        }

        /// <summary>
        ///     Reads an object instance from an Json file.
        ///     <para>Object type must have a parameterless constructor.</para>
        /// </summary>
        /// <typeparam name="T">The type of object to read from the file.</typeparam>
        /// <param name="filePath">The file path to read the object instance from.</param>
        /// <returns>Returns a new instance of the object read from the Json file.</returns>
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
                    reader.Close();
            }
        }
    }
}