using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper.Communication.Every8d
{

    public class Every8DAccesser : IDisposable
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Every8dService.SMS _every8DService;
        private string _userId;
        private string _password;
        private Every8DAccesser(string userId, string password)
        {
            _userId = userId;
            _password = password;
            _every8DService = new Every8dService.SMS();
            GetConnection();
        }

        public static Every8DAccesser Access(string userId, string password)
        {
            

            Logger.Debug("Access Call with userId: "+ userId);
            return new Every8DAccesser(userId,password);
        }

        public string ProcessMessage { get; private set; }

        public string SessionKey { get; private set; }
        public string BatchId { get; private set; }
        public double Credit { get; private set; }

        /// <summary>
        /// 提供啟動連結服務，傳送簡訊前必須先取得取得SessionKey，
        /// 藉由此SessionKey進行後續簡訊傳送之服務，SessionKey有效期為單日，隔日即失效。
        /// 建議於完成傳送作業後，執行closeConnection以確保安全。
        /// </summary>
        /// <returns>OperationStatus.Status = true: 取得連線成功</returns>
        public OperationStatus GetConnection()
        {
            Logger.Debug("GetConnection: UserId :" + _userId);

            var optStatus = new OperationStatus {Status = false};
            try
            {
                var resultXml = _every8DService.getConnection(_userId, _password);
                Logger.Debug("GetConnection: return " +resultXml);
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
        /// SessionKey有效期為單日，隔日即失效。建議於完成傳送作業後，執行closeConnection以確保安全
        /// </summary>
        /// <returns>OperationStatus.Status true:關閉成功；false:關閉失敗</returns>
        public OperationStatus CloseConnection()
        {
            var optStatus = new OperationStatus { Status = false };
            try
            {
                var result = _every8DService.closeConnection(SessionKey);
                Logger.Debug("CloseConnection: result > " + result);
                if (result.StartsWith("-")) return optStatus;
                SessionKey = String.Empty;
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
        /// <param name="subject">簡訊主旨，主旨不會隨著簡訊內容發送出去。用以註記本次發送之用途。可傳入空字串。</param>
        /// <param name="content">簡訊發送內容</param>
        /// <param name="mobile">接收人之手機號碼。格式為: +886912345678或09123456789。多筆接收人時，請以半形逗點隔開( , )，如0912345678,0922333444。</param>
        /// <param name="sendTime">簡訊預定發送時間。-立即發送：請傳入空字串。-預約發送：請傳入預計發送時間，若傳送時間小於系統接單時間，將不予傳送。格式為YYYYMMDDhhmnss；例如:預約2009/01/31 15:30:00發送，則傳入20090131153000。若傳遞時間已逾現在之時間，將立即發送。</param>
        /// <returns>OperationStatus.Status true:傳送成功；false:傳送失敗</returns>

        public OperationStatus SendSms(string subject,
            string content, string mobile,
            string sendTime = "")
        {
            var optStatus = new OperationStatus {Status = false};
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
                        var checkDateTime = DateTime.ParseExact(sendTime,
                            "yyyyMMddHHmmss",
                            System.Globalization.CultureInfo.CurrentCulture);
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

                string result = _every8DService.sendSMS(SessionKey, subject, content, mobile, sendTime);
                if (!result.StartsWith("-"))
                {
                    /* 
					 * 傳送成功 回傳字串內容格式為：CREDIT,SENDED,COST,UNSEND,BATCH_ID，各值中間以逗號分隔。
					 * CREDIT：發送後剩餘點數。負值代表發送失敗，系統無法處理該命令
					 * SENDED：發送通數。
					 * COST：本次發送扣除點數
					 * UNSEND：無額度時發送的通數，當該值大於0而剩餘點數等於0時表示有部份的簡訊因無額度而無法被發送。
					 * BATCH_ID：批次識別代碼。為一唯一識別碼，可藉由本識別碼查詢發送狀態。格式範例：220478cc-8506-49b2-93b7-2505f651c12e
					 */
                    var resultList = result.Split(',').ToList();
                    Credit = Convert.ToDouble(resultList[0]);
                    BatchId = resultList[4];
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

        public OperationStatus GetCredit()
        {
            var optStatus = new OperationStatus {Status = false};
            try
            {
                string result = _every8DService.getCredit(SessionKey);
                if (!result.StartsWith("-"))
                {
                    Credit = Convert.ToDouble(result);
                    optStatus.Status = true;
                }
                else
                {
                    ProcessMessage = result;
                    optStatus.Message = ProcessMessage;
                }
            }
            catch (Exception exp)
            {
                ProcessMessage = exp.ToString();
                return OperationStatus.CreateFromException("GetCredit Error", exp);
            }

            return optStatus;
        }

        public bool IsConnected
        {
            get { return !SessionKey.IsEmpty(); }
            
        }

        public void Dispose()
        {
            CloseConnection();
        }
    }
}
