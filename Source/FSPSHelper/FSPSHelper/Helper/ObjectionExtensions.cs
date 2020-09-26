using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace FSPSHelper.Helper
{
    public static class ObjectionExtensions
    {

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
                          select new { sourceProperty = srcProp, targetProperty };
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
    }
}
