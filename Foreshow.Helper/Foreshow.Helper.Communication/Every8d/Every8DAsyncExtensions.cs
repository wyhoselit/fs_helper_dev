// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Every8DAsyncExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The every 8 d async extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Every8d
{
    #region

    using System.Threading.Tasks;

    #endregion

    /// <summary>
    /// The every 8 d async extensions.
    /// </summary>
    public static class Every8DAsyncExtensions
    {
        /// <summary>
        /// The send sms async.
        /// </summary>
        /// <param name="every8DAccesser">
        /// The every 8 d accesser.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="content">
        /// The content.
        /// </param>
        /// <param name="mobile">
        /// The mobile.
        /// </param>
        /// <param name="sendTime">
        /// The send time.
        /// </param>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendSmsAsync(
            this Every8DAccesser every8DAccesser, 
            string subject, 
            string content, 
            string mobile, 
            string sendTime = "")
        {
            return Task.Run(() => every8DAccesser.SendSms(subject, content, mobile, sendTime));
        }
    }
}