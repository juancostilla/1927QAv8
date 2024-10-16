using ems_app.Common.infrastructure;
using Google.Authenticator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ems_app.Controllers.User;


namespace ems_app.modules.security
{
    public partial class Profile : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                String userName = User.Identity.Name;
                UserData p = Controllers.User.GetUserDataByUserName(userName, Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));

                    rtFirstName.Text = p.FirstName;
                    rtLastName.Text = p.LastName;
                    rtUserName.Text = p.UserName;
                    rtbEmail.Text = p.Email;
                    rcbRoles.SelectedValue = p.RoleID.ToString();
                    rchkAutomaticNotification.Checked = p.AutomaticNotify;
                    rchkWelcome.Checked = p.Welcome;
                    hfUserID.Value = p.UserID.ToString();
                    hfCryptPwd.Value = p.Password;
                    rchkTwoFactorAuthentication.Checked = p.TwoFactorAuthentication;
                    rblAutProvider.SelectedValue = (p?.AuthProvider != null) ? p.AuthProvider.ToString() : rblAutProvider.SelectedValue = "1";
                    divTwoFactorAuthentication.Visible = Convert.ToBoolean(p.TwoFactorAuthentication);
                    bool isTwoFactorEnabled = false;
                    // 2FA Activation Date
                    if (p.TwoFactorActivationDate.HasValue)
                    {
                        lbl2FAActivationDate.Text = p.TwoFactorActivationDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        // 2FA Status
                        isTwoFactorEnabled = (bool)p.TwoFactorAuthentication;
                        lbl2FAStatus.Text = isTwoFactorEnabled ? "Enabled" : "Disabled";
                        lbl2FAStatus.CssClass = isTwoFactorEnabled ? "text-success" : "text-danger";
                    }
                    else
                    {
                        lbl2FAActivationDate.Text = "Not activated";
                    }
                    if (p.TwoFactorSecretKey != "")
                    {
                        rlAuthenticationCode.Text = GlobalUtil.Decrypt2FAKey(p.TwoFactorSecretKey);
                    }
                     
                    // Show/Hide 2FA Management Section
                    div2FAManagement.Visible = isTwoFactorEnabled;

                    // Mandatory 2FA Message
                    string implementationDateString = ConfigurationManager.AppSettings["TwoFactorAuthImplementationDate"];
                    if (DateTime.TryParse(implementationDateString, out DateTime implementationDate))
                    {
                        if (DateTime.Now >= implementationDate && !p.TwoFactorAuthentication )
                        {
                            lbl2FAMandatory.Text = "Two-Factor Authentication is mandatory. Please set it up to continue using the application.";
                            lbl2FAMandatory.Visible = true;
                            btnSetup2FA.Visible = true;
                        }
                    }
                    ShowBackupCodes();
                    // Show/Hide Backup Codes section
                    pnlBackupCodes.Visible = isTwoFactorEnabled;

                hfOnBoarding.Value = Session["OnBOarding"].ToString();
            }
        }

        protected void ChangePassword1_ChangingPassword(object sender, LoginCancelEventArgs e)
        {
            if (!ChangePassword1.CurrentPassword.Equals(ChangePassword1.NewPassword, StringComparison.CurrentCultureIgnoreCase))
            {
                String userName = User.Identity.Name;
                var updatePwd = norco_db.UpdatePassword(userName, GlobalUtil.Encrypt(ChangePassword1.NewPassword), GlobalUtil.Encrypt(ChangePassword1.CurrentPassword));
                var checkUser = 0;
                foreach (UpdatePasswordResult up in updatePwd)
                {
                    checkUser = Convert.ToInt32(up.CheckUser);
                }
                if (checkUser == 1)
                {
                    lblMessage.CssClass = "alert-success";
                    lblMessage.Text = Resources.Messages.PasswordUpdated;
                }
                else
                {
                    lblMessage.CssClass = "alert-danger";
                    lblMessage.Text = Resources.Messages.PasswordMismatch;
                }
            }
            else
            {
                lblMessage.CssClass = "alert-danger";
                lblMessage.Text = Resources.Messages.PasswordEquals;
            }

            e.Cancel = true;
        }

        protected void rbUpdate_Click(object sender, EventArgs e)
        {
            if (DateTime.Now >= new DateTime(2024, 10, 21) && !(bool)rchkTwoFactorAuthentication.Checked)
            {
                lblUserMessage.CssClass = "alert-warning";
                lblUserMessage.Text = "Two-Factor Authentication is mandatory. Please set it up before updating your profile.";
                return;
            }
            var updUser = Controllers.User.UpdateUser(rtUserName.Text, hfCryptPwd.Value, rtFirstName.Text, rtLastName.Text, rtbEmail.Text, Convert.ToInt32(rcbRoles.SelectedValue), Convert.ToInt32(hfUserID.Value), rchkAutomaticNotification.Checked, rchkWelcome.Checked, (bool?)Session["SuperUser"], (bool?)Session["DistrictAdministrator"], rchkTwoFactorAuthentication.Checked, Convert.ToInt32(rblAutProvider.SelectedValue), null);
            Session["OnBoarding"] = rchkWelcome.Checked;
            lblUserMessage.CssClass = "alert-success";
            lblUserMessage.Text = Resources.Messages.UserUpdated;
        }

        protected void rchkTwoFactorAuthentication_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = Convert.ToBoolean(rchkTwoFactorAuthentication.Checked);
            divTwoFactorAuthentication.Visible = isChecked;
        }

        protected void btnGenerateBackupCodes_Click(object sender, EventArgs e)
        {
            //String userName = User.Identity.Name;
            //var backupCodes = Enumerable.Range(0, 10).Select(_ => Guid.NewGuid().ToString("N").Substring(0, 8)).ToList();
            //string backupCodesString = string.Join(",", backupCodes);
            //Controllers.User.GenerateBackupCodes(userName, GlobalUtil.Encrypt2FAKey(backupCodesString));
            //lblBackupCodes.Text = string.Join("<br />", backupCodes);
            //lblBackupCodes.Visible = true;
            //Logger.Log2FAActivity(userName, "Backup Codes Generated", "New set of backup codes generated");
        }

        protected void btnSetup2FA_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/modules/security/SetupTwoFactor.aspx");
        }

        protected void btnRegenerateSecret_Click(object sender, EventArgs e)
        {
            String userName = User.Identity.Name;

            //// Generate new secret key
            //TwoFactorAuthenticator tfa = new TwoFactorAuthenticator();
            //string newSecretKey = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 10);

            //// Deactivate old key and set up new key
            ////norco_db.UpdateUserTwoFactorKey(userName, newSecretKey, DateTime.Now);

            //// Log the activity
            //Logger.Log2FAActivity(userName, "2FA Key Regenerated", "New 2FA key generated and stored");

            //// Generate setup info for display
            //var setupInfo = tfa.GenerateSetupCode("MAP", userName, newSecretKey, false, 3);

            //// Display new QR code and secret key
            //imgQRCode.ImageUrl = setupInfo.QrCodeSetupImageUrl;
            //lblNewSecretKey.Text = setupInfo.ManualEntryKey;

            //// Show verification panel
            //pnlVerifyNewKey.Visible = true;
            //pnlRegenerateKey.Visible = false;
            Session["Regenerate"] = true;
            if (rblAutProvider.SelectedValue == "1" )
            {
                Response.Redirect("~/modules/security/Authenticator.aspx");
            }
            if (rblAutProvider.SelectedValue == "2")
            {
                Response.Redirect("~/modules/security/MSAuthenticator.aspx");
            }
        }

        private void ShowBackupCodes()
        {
            String userName = User.Identity.Name;
            string backupCodes = string.Empty;
            var result = norco_db.GetBackupCodes(userName).SingleOrDefault();
            if (result != null)
            {
                backupCodes = result.BackupCodes;
            }
            string backupCodesString = string.Join(",", GlobalUtil.Decrypt2FAKey(backupCodes));
            lblBackupCodes.Text = string.Join("<br />", backupCodesString);
            lblBackupCodes.Visible = true;
        }

        protected void btnVerifyNewKey_Click(object sender, EventArgs e)
        {

        }

    }
}