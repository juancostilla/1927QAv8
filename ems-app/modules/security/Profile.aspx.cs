using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System;
using System.Configuration;
using System.Web;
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

        /// <summary>
        /// ISSUE RESOLUTION: Enhanced role display for normal users
        /// This addresses the highlighted issue: "Normal users don't have access to user settings, 
        /// so this would need to be added to their profile."
        /// </summary>
        private void DisplayUserRoles(int userId)
        {
            try
            {
                var userRoles = RolePermissions.GetUserRoles(userId);
                if (userRoles != null && userRoles.Count > 0)
                {
                    // Enhanced role display with explanations
                    var roleDisplay = BuildRoleDisplayText(userRoles);
                    lblAssignedRoles.Text = roleDisplay;
                    
                    // Show role management section for normal users
                    DisplayRoleManagementInfo(userRoles);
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

        /// <summary>
        /// FIXED: Builds refined role display text that's less redundant and more informative
        /// This addresses the issue of showing redundant active role information
        /// </summary>
        private string BuildRoleDisplayText(List<string> userRoles)
        {
            var roleDescriptions = new Dictionary<string, string>
            {
                {"Superuser", "Full system access with all permissions"},
                {"Ambassador", "Implementation stage access, user management, and comprehensive permissions"},
                {"Initiator", "Can create and initiate articulations, includes student intake permissions"},
                {"Articulation Officer", "Can review and approve articulations at AO stage"},
                {"Faculty", "Can review articulations at faculty stage"},
                {"Student Intake Aide", "Can manage student intake processes"}
            };

            var displayText = "<div class='role-info'>";
            displayText += "<h5>Your Assigned Roles:</h5>";
            displayText += "<ul class='list-unstyled'>";
            
            // FIXED: Group roles by priority and show hierarchy
            var sortedRoles = userRoles.OrderByDescending(r => GetRolePriority(r)).ToList();
            var highestRole = sortedRoles.FirstOrDefault();
            
            foreach (var role in sortedRoles)
            {
                var description = roleDescriptions.ContainsKey(role) ? roleDescriptions[role] : "Standard role permissions";
                var isHighest = role == highestRole;
                var roleClass = isHighest ? "text-primary" : "text-muted";
                var indicator = isHighest ? " (Primary)" : "";
                
                displayText += $"<li class='{roleClass}'><strong>{role}{indicator}</strong>: {description}</li>";
            }
            
            displayText += "</ul>";
            
            // FIXED: Only show contextual role info if it's different from primary role and not redundant
            var currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";
            var activeRole = RolePermissions.GetMostPermissiveRoleForPage(userRoles, currentPage);
            var pageType = GetPageTypeName(currentPage);
            
            // Only show if the active role is different from the highest role or if it provides useful context
            if (activeRole != highestRole || pageType != "User Profile")
            {
                displayText += $"<div class='alert alert-info mt-2'>";
                displayText += $"<small><strong>Note:</strong> The system automatically uses your most appropriate role ({activeRole}) for {pageType} functions.</small>";
                displayText += "</div>";
            }
            
            displayText += "</div>";
            return displayText;
        }
        
        /// <summary>
        /// Gets the page type name for display purposes
        /// </summary>
        private string GetPageTypeName(string currentPage)
        {
            var page = currentPage.ToLower();
            if (page.Contains("articulation") || page.Contains("exhibit")) return "Articulation Management";
            if (page.Contains("ambassador")) return "Ambassador Module";
            if (page.Contains("student") || page.Contains("military")) return "Student Intake";
            if (page.Contains("error")) return "Error Tracking";
            if (page.Contains("profile") || page.Contains("security")) return "User Profile";
            if (page.Contains("dashboard") || page.Contains("default")) return "Dashboard";
            return "General";
        }

        /// <summary>
        /// Displays role management information for normal users
        /// </summary>
        private void DisplayRoleManagementInfo(List<string> userRoles)
        {
            // This method provides role management information that normal users can access
            var managementInfo = "<div class='role-management-info mt-3'>";
            managementInfo += "<h6>Role Management Information:</h6>";
            
            // Show permissions summary
            var permissions = GetUserPermissionsSummary(userRoles);
            managementInfo += "<div class='permissions-summary'>";
            managementInfo += "<strong>Your Current Permissions:</strong>";
            managementInfo += "<ul>";
            foreach (var permission in permissions)
            {
                managementInfo += $"<li>{permission}</li>";
            }
            managementInfo += "</ul>";
            managementInfo += "</div>";
            
            // Show contextual role information
            managementInfo += "<div class='contextual-info mt-2'>";
            managementInfo += "<small class='text-muted'>";
            managementInfo += "Note: The system automatically uses the most appropriate role for each page you visit. ";
            managementInfo += "You don't need to manually switch roles - all your permissions are always available.";
            managementInfo += "</small>";
            managementInfo += "</div>";
            
            managementInfo += "</div>";
            
            // Add this to a literal control or label (you may need to add this control to the ASPX page)
            if (Page.FindControl("litRoleManagement") is System.Web.UI.WebControls.Literal litControl)
            {
                litControl.Text = managementInfo;
            }
        }

        /// <summary>
        /// Gets a summary of user permissions based on their roles
        /// </summary>
        private List<string> GetUserPermissionsSummary(List<string> userRoles)
        {
            var permissions = new List<string>();
            
            if (RolePermissions.CanCreateArticulation(Convert.ToInt32(Session["UserID"])))
                permissions.Add("Create and initiate articulations");
                
            if (RolePermissions.HasRole(userRoles, "Faculty"))
                permissions.Add("Review articulations at Faculty stage");
                
            if (RolePermissions.HasRole(userRoles, "Articulation Officer"))
                permissions.Add("Review articulations at Articulation Officer stage");
                
            if (RolePermissions.CanAccessAmbassadorModule(userRoles))
                permissions.Add("Access Ambassador module and Implementation stage");
                
            if (RolePermissions.CanAccessStudentIntake(userRoles))
                permissions.Add("Manage student intake processes");
                
            if (RolePermissions.CanDelete(userRoles))
                permissions.Add("Delete articulations");
                
            if (RolePermissions.CanSeeErrorTracking(userRoles))
                permissions.Add("View error tracking and system logs");
                
            if (permissions.Count == 0)
                permissions.Add("Basic system access");
                
            return permissions;
        }

        /// <summary>
        /// Gets role priority for sorting (higher number = higher priority)
        /// </summary>
        private int GetRolePriority(string role)
        {
            var priorities = new Dictionary<string, int>
            {
                {"Superuser", 6},
                {"Ambassador", 5},
                {"Initiator", 4},
                {"Articulation Officer", 3},
                {"Faculty", 2},
                {"Student Intake Aide", 1}
            };
            
            return priorities.ContainsKey(role) ? priorities[role] : 0;
        }

        protected global::System.Web.UI.WebControls.Label lblAssignedRoles;
    }
}