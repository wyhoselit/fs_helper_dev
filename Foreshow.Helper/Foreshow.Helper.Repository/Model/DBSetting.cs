namespace Foreshow.Helper.Repository.Model
{
    public class DbSetting
    {
        public DbSetting()
        {
            DataSource = ".";
            IntegratedSecuity = true;
        }
        public string DataSource { get; set; }

        public string Database { get; set; }

        public bool IntegratedSecuity { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }
    }

}