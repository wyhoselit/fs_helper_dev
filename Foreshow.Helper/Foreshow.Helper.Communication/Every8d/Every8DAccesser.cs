// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Every8DAccesser.cs" company="">
//   
// </copyright>
// <summary>
//   The every 8 d accesser.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Every8d
{
    #region

    using System;
    using System.Globalization;
    using System.Reflection;
    using System.Xml;

    using Foreshow.Helper.Communication.Every8dService;
    using Foreshow.Helper.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The every 8 d accesser.
    /// </summary>
    public class Every8DAccesser : IDisposable
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _every 8 d service.
        /// </summary>
        private readonly SMS _every8DService;

        /// <summary>
        /// The _password.
        /// </summary>
        private readonly string _password;

        /// <summary>
        /// The _user id.
        /// </summary>
        private readonly string _userId;

        /// <summary>
        /// Initializes a new instance of the <see cref="Every8DAccesser"/> class.
        /// </summary>
        /// <param name="userId">
        /// The user id.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        private Every8DAccesser(string userId, string password)
        {
            _userId = userId;
            _password = password;
            _every8DService = new SMS();
            GetConnection();
        }

        /// <summary>
        /// Gets the process message.
        /// </summary>
        public string ProcessMessage { get; private set; }

        /// <summary>
        /// Gets the session key.
        /// </summary>
        public string SessionKey { get; private set; }

        /// <summary>
        /// Gets the batch id.
        /// </summary>
        public string BatchId { get; private set; }

        /// <summary>
        /// Gets the credit.
        /// </summary>
        public double Credit { get; private set; }

        /// <summary>
        /// Gets a value indicating whether is connected.
        /// </summary>
        public bool IsConnected
        {
            get
            {
                return !SessionKey.IsEmpty();
            }
        }

        /// <summary>
        /// The dispose.
        /// </summary>
        public void Dispose()
        {
            CloseConnection();
        }

        /// <summary>
        /// The access.
        /// </summary>
        /// <param name="userId">
        /// The user id.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        /// <returns>
        /// The <see cref="Every8DAccesser"/>.
        /// </returns>
        public static Every8DAccesser Access(string userId, string password)
        {
            Logger.Debug("Access Call with userId: " + userId);
            return new Every8DAccesser(userId, password);
        }

        /// <summary>
        ///     提供啟動連結服務，傳送簡訊前必須先取得取得SessionKey，
        ///     藉由此SessionKey進行後續簡訊傳送之服務，SessionKey有效期為單日，隔日即失效。
        ///     建議於完成傳送作業後，執行closeConnection以確保安全。
        /// </summary>
        /// <returns>OperationStatus.Status = true: 取得連線成功</returns>
        public OperationStatus GetConnection()
        {
            Logger.Debug("GetConnection: UserId :" + _userId);

            var optStatus = new OperationStatus { Status = false };
            try
            {
                var resultXml = _every8DService.getConnection(_userId, _password);
                Logger.Debug("GetConnection: return " + resultXml);
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(resultXml);
                var returnCode = xmlDoc.GetXmlInnerTextInt("/SMS/GET_CONNECTION/CODE");
                Logger.Debug("GetConnection: returnCode : " + returnCode);

                ProcessMessage = xmlDoc.GetXmlInnerText("/SMS/GET_CONNECTION/DESCRIPTION");
                Logger.Debug("GetConnection: ProcessMessage : " + ProcessMessage);
                if (returnCode == 0)
                {
                    SessionKey = xmlDoc.GetXmlInnerText("/SMS/GET_CONNECTION/SESSION_KEY");
                    Logger.Debug("GetConnection: SessionKey: " + SessionKey);
                    optStatus.Status = true;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Every8d Connect exception", exp);
                ProcessMessage = exp.ToString();
                return OperationStatus.CreateFromException("Every8d Connection Exception occur", exp);
            }

            if (!IsConnected)
            {
                throw new Exception("Everybody Connect Error " + ProcessMessage);
            }

            return optStatus;
        }

        /// <summary>
        ///     SessionKey有效期為單日，隔日即失效。建議於完成傳送作業後，執行closeConnection以確保安全
        /// </summary>
        /// <returns>OperationStatus.Status true:關閉成功；false:關閉失敗</returns>
        public OperationStatus CloseConnection()
        {
            var optStatus = new OperationStatus { Status = false };
            try
            {
                var result = _every8DService.closeConnection(SessionKey);
                Logger.Debug("CloseConnection: result > " + result);
                if (result.StartsWith("-"))
                {
                    return optStatus;
                }

                SessionKey = string.Empty;
                optStatus.Status = true;
                return optStatus;
            }
            catch (Exception exp)
            {
                ProcessMessage = exp.ToString();
                Logger.Error("CloseConnection Error", exp);
                return OperationStatus.CreateFromException("Every8d Close Connection Exception", exp);
            }
        }

        /// <summary>
        /// 傳送簡訊
        /// </summary>
        /// <param name="subject">
        /// 簡訊主旨，主旨不會隨著簡訊內容發送出去。用以註記本次發送之用途。可傳入空字串。
        /// </param>
        /// <param name="content">
        /// 簡訊發送內容
        /// </param>
        /// <param name="mobile">
        /// 接收人之手機號碼。格式為: +886912345678或09123456789。多筆接收人時，請以半形逗點隔開( , )，如0912345678,0922333444。
        /// </param>
        /// <param name="sendTime">
        /// 簡訊預定發送時間。-立即發送：請傳入空字串。-預約發送：請傳入預計發送時間，若傳送時間小於系統接單時間，將不予傳送。格式為YYYYMMDDhhmnss；例如:預約2009/01/31
        ///     15:30:00發送，則傳入20090131153000。若傳遞時間已逾現在之時間，將立即發送。
        /// </param>
        /// <returns>
        /// OperationStatus.Status true:傳送成功；false:傳送失敗
        /// </returns>
        public OperationStatus SendSms(string subject, string content, string mobile, string sendTime = "")
        {
            var optStatus = new OperationStatus { Status = false };
            if (!IsConnected)
            {
                GetConnection();
            }

            try
            {
                if (!sendTime.IsEmpty())
                {
                    try
                    {
                        var checkDateTime = DateTime.ParseExact(sendTime, "yyyyMMddHHmmss", CultureInfo.CurrentCulture);
                        if (!sendTime.Equals(checkDateTime.ToString("yyyyMMddHHmmss")))
                        {
                            ProcessMessage = "傳送時間格式錯誤";
                            optStatus.Message = ProcessMessage;
                            return optStatus;
                        }
                    }
                    catch (Exception exp)
                    {
                        ProcessMessage = "傳送時間格式錯誤";
                        return OperationStatus.CreateFromException("SendSMS Error " + ProcessMessage, exp);
                    }
                }

                var result = _every8DService.sendSMS(SessionKey, subject, content, mobile, sendTime);
                if (!result.StartsWith("-"))
                {
                    var e8DSentDetail = new E8DSentDetail(result);
                    optStatus.Data = e8DSentDetail;

                    Credit = e8DSentDetail.Credit;
                    BatchId = e8DSentDetail.BatchId;
                    optStatus.Status = true;
                }
                else
                {
                    ProcessMessage = result;
                    optStatus.Message = ProcessMessage;
                }

                return optStatus;
            }
            catch (Exception exp)
            {
                ProcessMessage = exp.ToString();
                return OperationStatus.CreateFromException("sendMessage Error", exp);
            }
        }

        /// <summary>
        /// The get credit.
        /// </summary>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public double GetCredit()
        {
            Credit = -1;
            try
            {
                var result = _every8DService.getCredit(SessionKey);
                if (!result.StartsWith("-"))
                {
                    Credit = Convert.ToDouble(result);
                    return Credit;
                }

                Logger.Info("GetCredit Error: " + result);
                ProcessMessage = result;
            }
            catch (Exception exp)
            {
                Logger.Error("GetCredit Error", exp);
                ProcessMessage = exp.ToString();
            }

            return Credit;
        }
    }
}