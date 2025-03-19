using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ems_app.Controllers.User;
using System.Configuration;
using ems_app.Controllers;

namespace ems_app.modules.security
{
    public partial class TokenVerify : System.Web.UI.Page
    {
        public string username = "";
        public string pass = "";
        protected void Page_Load(object sender, EventArgs e) 
        {
            //string varToken = Page.RouteData.Values["token"] as string;
            string varToken = Request["token"];
            lblTokenVerify.Text = varToken;

            if (IsTokenValid(varToken))
            {
                Session["UserName"] = username;
                UserData userData = Controllers.User.GetUserDataByUserName(username, Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                Session["TempUserData"] = userData;
                Session["TokenStatus"] = true;
                FormsAuthentication.SetAuthCookie(username, true);
                //Response.Redirect("~/modules/security/ChangePassword.aspx");
                setTokenAsUsed(varToken, userData.UserID);
                Response.Redirect("~/modules/security/Login.aspx");
                return;
            }
            else
            {
                Response.Redirect("~/Down.htm");
                return;
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
            {
                SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
            }
        }
        public bool IsTokenValid(string token)
        {
            bool isValid = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("SELECT COUNT(1) FROM UserTokens WHERE Token = @Token AND Status = 1 AND ExpiryDate > GETDATE();", connection))
                    {
                        command.CommandType = CommandType.Text;
                        command.Parameters.Add(new SqlParameter("@Token", SqlDbType.VarChar, 256)).Value = token;
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        isValid = count > 0;
                        if (isValid) {
                            using (SqlCommand command2 = new SqlCommand("select u. username, u.Password from UserTokens ut inner join TBLUSERS u ON ut.userID = u.UserID where ut.token = @Token", connection)) {
                                command2.CommandType = CommandType.Text;
                                command2.Parameters.Add(new SqlParameter("@Token", SqlDbType.VarChar, 256)).Value = token;
                                using (SqlDataReader reader = command2.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        username = reader["Username"].ToString();
                                        pass = reader["Password"].ToString();
                                        pass = GlobalUtil.Decrypt(pass);
                                    }
                                }
                            }
                        }
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error validating token", ex);
            }
            return isValid;
        }

        public static void setTokenAsUsed(string token, int userid)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[UserTokens] SET Status = 0 WHERE Token = @token AND UserID = @userid", connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@token", token);
                    cmd.Parameters.AddWithValue("@userid", userid);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}