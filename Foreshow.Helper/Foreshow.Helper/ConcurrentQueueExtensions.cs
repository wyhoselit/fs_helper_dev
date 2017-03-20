using System.Collections.Concurrent;

namespace Foreshow.Helper
{
    public static class ConcurrentQueueExtensions
    {
        public static void Clear<T>(this ConcurrentQueue<T> queue)
        {
            //https://social.msdn.microsoft.com/Forums/en-US/accf4254-ee81-4059-9251-619bc6bbeadf/clear-a-concurrentqueue?forum=rx
            T item;
            while (queue.TryDequeue(out item))
            {
                // do nothing
            }
        }
    }
}