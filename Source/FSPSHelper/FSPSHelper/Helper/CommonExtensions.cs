using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;

namespace FSPSHelper.Helper
{
    public static class CommonExtensions
    {
        public static bool IsNull(this object source)
        {
            return source == null;
        }

        public static bool IsNotNull(this object source)
        {
            return source != null;
        }
        public static ExpandoObject ToExpandoObject(this object value)
        {
            IDictionary<string, object> expando = new ExpandoObject();

            foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(value.GetType()))
            {
                expando.Add(property.Name, property.GetValue(value));
            }


            return expando as ExpandoObject;
        }

        public static object GetProperty(this ExpandoObject expandoObject, string property)
        {

            var comparer = StringComparer.OrdinalIgnoreCase;

            var dict = new Dictionary<string,object>(expandoObject, comparer);

            if (dict.ContainsKey(property))
            {
                return dict[property];
            }
            else
            {
                return null;
            }
        }
    }
}