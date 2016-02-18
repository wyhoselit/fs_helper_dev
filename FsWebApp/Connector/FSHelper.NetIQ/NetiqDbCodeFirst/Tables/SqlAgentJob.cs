namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SqlAgentJob
    {
        [Key]
        public int job_id { get; set; }

        [Required]
        [StringLength(256)]
        public string job_name { get; set; }

        [Required]
        [StringLength(256)]
        public string job_type { get; set; }

        [StringLength(256)]
        public string subsystem { get; set; }

        [StringLength(256)]
        public string step1_command { get; set; }

        [StringLength(256)]
        public string step2_command { get; set; }

        [StringLength(256)]
        public string step3_command { get; set; }

        public string additional_parameters { get; set; }

        public int? retry_attempts { get; set; }

        public int? retry_interval { get; set; }

        public int? os_run_priority { get; set; }

        public int? freq_type { get; set; }

        public int? freq_interval { get; set; }

        public int? freq_subday_type { get; set; }

        public int? freq_subday_interval { get; set; }

        public int? freq_relative_interval { get; set; }

        public int? freq_recurrence_factor { get; set; }

        public int? active_start_date { get; set; }

        public int? active_end_date { get; set; }

        public int? active_start_time { get; set; }

        public int? active_end_time { get; set; }

        public int? is_task_util_ext { get; set; }

        public int? is_active { get; set; }

        [StringLength(128)]
        public string CurrentUser { get; set; }
    }
}
