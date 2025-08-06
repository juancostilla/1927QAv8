using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls;
using static ems_app.Controllers.User;
using System.Collections.Generic;
using System.Linq;

namespace ems_app.modules.security
{
    public partial class Profile : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        static int _MenuID = 19;
        protected void Page_Load(object sender, EventArgs e)
        {
            try { 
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

                    // two-factor authentication
                    lbl2FAStatus.Text = p.TwoFactorAuthentication ? "Enabled" : "Disabled";
                    lbl2FAStatus.CssClass = p.TwoFactorAuthentication ? "text-success" : "text-danger";
                    if (p.TwoFactorActivationDate.HasValue)
                    {
                        lbl2FAActivationDate.Text = p.TwoFactorActivationDate.Value.ToString("yyyy-MM-dd hh:mm tt");
                    }
                    else
                    {
                        lbl2FAActivationDate.Text = "Not activated";
                    }
                    if (p.TwoFactorAuthenticationMethodID != null)
                    {
                        switch (p.TwoFactorAuthenticationMethodID)
                        {
                            case TwoFactorAuthentication.TwoFactorAuthenticationMethod.Email:
                                lbl2FAAuthenticationMethod.Text = "Email";
                                break;
                            case TwoFactorAuthentication.TwoFactorAuthenticationMethod.AuthenticatorApp:
                                lbl2FAAuthenticationMethod.Text = "Authenticator App";
                                break;
                        }
                    }
                    // Show/Hide 2FA Management Section
                    if (p.TwoFactorAuthentication)
                    {
                        div2FAManagement.Visible = true;
                    }

                    hfOnBoarding.Value = Session["OnBoarding"].ToString();
                    
                    // Display all assigned roles
                    DisplayUserRoles(p.UserID);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "loading Profile Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void ChangePassword1_ChangingPassword(object sender, LoginCancelEventArgs e)
        {
            try { 
                if (!ChangePassword1.CurrentPassword.Equals(ChangePassword1.NewPassword, StringComparison.CurrentCultureIgnoreCase))
                {
                    String userName = User.Identity.Name;
                    var updatePwd = norco_db.UpdatePassword(userName, GlobalUtil.Encrypt(ChangePassword1.NewPassword), GlobalUtil.Encrypt(ChangePassword1.CurrentPassword));
                    Logger.LogException(null,
                  "User Data update",
                  "Old Password: " + ChangePassword1.CurrentPassword + ", New Password: " + ChangePassword1.NewPassword,
                  7,
                  _MenuID,
                  Int32.Parse(Session["UserID"].ToString()),
                  null);
                    var checkUser = 0;
                    foreach (UpdatePasswordResult up in updatePwd)
                    {
                        checkUser = Convert.ToInt32(up.CheckUser);
                    }
                    if (checkUser == 1)
                    {
                        lblMessage.CssClass = "text-success";
                        lblMessage.Text = Resources.Messages.PasswordUpdated;
                    }
                    else
                    {
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = Resources.Messages.PasswordMismatch;
                    }
                }
                else
                {
                    lblMessage.CssClass = "text-danger";
                    lblMessage.Text = Resources.Messages.PasswordEquals;
                }

                e.Cancel = true;
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Change Password button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void rbUpdate_Click(object sender, EventArgs e)
        {
            try {    
                var updUser = Controllers.User.UpdateUser(rtUserName.Text, hfCryptPwd.Value, rtFirstName.Text, rtLastName.Text, rtbEmail.Text, Convert.ToInt32(rcbRoles.SelectedValue), Convert.ToInt32(hfUserID.Value), rchkAutomaticNotification.Checked, rchkWelcome.Checked, (bool?)Session["SuperUser"], (bool?)Session["DistrictAdministrator"], null);
                Session["OnBoarding"] = rchkWelcome.Checked;
                lblUserMessage.CssClass = "text-success";
                lblUserMessage.Text = Resources.Messages.UserUpdated;
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Update button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnReset2FA_Click(object sender, EventArgs e)
        {
            int userID = (int)Session["UserID"];
            TwoFactorAuthentication.DeactivateTwoFactor(userID);
            var userData = Controllers.User.GetUserDataById(userID);
            // sign user out of MAP and set temp session variables required by the two factor verify page
            FormsAuthentication.SignOut();
            SessionManager.ClearUserSession();
            Session["UserName"] = userData.UserName;
            Session["TempUserData"] = userData;
            // redirect to the two factor verify page with a flag set which will show the recovery email pop-up
            Response.Redirect("~/modules/security/TwoFactorVerify.aspx?profilerecovery=1", false);
        }

        private void DisplayUserRoles(int userId)
        {
            try
            {
                var userRoles = RolePermissions.GetUserRoles(userId);
                if (userRoles != null && userRoles.Count > 0)
                {
                    lblAssignedRoles.Text = $"You are assigned: {string.Join(", ", userRoles)}";
                }
                else
                {
                    lblAssignedRoles.Text = "No roles assigned";
                }
            }
            catch (Exception ex)
            {
                lblAssignedRoles.Text = "Unable to load role information";
                Logger.LogException_Page(ex, "DisplayUserRoles", "Error loading user roles", Response, 1, _MenuID, userId, null);
            }
        }

        protected global::System.Web.UI.WebControls.Label lblAssignedRoles;
    }
}