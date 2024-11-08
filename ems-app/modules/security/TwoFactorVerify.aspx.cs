using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using static ems_app.Controllers.User;

namespace ems_app.modules.users
{
    public partial class TwoFactorVerify: System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserName"] == null || Session["TempUserData"] == null)
                {
                    Response.Redirect("~/modules/security/Login.aspx");
                    return;
                }
            }
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["TempUserData"] != null)
                {
                    var userData = Session["TempUserData"] as UserData;
                    if (userData != null)
                    {
                        bool validated = false;
                        if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.AuthenticatorApp)
                        {
                            string secretKey = TwoFactorAuthentication.DecryptTwoFactorValue(userData.TwoFactorSecretKey);
                            validated = TwoFactorAuthentication.VerifyTotpCode(secretKey, rtbVerifictionCode.Text);
                        }
                        else if (userData.TwoFactorAuthenticationMethodID == TwoFactorAuthentication.TwoFactorAuthenticationMethod.Email)
                        {
                            validated = TwoFactorAuthentication.VerifyOneTimePasscode(userData.UserID, rtbVerifictionCode.Text);
                        }

                        if (validated)
                        {
                            if (chkRememberThisDevice.Checked)
                            {
                                StoreUserTwoFactorCookie(userData);
                            }
                            CompleteLogin(userData);
                        }
                        else
                        {
                            lblResult.Visible = true;
                            lblResult.Text = "Invalid code. Please try again.";
                        }
                    }
                }
                else
                {
                    lblResult.Visible = true;
                    lblResult.Text = "We were unable to verify your account. Please return to the login page and log in again.";
                }
            }
            catch (Exception ex)
            {
                var userMessage = "An error occurred while verifying the two-factor authentication code. " + Logger.GetStandardErrorMessageEnding();
                Logger.LogException(ex, userMessage, null, 1, 0, 0);
                lblResult.Visible = true;
                lblResult.Text = userMessage;
            }
        }

        private void StoreUserTwoFactorCookie(UserData userData)
        {
            if (userData != null)
            {
                const int expirationNumberOfDays = 30;
                // create a token and store it in the database
                var token = TwoFactorAuthentication.CreateRememberThisDeviceToken(userData.UserID);

                // determine whether the cookie should be secure
                bool isSecure = Request.IsSecureConnection;

                // store the token in a cookie with recommended security settings
                var expirationDate = DateTime.Now.AddDays(expirationNumberOfDays);
                Security.CookieHelper.SetCookie(TwoFactorAuthentication.GetRememberThisDeviceCookieName(userData.UserID), token, expirationDate, 
                    httpOnly:true, secure:isSecure, sameSite:Security.CookieHelper.SameSiteMode.Strict);

                userData.TwoFactorRememberThisDevice = true;
                Controllers.User.UpdateUser(userData);
            }
        }

        private void CompleteLogin(UserData userData)
        {
            Session["TempUserData"] = userData;
            SessionManager.InitializeUserSession(userData);
            Logger.LogException(null, String.Format("The User {0} has been logged into the System successfully. ", userData.UserName), "Login successfully. " + Logger.GetStandardErrorMessageEnding().ToString(), 2, 0, Convert.ToInt32(Session["UserID"]), null);
            Session["TempUserData"] = null;

            if ((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"])
            {
                FormsAuthentication.SetAuthCookie(Session["UserName"].ToString(), false);
                Response.Redirect("~/modules/dashboard/SuperUser.aspx", false);
            }
            else
            {
                FormsAuthentication.RedirectFromLoginPage(Session["UserName"].ToString(), false);
            }
        }

        protected void rbSendRecoveryEmail_Click(object sender, EventArgs e)
        {
            lblRecoveryResult.Visible = true;
            RecoveryWindow.VisibleOnPageLoad = true;

            var userData = Session["TempUserData"] as UserData;
            if (userData == null)
            {
                lblRecoveryResult.Text = "Your session has expired. Please log in again.";
                lblRecoveryResult.CssClass = "text-danger";
                return;
            }

            string email = rtbRecoveryEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                lblRecoveryResult.Text = "Please enter a valid email address.";
                lblRecoveryResult.CssClass = "text-danger";
                return;
            }

            string userMessage;
            bool emailSent = TwoFactorAuthentication.SendRecoveryEmail(email, userData.UserName, out userMessage);

            lblRecoveryResult.Text = userMessage;
            if (emailSent)
            {
                // deactivate two-factor authentication so the user can enroll again
                TwoFactorAuthentication.DeactivateTwoFactor(userData.UserID);
                SessionManager.LogOut();
                rbSendRecoveryEmail.Visible = false;
                rbCloseWindow.Visible = true;
                lblRecoveryResult.CssClass = "text-success";
            }
            else
            {
                lblRecoveryResult.CssClass = "text-danger";
            }
        }

        protected void rbCloseWindow_Click(object sender, EventArgs e)
        {
            RecoveryWindow.Visible = false;
            Response.Redirect("~/modules/security/Login.aspx");
        }
    }
}