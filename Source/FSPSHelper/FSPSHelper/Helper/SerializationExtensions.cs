using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml.Serialization;
using FSPSHelper.Model;
using Newtonsoft.Json;

namespace FSPSHelper.Helper
{
    public static class SerializationExtensions
    {
        public static OperationStatus WriteBinaryFile<T>(this T objectToWrite, string filePath, bool append = false)
        {
            return WriteToBinaryFile(filePath, objectToWrite, append);
        }

        public static T ReadBinaryFile<T>(this string filePath)
        {
            return ReadFromBinaryFile<T>(filePath);
        }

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
            catch (Exception e)
            {
                opStatus = OperationStatus.CreateFromException("save Binary File Exception for " + filePath, e);
                Console.WriteLine($"save Binary File Exception for {filePath}");
            }

            return opStatus;
        }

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

        public static OperationStatus WriteXmlFile<T>(this T objectToWrite, string filePath, bool append = false)
            where T : new()
        {
            return WriteToXmlFile(filePath, objectToWrite, append);
        }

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

        public static OperationStatus WriteJsonFile<T>(
            this T objectToWrite,
            string filePath,
            bool append = false,
            JsonFormatting jsonFormat = JsonFormatting.None) where T : new()
        {
            return WriteToJsonFile(filePath, objectToWrite, append, jsonFormat);
        }

        public static OperationStatus WriteToJsonFile<T>(
            this string filePath,
            T objectToWrite,
            bool append = false,
            JsonFormatting jsonFormat = JsonFormatting.None) where T : new()
        {
            var optStatus = new OperationStatus {Status = true};

            if (objectToWrite.IsNull() || filePath.IsEmpty())
            {
                Console.WriteLine($"WriteToJsonFile: object or path is null filepath: {filePath}");
                Console.WriteLine(objectToWrite);
                optStatus.Status = false;
                optStatus.Message = "object or filepath is null";
                return optStatus;
            }

            TextWriter writer = null;
            try
            {
                var thisFolder = filePath.GetFolder();
                var thisFile = filePath.GetFilename().GetFileNameSafe();
                if (!thisFolder.IsEmpty() && !Directory.Exists(thisFolder))
                {
                    Directory.CreateDirectory(thisFolder);
                }

                if (thisFolder.IsEmpty() || Directory.Exists(thisFolder))
                {
                    var contentsToWriteToFile = JsonConvert.SerializeObject(objectToWrite, jsonFormat.ToFormatting());
                    var writeFile = Path.Combine(thisFolder, thisFile);

                    writer = new StreamWriter(writeFile, append);
                    writer.Write(contentsToWriteToFile);
                    Console.WriteLine($"WriteToJsonFile: save to {writeFile}");
                }
                else
                {
                    optStatus.Message = "WriteToJsonFile: No Directory Found. " + filePath;
                    optStatus.Status = false;
                    Console.WriteLine($"WriteToJsonFile: No Directory Found. {filePath}");
                }
            }
            catch (Exception e)
            {
                optStatus = OperationStatus.CreateFromException("save Json Exception for " + filePath, e);
                Console.WriteLine($"WriteToJsonFile: Error save to {filePath}");
                Console.WriteLine(e);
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
            var optStatus = new OperationStatus {Status = true};
            try
            {
                File.WriteAllText(path, data);
                optStatus.Message = "Save to " + Path.GetFullPath(path);
            }
            catch (Exception e)
            {
                Console.WriteLine($"SaveToFile: {path} Error");
                Console.WriteLine(e);
                return OperationStatus.CreateFromException("Cannot save to " + Path.GetFullPath(path), e);
            }

            return optStatus;
        }

        public static T ReadJsonFile<T>(this string filePath) where T : new()
        {
            return ReadFromJsonFile<T>(filePath);
        }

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

        public class Utf8StringWriter : StringWriter
        {
            //http://stackoverflow.com/questions/3862063/serializing-an-object-as-utf-8-xml-in-net
            public override Encoding Encoding => Encoding.UTF8;
        }
    }
}