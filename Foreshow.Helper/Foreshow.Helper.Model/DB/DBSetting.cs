namespace Foreshow.Helper.Model.DB
{
    public class DBSetting
    {
        public string DataSource { get; set; }

        public string Database { get; set; }

        public LoginType Auth { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }
    }

    public enum LoginType
    {
        //http://msdn.microsoft.com/en-us/library/ms219750.aspx
        //Microsoft.SqlServer.Smo
        WindowsUser =10,

        SqlLogin= 20,
        WebForm = 30 ,
        None = 40
    }

    public struct LoginTypeName
    {
        public LoginType AuthType;
        public string Caption;

        public LoginTypeName(LoginType authType, string caption)
        {
            AuthType = authType;
            Caption = caption;
        }

        public LoginType GetNumber()
        {
            return AuthType;
        }

        public override string ToString()
        {
            return Caption;
        }
    }

    public enum SqlAuthType
    {
        WindowsAccountAuth,
        SqlAccountAuth
    }

    public struct SqlAuthTypeName
    {
        public SqlAuthType AuthType;
        public string Caption;

        public SqlAuthTypeName(SqlAuthType authType, string caption)
        {
            AuthType = authType;
            Caption = caption;
        }

        public SqlAuthType GetNumber()
        {
            return AuthType;
        }

        public override string ToString()
        {
            return Caption;
        }
    }
}