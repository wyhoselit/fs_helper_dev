using System;
using System.IO;

namespace Foreshow.Helper
{
    public interface ICommonHelper
    {
        long RunTime(Action methondToTime);

        void CopyStream(Stream input, Stream output);
    }
}