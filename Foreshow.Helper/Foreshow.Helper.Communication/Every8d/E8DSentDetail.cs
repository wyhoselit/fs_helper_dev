#region

using System;
using System.Linq;

#endregion

namespace Foreshow.Helper.Communication.Every8d
{
    public class E8DSentDetail
    {
        public E8DSentDetail()
        {
            /* 
            * 傳送成功 回傳字串內容格式為：CREDIT,SENDED,COST,UNSEND,BATCH_ID，各值中間以逗號分隔。
            * CREDIT：發送後剩餘點數。負值代表發送失敗，系統無法處理該命令
            * SENDED：發送通數。
            * COST：本次發送扣除點數
            * UNSEND：無額度時發送的通數，當該值大於0而剩餘點數等於0時表示有部份的簡訊因無額度而無法被發送。
            * BATCH_ID：批次識別代碼。為一唯一識別碼，可藉由本識別碼查詢發送狀態。格式範例：220478cc-8506-49b2-93b7-2505f651c12e
             * "77.0,1,1.0,0,aa786729-5a15-4425-88bc-5aaab96331d1"
            */
        }

        public E8DSentDetail(string sentResult)
        {
            var result = sentResult.Split(',').ToList();
            if (result.Count == 5)
            {
                Credit = Convert.ToDouble(result[0]);
                Sended = Convert.ToDouble(result[1]);
                Cost = Convert.ToDouble(result[2]);
                Unsend = Convert.ToDouble(result[3]);
                BatchId = result[4];
            }
        }

        public double Credit { get; set; }
        public double Sended { get; set; }
        public double Cost { get; set; }
        public double Unsend { get; set; }
        public string BatchId { get; set; }

        public override string ToString()
        {
            return "".Add(
                "剩餘點數: " + Credit,
                "發送通數: " + Sended,
                "扣除點數: " + Cost,
                "未發送: " + Unsend,
                "識別代碼: " + BatchId
                );
        }
    }
}