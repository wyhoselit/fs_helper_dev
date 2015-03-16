#region

using System;
using System.Diagnostics;
using System.IO;

#endregion

namespace Foreshow.Helper
{
    public class CommonHelper : ICommonHelper
    {
        public long RunTime(Action methondToTime)
        {
            //http://stackoverflow.com/questions/18119018/how-to-use-stopwatch-multiple-times-in-c
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            methondToTime();
            stopWatch.Stop();
            return stopWatch.ElapsedMilliseconds;
        }

        public void CopyStream(Stream input, Stream output)
        {
            //http://stackoverflow.com/questions/864140/write-file-from-assembly-resource-stream-to-disk

            // Insert null checking here for production
            var buffer = new byte[8192];

            int bytesRead;
            while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                output.Write(buffer, 0, bytesRead);
            }
        }
    }
}