using ems_app.Controllers;
using System;
using System.Configuration;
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
                bool isTwoFactorEnabled = false;
                // 2FA Activation Date
                if (p.TwoFactorActivationDate.HasValue)
                {
                    lbl2FAActivationDate.Text = p.TwoFactorActivationDate.Value.ToString("yyyy-MM-dd hh:mm tt");
                    // 2FA Status
                    isTwoFactorEnabled = (bool)p.TwoFactorAuthentication;
                    lbl2FAStatus.Text = isTwoFactorEnabled ? "Enabled" : "Disabled";
                    lbl2FAStatus.CssClass = isTwoFactorEnabled ? "text-success" : "text-danger";
                    lbl2FAAuthenticatorApp.Text = GetAuthenticatorAppDescription(p.AuthProvider);
                }
                else
                {
                    lbl2FAActivationDate.Text = "Not activated";
                }
                     
                // Show/Hide 2FA Management Section
                div2FAManagement.Visible = isTwoFactorEnabled;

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
            var updUser = Controllers.User.UpdateUser(rtUserName.Text, hfCryptPwd.Value, rtFirstName.Text, rtLastName.Text, rtbEmail.Text, Convert.ToInt32(rcbRoles.SelectedValue), Convert.ToInt32(hfUserID.Value), rchkAutomaticNotification.Checked, rchkWelcome.Checked, (bool?)Session["SuperUser"], (bool?)Session["DistrictAdministrator"], null);
            Session["OnBoarding"] = rchkWelcome.Checked;
            lblUserMessage.CssClass = "alert-success";
            lblUserMessage.Text = Resources.Messages.UserUpdated;
        }

        protected void btnReset2FA_Click(object sender, EventArgs e)
        {
            TwoFactorAuthentication.DeactivateTwoFactor(Session["UserName"].ToString());
            Response.Redirect("~/modules/security/SetupTwoFactor.aspx");
        }

        private string GetAuthenticatorAppDescription(int authProviderId)
        {
            switch(authProviderId)
            {
                case 1:
                    return "Google Authenticator";
                case 2:
                    return "Microsoft Authenticator";
                default:
                    return "Other (Unspecified)";
            }
        }
    }
}