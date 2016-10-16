using System;
using System.ComponentModel.DataAnnotations;

namespace FsHelper.Twm.Repository.Model
{
    public class TwmRepoConfig
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime UpdateOn { get; set; }
    }
}