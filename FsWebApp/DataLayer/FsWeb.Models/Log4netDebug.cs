namespace FsWeb.Models
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;

    #endregion

    public class Log4netDebug
    {
        [Key]
        public int Id { get; set; }

        public DateTime CurrentDateTime { get; set; }

        public string Level { get; set; }

        public string Logger { get; set; }

        public string Message { get; set; }
    }
}