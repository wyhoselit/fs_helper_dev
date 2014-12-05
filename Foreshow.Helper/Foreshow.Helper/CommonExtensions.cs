namespace Foreshow.Helper
{
    public static class CommonExtensions
    {
        //http://www.dailycoding.com/Posts/top_5_small_but_must_have_extension_methods.aspx
        public static bool IsNull(this object source)
        {
            return source == null;
        }

        public static bool IsNotNull(this object source)
        {
            return source != null;
        }

        //http://stackoverflow.com/questions/2961656/generic-tryparse

        public static T TryParse<T>(string value, TryParseHandler<T> handler) where T : struct
        {
            T result;
            return handler(value, out result) ? result : new T();
        }

        public delegate bool TryParseHandler<T>(string value, out T result);

    }

}