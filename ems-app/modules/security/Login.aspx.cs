using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System.Configuration;
using static ems_app.Controllers.User;
using Telerik.Web.UI;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Diagnostics;
using ems_app.modules.popups;
using System.Net.Mail;

namespace ems_app.modules.users
{
    public partial class Login : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        protected void Page_Init(object sender, EventArgs e)
        {

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Remove(".ASPXAUTH");
            Session.Remove("ASP.NET_SessionId");
            Session.Remove("_csrf");

            if (!IsPostBack)
            {
                this.Page.Title = GlobalUtil.ReadSetting("AppName");
                //lblAppName.Text = GlobalUtil.ReadSetting("AppName");
                lblBussinesName.Text = GlobalUtil.ReadSetting("BusinessName");

                TextBox tb = (TextBox)Login1.FindControl("UserName");

                if (Request["username"] != null)
                {
                    tb.Text = Request["username"].ToString();
                    Page.Form.DefaultFocus = Login1.FindControl("Password").ClientID;
                }
                divForgotPassword.Visible = false;

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "cleanPage1", "cleanPage();", true);

                modalMultipleAccount.Visible = true;

            }


        }

        protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
        {
            string implementationDateString = ConfigurationManager.AppSettings["TwoFactorAuthImplementationDate"];

            string  userNameVal = "";
            var authUser = 0;
            if (isValidEmail(Login1.UserName))
            {
                userNameVal = Controllers.User.CheckPasswordByEmail(Login1.UserName, GlobalUtil.Encrypt(Login1.Password));
                if (userNameVal == "-1")
                {
                    authUser = -1;
                }
                else
                {
                    authUser = 1;
                }
            }
            if (userNameVal == "-2")
            {
                e.Authenticated = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "openModalMultipleAccount();", true);
            }
            else
            {
                if (authUser == 0)
                {
                    userNameVal = Login1.UserName;
                    authUser = Controllers.User.CheckPassword(userNameVal, GlobalUtil.Encrypt(Login1.Password));
                }
                if (authUser == 1)
                {
                    Session["UserName"] = userNameVal;
                    UserData userData = Controllers.User.GetUserDataByUserName(userNameVal, Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));

                    if (userData != null)
                    {
                        // 1698 - if site is down, and user does not have system maintenance access, redirect to maintenance page
                        if (Setting.GetSiteDown())
                        {
                            if (!userData.SystemMaintenanceAccess)
                            {
                                Response.Redirect("~/under-maintenance.html");
                            }
                        }

                        bool enable2FATestingMode = bool.Parse(ConfigurationManager.AppSettings["Enable2FATestingMode"] ?? "false");
                        DateTime.TryParse(implementationDateString, out DateTime implementationDate);

                        if ((enable2FATestingMode && (userData.Enable2FAForTesting ?? false)) || DateTime.Now >= implementationDate)
                        {
                            if ((userData.TwoFactorRememberThisDevice ?? false) && UserDeviceRecognized(userData))
                            {
                                CompleteLogin(userData);
                                return;
                            }

                            Session["TempUserData"] = userData;
                            if (!userData.TwoFactorAuthentication && userData.TwoFactorAuthenticationMethodID != TwoFactorAuthentication.TwoFactorAuthenticationMethod.AccountRecovery)
                            {
                                Response.Redirect("~/modules/security/SetupTwoFactor.aspx");
                                return;
                            }
                            else
                            {
                                Response.Redirect("~/modules/security/TwoFactorVerify.aspx");
                                return;
                            }
                        }
                        CompleteLogin(userData);
                    }
                    else
                    {
                        Login1.FailureText = "User not found.";
                    }
                }
                else
                {
                    if (authUser == -1)
                    {
                        Login1.FailureText = Resources.Messages.InvalidCredentials;
                    }
                    else
                    {
                        Login1.FailureText = "<a href='mailto:mapadmin@mappingarticulatedpathways.org' style='font-weight:normal;color:darkblue !important;'>Your account has been deactivated. If you feel this is an error, please contact MAP Support.</a>";
                    }
                    Logger.LogException(null, $"The user {userNameVal} has tried to log in unsuccessfully", "Login failed. " + Logger.GetStandardErrorMessageEnding().ToString(), 1, 0, Convert.ToInt32(Session["UserID"]), "Login", null);
                }
            }
        }

        public bool isValidEmail(string email)
        {
            try
            {
                var address = new MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }
        protected void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                var getPwd = norco_db.RememberPasswordByEmail(rtbUsername.Text);
                var pwd = "";
                lblRememberPassword.Style.Add("color", "#ff0000");
                foreach (RememberPasswordByEmailResult item in getPwd)
                {
                    pwd = item.Password;
                }
                if (pwd == "NotFound")
                {
                    lblRememberPassword.Text = "Email not found in database.";
                }
                else
                {
                    var decryptedPwd = GlobalUtil.Decrypt(pwd);
                    //var _subject = "Recover your password";
                    var _subject = "MAP Account Recovery Information";

                    //var _body = Controllers.User.GetUser(rtbUsername.Text);
                    var _body = GetEmailBody_Password(rtbUsername.Text);
                    
                    var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
                    var _to = rtbUsername.Text;
                    var _cc = GlobalUtil.ReadSetting("SystemNotificationEmail");
                    var _isBodyHtml = true;
                    if (GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml))
                    {
                        lblRememberPassword.Text = string.Format("<p>Your password has been successfully sent to {0}</p>", rtbUsername.Text.ToString());
                        lblRememberPassword.Style.Add("color", "#000000");
                    }
                    else
                    {
                        lblRememberPassword.Text = "<p>There was a problem sending the email.</p>";
                        lblRememberPassword.Style.Add("color", "red");
                    }
                    lblRememberPassword.Style.Add("font-weight", "bold");
                    lblRememberPassword.Style.Add("width", "100% !important");
                    lblRememberPassword.Style.Add("display", "flex");
                }
            }
            catch (Exception ex)
            {
                lblRememberPassword.Text = ex.ToString();
            }
            lblRememberPassword.Visible = true;
        }
        //private string GetEmailBody_Password(string txtEmail)
        //{
        //    using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        SqlCommand command = new SqlCommand(string.Format("SELECT U.[UserName],U.[Password],C.College,R.RoleName FROM [dbo].[TBLUSERS] U LEFT JOIN LookupColleges C ON U.CollegeID = C.CollegeID LEFT OUTER JOIN ROLES R ON U.RoleID = R.RoleID WHERE U.[Email] = '{0}'", txtEmail), connection);
        //        SqlDataAdapter adapter = new SqlDataAdapter();
        //        adapter.SelectCommand = command;
        //        connection.Open();
        //        var _body = "";
        //        var decryptedPwd = String.Empty;
        //        var siteName = String.Empty;
        //        DataTable dt = new DataTable();
        //        adapter.Fill(dt);
        //        if (dt.Rows.Count > 0)
        //        {
        //            foreach (DataRow row in dt.Rows)
        //            {
        //                decryptedPwd = GlobalUtil.Decrypt(row["Password"].ToString().Trim());
        //                siteName = HttpContext.Current.Request.Url.Host;
        //                _body += $"<p>College : {row["College"].ToString().Trim()}</p><p>Role : {row["RoleName"].ToString().Trim()}</p><p>Username : {row["UserName"].ToString().Trim()}</p><p>Password : {decryptedPwd}</p>";
        //            }
        //        }
        //        _body += $"<br /> <a href='{siteName}/modules/security/Login.aspx'>Click here to Sign into MAP</a>";
        //        return _body;
        //    }





        //    ////var _body = "";
        //    //var firstName = rtFirstName.Text.Trim();
        //    //var lastName = rtLastName.Text.Trim();
        //    //var userName = rtUserName.Text.Trim();
        //    //var decryptedPwd = userPasswordValue;
        //    //var siteName = HttpContext.Current.Request.Url.Host;
        //    ////var siteName = HttpContext.Current.Request.Url.Host + ":" + HttpContext.Current.Request.Url.Port;
        //    //var college = Session["College"].ToString().Trim();
        //    //var roleName = rcbRoles.Text.Trim();

        //    //// Added by P.BERNAL on 12/10/2024: Updated email body format to match the new design, including all data in the ticket 1559 and a new text.
        //    //_body += $"<p>Dear {firstName + " " + lastName},</p>";
        //    //_body += "<p>Here's your account information for the Mapping Articulated Pathways (MAP) Platform:</p>";
        //    //_body += $"<p>College: {college}</p>";
        //    //_body += $"<p>Role: {roleName}</p>";
        //    //_body += $"<p>Username: {userName}</p>";
        //    //_body += $"<p>Temporary password: {decryptPWD}</p>";
        //    //_body += $"<p>To set up your password and access your account, please log in to: <a href='{siteName}/modules/security/Login.aspx'>Click here to Sign into MAP</a></p>";
        //    //return _body;
        //}

        private string GetEmailBody_Password(string txtEmail)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string query = "SELECT U.[UserName], U.[Password], C.College, R.RoleName, U.FirstName, U.LastName " +
                               "FROM [dbo].[TBLUSERS] U " +
                               "LEFT JOIN LookupColleges C ON U.CollegeID = C.CollegeID " +
                               "LEFT OUTER JOIN ROLES R ON U.RoleID = R.RoleID " +
                               "WHERE U.[Email] = @Email";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", txtEmail);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                var _body = "";

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows) {
                        //DataRow row = dt.Rows[0];
                        string decryptedPwd = GlobalUtil.Decrypt(row["Password"].ToString().Trim());
                        //string siteName = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                        string siteName = HttpContext.Current.Request.Url.Host;
                        _body += $"<p>Dear {row["FirstName"].ToString().Trim() + " " + row["LastName"].ToString().Trim()},</p>";
                        _body += $"<p>We received your request for account recovery. Here’s the information you’ll need to reset your password:</p>";
                        _body += $"<p><strong>College:</strong> {row["College"].ToString().Trim()} | <strong>Role(s):</strong> {row["RoleName"].ToString().Trim()} | <strong>Username:</strong> {row["UserName"].ToString().Trim()} | <strong>Password:</strong> {decryptedPwd}</p>";
                        _body += $"<p>To reset your password, please log in, click on the menu in the top-left corner and go to your Settings, then profile: <a href='{siteName}/modules/security/Login.aspx'>Click here to Sign into MAP</a></p>";
                        _body += $"<p>If you need any assistance, our support team is here to help:<br />Chelsea.marada@theinfotechpartners.com</p>";
                    }
                }

                return _body.ToString();
            }
        }



        protected void btnCancel_Click(object sender, EventArgs e)
        {
            divForgotPassword.Visible = false;
            lblRememberPassword.Visible = false;
        }

        protected void btnForgotPassword_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "cleanPage1", "cleanPage();", true);
            divForgotPassword.Visible = true;
            rtbUsername.Text = "";
            rtbUsername.Focus();
        }

        protected void btnNewUser_Click(object sender, EventArgs e)
        {
            var url = ResolveUrl("~/modules/popups/RequestAccount.aspx");
            RadWindowManager1.Windows.Add(GlobalUtil.CreateRadWindow(url, true, true, false, 700, 750));
        }

        private void CompleteLogin(UserData userData)
        {
            // Check for TOS Flag
            if (userData.AcceptedTOS == false)
            {
                Session["TempUserData"] = userData;
                Response.Redirect("~/modules/security/TOS.aspx", false);
            }
            else
            {
                Session["TempUserData"] = null;
                SessionManager.InitializeUserSession(userData);
                Logger.LogException(null,
                    $"The User {userData.UserName} has been logged into the System successfully.",
                    "Login successfully. " + Logger.GetStandardErrorMessageEnding().ToString(),
                    2,
                    0,
                    userData.UserID,
                    null);

                if (userData.SuperUser || userData.DistrictAdministrator)
                {
                    FormsAuthentication.SetAuthCookie(userData.UserName, false);
                    Response.Redirect("~/modules/dashboard/SuperUser.aspx", false);
                }
                else
                {
                    FormsAuthentication.RedirectFromLoginPage(userData.UserName, false);
                }
            }
        }

        private bool UserDeviceRecognized(UserData userData)
        {
            var cookie = Security.CookieHelper.GetCookie(TwoFactorAuthentication.GetRememberThisDeviceCookieName(userData.UserID));

            if (cookie != null)
            {
                var token = cookie.Value;
                var tokenValidated = TwoFactorAuthentication.ValidateUserTwoFactorToken(userData.UserID, token,
                    TwoFactorAuthentication.TwoFactorTokenPurpose.RememberThisDevice);

                if (tokenValidated)
                {
                    return true;
                }

            }
            return false;
        }
    }
}
