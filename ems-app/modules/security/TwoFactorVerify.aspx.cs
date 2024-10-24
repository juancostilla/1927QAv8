using System;
using System.Configuration;
using System.Web.Security;
using DocumentFormat.OpenXml.Wordprocessing;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using Telerik.Windows.Documents.Fixed.Model.Objects;
using static ems_app.Controllers.User;

namespace ems_app.modules.users
{
    public partial class TwoFactorVerify: System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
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

            if (Session["TempUserData"] != null)
            {
                var userData = Session["TempUserData"] as UserData;
                if (userData != null)
                {
                    string secretKey = GlobalUtil.Decrypt(userData.TwoFactorSecretKey, TwoFactorAuthentication.EncryptionKey);
                    if (TwoFactorAuthentication.VerifyTwoFactorCode(secretKey, rtbVerifictionCode.Text))
                    {
                        CompleteLogin(userData);
                    }
                    else
                    {
                        lblResult.Visible = true;
                        lblResult.Text = "Invalid code. Please try again.";
                    }
                }
            }
        }

        private void CompleteLogin(UserData userData)
        {
            SessionManager.InitializeUserSession(userData);
            Logger.LogException(null, String.Format("The User {0} has been logged into the System successfully. ", userData.UserName), "Login successfully. " + Logger.GetStandardErrorMessageEnding().ToString(), 2, 0, Convert.ToInt32(Session["UserID"]), null);

            if ((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"])
            {
                FormsAuthentication.SetAuthCookie(Session["UserName"].ToString(), false);
                Response.Redirect("~/modules/dashboard/SuperUser.aspx");
            }
            else
            {
                FormsAuthentication.RedirectFromLoginPage(Session["UserName"].ToString(), false);
            }
        }

        protected void rbSendRecoveryEmail_Click(object sender, EventArgs e)
        {
            string email = rtbRecoveryEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                lblRecoveryResult.Text = "Please enter a valid email address.";
                lblRecoveryResult.CssClass = "text-danger";
                lblRecoveryResult.Visible = true;
                return;
            }
            bool emailSent = SendRecoveryEmail(email, Session["UserName"].ToString());

            if (emailSent)
            {
                lblRecoveryResult.Text = "Recovery instructions have been sent to your email.";
                lblRecoveryResult.CssClass = "text-success";
            }
            else
            {
                lblRecoveryResult.Text = "Failed to send recovery email. Please try again later.";
                lblRecoveryResult.CssClass = "text-danger";
            }
            lblRecoveryResult.Visible = true;
        }

        private bool SendRecoveryEmail(string email, string userName)
        {
            try
            {
                var userData = norco_db.GetUserDataByUserName(userName,1);
                var authenticationCode = "";
                var userEmail = "";
                var userFullName = "";
                foreach (GetUserDataByUserNameResult item in userData)
                {
                    userEmail = item.Email;
                    authenticationCode = item.TwoFactorSecretKey;
                    userFullName = $"{item.FirstName}";
                }
                if (authenticationCode == "")
                {
                    lblResult.Text = "Authentication code not found.";
                    return false;
                }
                if (email != userEmail)
                {
                    lblResult.Text = "Email not found in database.";
                    return false;
                }
                var decryptedAuthenticationCode = GlobalUtil.Decrypt(authenticationCode, TwoFactorAuthentication.EncryptionKey);
                var _subject = "Recover your Authentication Code";
                var _body = $"Dear {userFullName},</br><p>Your authentication code is {decryptedAuthenticationCode}</p>" ;
                var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
                var _to = userEmail;
                var _cc = GlobalUtil.ReadSetting("SystemNotificationEmail");
                var _isBodyHtml = true;
                return GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml);
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}