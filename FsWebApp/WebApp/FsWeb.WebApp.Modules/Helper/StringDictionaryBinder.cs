using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Modules.Helper
{
    using Nancy;
    using Nancy.Extensions;
    using Nancy.ModelBinding;

    //http://stackoverflow.com/questions/30512109/model-binding-to-dictionarystring-string-in-nancy
    public class StringDictionaryBinder : IModelBinder
    {
        public object Bind(
            NancyContext context,
            Type modelType,
            object instance,
            BindingConfig configuration,
            params string[] blackList)
        {
            var result = (instance as Dictionary<string, string>) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            //https://gist.github.com/thecodejunkie/5521941
            IDictionary<string, string> model =GetDataFields(context);

            return model;
        }

        private IDictionary<string, string> GetDataFields(NancyContext context)
        {
            return Merge(new IDictionary<string, string>[]
            {
                ConvertDynamicDictionary(context.Request.Form), 
                ConvertDynamicDictionary(context.Request.Query), 
                ConvertDynamicDictionary(context.Parameters)
            });
        }

        private IDictionary<string, string> Merge(IDictionary<string, string>[] dictionaries)
        {
            var output =
                 new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

            foreach (var dictionary in dictionaries.Where(d => d != null))
            {
                foreach (var kvp in dictionary)
                {
                    if (!output.ContainsKey(kvp.Key))
                    {
                        output.Add(kvp.Key, 
                            Convert.ChangeType(kvp.Value, typeof(string)) as string
                            );
                    }
                }
            }

            return output;

        }

        private static IDictionary<string, string> ConvertDynamicDictionary(DynamicDictionary dictionary)
        {
            return dictionary.GetDynamicMemberNames().ToDictionary(
                    memberName => memberName,
                    memberName => (string)dictionary[memberName]);
        }

        public bool CanBind(Type modelType)
        {
            // http://stackoverflow.com/a/16956978/39605
            if (modelType.IsGenericType && modelType.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            {
                if (modelType.GetGenericArguments()[0] == typeof(string) &&
                    modelType.GetGenericArguments()[1] == typeof(string))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
