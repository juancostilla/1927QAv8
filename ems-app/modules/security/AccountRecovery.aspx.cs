using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.Security;
using ems_app.Common.infrastructure;
using Google.Authenticator;
using ems_app.Controllers;
using System.Data.SqlClient;
using System.Linq;

namespace ems_app.modules.users
{
    public partial class AccountRecovery : System.Web.UI.Page
    {

        NORCODataContext norco_db = new NORCODataContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlRecoveryOptions.Visible = true;
                pnlBackupCode.Visible = false;
                pnlEmailVerification.Visible = false;
            }
        }

        protected void btnUseBackupCode_Click(object sender, EventArgs e)
        {
            pnlRecoveryOptions.Visible = false;
            pnlBackupCode.Visible = true;
        }

        protected void btnUseEmailVerification_Click(object sender, EventArgs e)
        {
            pnlRecoveryOptions.Visible = false;
            pnlEmailVerification.Visible = true;
        }

        protected void btnVerifyBackupCode_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string backupCode = txtBackupCode.Text.Trim();

            if (norco_db.ValidateAndUseBackupCode(userName, backupCode).FirstOrDefault().IsValidCode == true)
            {
                // Backup code is valid, disable 2FA for the user
                //Controllers.User.DisableTwoFactorAuthentication(userName);
                //Logger.Log2FAActivity(userName, "Account Recovered", "Account recovered using backup code");
                //lblBackupCodeResult.Text = "Account recovered successfully. Two-factor authentication has been disabled. Please log in and set up 2FA again.";
                //lblBackupCodeResult.CssClass = "text-success";
            }
            else
            {
                lblBackupCodeResult.Text = "Invalid backup code. Please try again.";
                lblBackupCodeResult.CssClass = "text-danger";
            }
            lblBackupCodeResult.Visible = true;
        }

        protected void btnSendRecoveryEmail_Click(object sender, EventArgs e)
        {
            //string userName = txtEmailUserName.Text.Trim();
            //string recoveryToken = Controllers.User.InitiateAccountRecovery(userName).FirstOrDefault().RecoveryToken;

            //if (!string.IsNullOrEmpty(recoveryToken))
            //{
            //    // Send recovery email
            //    string recoveryLink = $"{Request.Url.GetLeftPart(UriPartial.Authority)}/modules/security/AccountRecovery.aspx?token={recoveryToken}&username={userName}";
            //    string emailBody = $"Click the following link to recover your account: {recoveryLink}";
            //    GlobalUtil.SendEmail("Account Recovery", emailBody, GlobalUtil.ReadSetting("SystemNotificationEmail"), userName, "", true);

            //    lblEmailResult.Text = "Recovery email sent. Please check your inbox and follow the instructions.";
            //    lblEmailResult.CssClass = "text-success";
            //}
            //else
            //{
            //    lblEmailResult.Text = "Unable to initiate account recovery. Please contact support.";
            //    lblEmailResult.CssClass = "text-danger";
            //}
            //lblEmailResult.Visible = true;
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            // Check if there's a recovery token in the URL
            //if (!IsPostBack && !string.IsNullOrEmpty(Request.QueryString["token"]) && !string.IsNullOrEmpty(Request.QueryString["username"]))
            //{
            //    string token = Request.QueryString["token"];
            //    string username = Request.QueryString["username"];

            //    if (Controllers.User.ValidateRecoveryToken(username, token).FirstOrDefault().IsValidToken == true)
            //    {
            //        // Token is valid, disable 2FA for the user
            //        Controllers.User.DisableTwoFactorAuthentication(username);
            //        Logger.Log2FAActivity(username, "Account Recovered", "Account recovered using email verification");
            //        lblRecoveryResult.Text = "Account recovered successfully. Two-factor authentication has been disabled. Please log in and set up 2FA again.";
            //        lblRecoveryResult.CssClass = "text-success";
            //    }
            //    else
            //    {
            //        lblRecoveryResult.Text = "Invalid or expired recovery token. Please try the recovery process again.";
            //        lblRecoveryResult.CssClass = "text-danger";
            //    }
            //    lblRecoveryResult.Visible = true;
            //    pnlRecoveryOptions.Visible = false;
            //}
        }

    }
}