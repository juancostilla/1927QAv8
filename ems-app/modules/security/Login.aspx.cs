using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System.Configuration;
using static ems_app.Controllers.User;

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
                lblAppName.Text = GlobalUtil.ReadSetting("AppName");
                lblBussinesName.Text = GlobalUtil.ReadSetting("BusinessName");

                TextBox tb = (TextBox)Login1.FindControl("UserName");

                if (Request["username"] != null)
                {
                    tb.Text = Request["username"].ToString();
                    Page.Form.DefaultFocus = Login1.FindControl("Password").ClientID;
                }
                divForgotPassword.Visible = false;
                divNewUser.Visible = false;
            }
        }

        protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
        {
            string implementationDateString = ConfigurationManager.AppSettings["TwoFactorAuthImplementationDate"];
            var authUser = Controllers.User.CheckPassword(Login1.UserName, GlobalUtil.Encrypt(Login1.Password));
            if (authUser == 1)
            {
                Session["UserName"] = Login1.UserName;
                UserData userData = Controllers.User.GetUserDataByUserName(Login1.UserName, Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));

                if (userData != null)
                {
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
                Logger.LogException(null, $"The user {Login1.UserName} has tried to log in unsuccessfully", "Login failed. " + Logger.GetStandardErrorMessageEnding().ToString(), 2, 0, Convert.ToInt32(Session["UserID"]), null);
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
                    var _subject = "Recover your password";
                    var _body = Controllers.User.GetUser(rtbUsername.Text);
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

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            divForgotPassword.Visible = false;
            lblRememberPassword.Visible = false;
        }

        protected void btnForgotPassword_Click(object sender, EventArgs e)
        {
            divForgotPassword.Visible = true;
            divNewUser.Visible = false;
            rtbUsername.Text = "";
            rtbUsername.Focus();
        }

        protected void btnNewUser_Click(object sender, EventArgs e)
        {
            divNewUser.Visible = true;
            divForgotPassword.Visible = false;
            lblUserMessage.Text = "";
        }

        protected void btnCancelUser_Click(object sender, EventArgs e)
        {
            divNewUser.Visible = false;
            lblUserMessage.Text = "";
        }

        protected void btnRequestUser_Click(object sender, EventArgs e)
        {
            try
            {
                int exist = Convert.ToInt32(norco_db.CheckUserRequestByEmail(rtbEmail.Text));
                lblUserMessage.Style.Add("color", "#ff0000");
                if (exist == 1)
                {
                    lblUserMessage.Text = "Email already registered";
                }
                else
                {
                    norco_db.AddUserRequest("", GlobalUtil.Encrypt(rtPassword.Text), rtFirstName.Text, rtLastName.Text, rtbEmail.Text, Convert.ToInt32(ddlCollege.SelectedValue), false, "", Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                    lblUserMessage.Style.Add("color", "#00ff00");
                    lblUserMessage.Text = "User request success";
                    try
                    {
                        var _subject = "New User Request";
                        var _body = string.Format("User {0} has requested access for {1}.", rtFirstName.Text + ' ' + rtLastName.Text, GlobalUtil.ReadSetting("AppName"));
                        var _from = GlobalUtil.ReadSetting("SystemNotificationEmail"); ;
                        var _to = GlobalUtil.ReadSetting("NewRequestNotificationEmails");
                        var _isBodyHtml = true;
                        //var adminUsers = norco_db.GetAdminUsers(Convert.ToInt32(ddlCollege.SelectedValue));
                        //foreach (GetAdminUsersResult item in adminUsers)
                        //{
                        //    GlobalUtil.SendEmail(_subject, _body, _from, item.Email, _cc, _isBodyHtml);
                        //}
                        GlobalUtil.SendEmail(_subject, _body, _from, _to, _to, _isBodyHtml);
                    }
                    catch (Exception ex)
                    {
                        lblUserMessage.Text = ex.ToString();
                    }
                    rtFirstName.Text = "";
                    rtLastName.Text = "";
                    rtPassword.Text = "";
                    rtConfirmPassword.Text = "";
                    rtbEmail.Text = "";
                    ddlCollege.SelectedValue = "";
                }
                lblUserMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblUserMessage.Text = ex.ToString();
            }
        }

        private void CompleteLogin(UserData userData)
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
                Response.Redirect("~/modules/dashboard/SuperUser.aspx");
            }
            else
            {
                FormsAuthentication.RedirectFromLoginPage(userData.UserName, false);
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