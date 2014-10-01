using System.IO;

namespace Foreshow.Helper
{
    public interface ICommonHelper
    {
        void CopyStream(Stream input, Stream output);
    }
}