namespace FsWeb.Models
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;

    #endregion

    public class WebAppSetting
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Value { get; set; }

        public DateTime UpdateOn { get; set; }
    }
}