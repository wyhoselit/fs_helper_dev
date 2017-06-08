using System;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Foreshow.Helper.Model;
using log4net;
using NetSerializer;
using Newtonsoft.Json;

namespace Foreshow.Helper
{
    public static class SerializationExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public class Utf8StringWriter : StringWriter
        {
            //http://stackoverflow.com/questions/3862063/serializing-an-object-as-utf-8-xml-in-net
            public override Encoding Encoding { get { return Encoding.UTF8; } }
        }
        public static string ToXml<T>(this T value)
        {
            if (value == null)
            {
                return string.Empty;
            }
            try
            {
                var xmlserializer = new XmlSerializer(typeof(T));
                var stringWriter = new Utf8StringWriter();
                using (var writer = XmlWriter.Create(stringWriter))
                {
                    xmlserializer.Serialize(writer, value);
                    return stringWriter.ToString();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("ToXml Error.", ex);
                return null;
            }
        }

        public static byte[] ToSerializer(this object o)
        {
            if (!o.GetType().IsSerializable)
            {
                throw new ArgumentException(o.GetType() + " is not serializable");
            }

            try
            {
                var ser = new Serializer(new[] {o.GetType()});
                using (var ms = new MemoryStream())
                {
                    ser.Serialize(ms, o);
                    return ms.ToArray();
                }
            }
            catch (Exception e)
            {
                Logger.Error("ToSerializer Error.", e);
                return null;
            }
        }

        public static T FromSerializer<T>(this byte[] stream)
        {
            try
            {
                if (stream == null)
                {
                    return default(T);
                }
                var ser = new Serializer(new[] {typeof (T)});
                using (var ms = new MemoryStream(stream))
                {
                    return (T) ser.Deserialize(ms);
                }
            }
            catch (Exception e)
            {
                Logger.Error("FromSerializer Error.", e);
                return default(T);
            }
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
            //https://stackoverflow.com/questions/6569486/creating-a-copy-of-an-object-in-c-sharp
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
                return (T) oFormatter.Deserialize(oStream);
            }
        }

        public static byte[] Serialize(this object o)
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
                using (var memoryStream = new MemoryStream())
                {
                    binaryFormatter.Serialize(memoryStream, o);
                    var objectDataAsStrem = memoryStream.ToArray();
                    return objectDataAsStrem;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Object Serialize Error", exp);
                return null;
            }
        }

        public static T Deserialize<T>(this byte[] stream)
        {
            if (stream == null)
            {
                return default(T);
            }

            var binaryFormatter = new BinaryFormatter();
            try
            {
                using (var memoryStream = new MemoryStream(stream))
                {
                    var result = (T) binaryFormatter.Deserialize(memoryStream);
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
            var opStatus = new OperationStatus {Status = true};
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
                return (T) binaryFormatter.Deserialize(stream);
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
            var optStatus = new OperationStatus {Status = true};
            TextWriter writer = null;
            try
            {
                var thisFolder = filePath.GetFolder();

                if (!thisFolder.IsEmpty() && !Directory.Exists(thisFolder))
                {
                    Directory.CreateDirectory(thisFolder);
                }

                var serializer = new XmlSerializer(typeof (T));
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
                var serializer = new XmlSerializer(typeof (T));
                reader = new StreamReader(filePath);
                return (T) serializer.Deserialize(reader);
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
            var optStatus = new OperationStatus {Status = true};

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
                Logger.Error("WriteToJsonFile: Error", exp);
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

        public static OperationStatus SaveToFile(this string data, string path)
        {
            var optStatus = new OperationStatus { Status = true };
            try
            {
                File.WriteAllText(path , data);
                optStatus.Message = "Save to " + Path.GetFullPath(path);

            }
            catch (Exception exp)
            {
                Logger.Error("SaveToFile: Error", exp);
                return OperationStatus.CreateFromException("Cannot save to "+ Path.GetFullPath(path), exp);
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