// --------------------------------------------------------------------------------------------------------------------
// <copyright file="E8DSentDetail.cs" company="">
//   
// </copyright>
// <summary>
//   The e 8 d sent detail.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Every8d
{
    #region

    using System;
    using System.Linq;

    #endregion

    /// <summary>
    /// The e 8 d sent detail.
    /// </summary>
    public class E8DSentDetail
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="E8DSentDetail"/> class.
        /// </summary>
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

        /// <summary>
        /// Initializes a new instance of the <see cref="E8DSentDetail"/> class.
        /// </summary>
        /// <param name="sentResult">
        /// The sent result.
        /// </param>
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

        /// <summary>
        /// Gets or sets the credit.
        /// </summary>
        public double Credit { get; set; }

        /// <summary>
        /// Gets or sets the sended.
        /// </summary>
        public double Sended { get; set; }

        /// <summary>
        /// Gets or sets the cost.
        /// </summary>
        public double Cost { get; set; }

        /// <summary>
        /// Gets or sets the unsend.
        /// </summary>
        public double Unsend { get; set; }

        /// <summary>
        /// Gets or sets the batch id.
        /// </summary>
        public string BatchId { get; set; }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return string.Empty.Add("剩餘點數: " + Credit, "發送通數: " + Sended, "扣除點數: " + Cost, "未發送: " + Unsend, "識別代碼: " + BatchId);
        }
    }
}