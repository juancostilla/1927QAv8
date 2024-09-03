using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace ems_app.Controllers
{
    public class User
    {
        public static int CheckPassword(string user_name, string pwd)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckPassword] ('{user_name}','{pwd}');";
                    result = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }
        public static bool CheckChangedPassword(int user_id)
        {
            bool exists = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckPasswordChanged] ({user_id});";
                    exists = ((bool)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }
        public static string GetUser(string email)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand(string.Format("SELECT U.[UserName],U.[Password],C.College,R.RoleName FROM [dbo].[TBLUSERS] U LEFT JOIN LookupColleges C ON U.CollegeID = C.CollegeID LEFT OUTER JOIN ROLES R ON U.RoleID = R.RoleID WHERE U.[Email] = '{0}'", email), connection);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                connection.Open();
                var _body = "";
                var decryptedPwd = String.Empty;
                var siteName = String.Empty;
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decryptedPwd = GlobalUtil.Decrypt(row["Password"].ToString().Trim());
                        siteName = HttpContext.Current.Request.Url.Host;
                        _body += $"<p>College : {row["College"].ToString().Trim()}</p><p>Role : {row["RoleName"].ToString().Trim()}</p><p>Username : {row["UserName"].ToString().Trim()}</p><p>Password : {decryptedPwd}</p>";
                    }
                }
                _body += $"<br /> <a href='{siteName}/modules/security/Login.aspx'>Click here to Sign into MAP</a>";
                return _body;
            }
        }
    }
}