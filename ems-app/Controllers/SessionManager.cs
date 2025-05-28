using SendGrid;
using System;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.SessionState;
using System.Linq;
using System.Collections.Generic;
using ems_app.Controllers;
using static ems_app.Controllers.User;
using System.Diagnostics; // Added for Trace
using Common.Logging;

namespace ems_app.Controllers
{
    public class SessionManager
    {

        public static void InitializeUserSession(UserData userData)
        {
            NORCODataContext norco_db = new NORCODataContext();
            HttpContext.Current.Session["UserID"] = userData.UserID;
            HttpContext.Current.Session["UserName"] = userData.UserName;
            HttpContext.Current.Session["LastName"] = userData.LastName;
            HttpContext.Current.Session["FirstName"] = userData.FirstName;
            HttpContext.Current.Session["CollegeID"] = userData.CollegeID;
            HttpContext.Current.Session["College"] = userData.College;
            HttpContext.Current.Session["CollegeAbbreviation"] = Controllers.College.GetCollegeAbbreviation(userData.CollegeID ?? 0);

            // Fetch all roles for the user
            var roles = Role.GetAllRolesForUser(userData.UserID.ToString());
            HttpContext.Current.Session["Roles"] = roles;

            // Store RoleIDs and RoleNames separately for convenience
            HttpContext.Current.Session["RoleIDs"] = roles.Select(r => r.RoleID).ToList();
            HttpContext.Current.Session["RoleNames"] = roles.Select(r => r.RoleName).ToList();

            // Determine the primary role (e.g., the one with the highest permissions or lowest stage order)
            int primaryRoleID = 0;
            string primaryRoleName = "";
            if (roles.Count > 0)
            {
                // Example: pick the role with the minimum stage order
                var roleOrders = roles.Select(r => new
                {
                    RoleID = r.RoleID,
                    RoleName = r.RoleName,
                    StageOrder = norco_db.GetStageOrderByRoleId(userData.CollegeID, r.RoleID) ?? int.MaxValue
                }).OrderBy(r => r.StageOrder).ToList();

                primaryRoleID = roleOrders[0].RoleID;
                primaryRoleName = roleOrders[0].RoleName;
            }

            HttpContext.Current.Session["RoleID"] = primaryRoleID;
            HttpContext.Current.Session["RoleName"] = primaryRoleName;

            // Aggregate permissions from all roles to form a union of permissions with conflict resolution
            var allPermissions = new Dictionary<string, string>(); // permission -> level (e.g. view, edit)
            foreach (var role in roles)
            {
                List<string> permissions;
                try
                {
                    permissions = Role.GetPermissionsForRole(role.RoleID);
                }
                catch (Exception ex)
                {
                    // Log the error or handle gracefully
                    permissions = new List<string>(); // fallback to empty list if error occurs
                }
                foreach (var perm in permissions)
                {
                    // Assuming permission string format "PermissionName:Level" e.g. "EditDocument:edit"
                    var parts = perm.Split(':');
                    var permName = parts[0];
                    var permLevel = parts.Length > 1 ? parts[1] : "view";

                    if (allPermissions.ContainsKey(permName))
                    {
                        // Conflict resolution: permit always wins, or higher level wins
                        if (IsHigherPermissionLevel(permLevel, allPermissions[permName]))
                        {
                            allPermissions[permName] = permLevel;
                        }
                    }
                    else
                    {
                        allPermissions[permName] = permLevel;
                    }
                }
            }
            // Store permissions as list of "PermissionName:Level"
            HttpContext.Current.Session["Permissions"] = allPermissions.Select(kvp => $"{kvp.Key}:{kvp.Value}").ToList();

            // Add auditing/logging for permission union and superuser status
            try
            {
                var userId = userData.UserID;
                var userName = userData.UserName;
                var rolesList = string.Join(", ", roles.Select(r => r.RoleName));
                var permissionsList = string.Join(", ", allPermissions);
                var isSuperUser = userData.SuperUser;

                // Use ActionLogger for consistent logging
                ems_app.Controllers.ActionLogger.LogUserAction(userId, userName, $"Logged in with permissions: {permissionsList}. SuperUser: {isSuperUser}", rolesList);
            }
            catch (Exception ex)
            {
                // Log error in auditing but do not block login
                Trace.TraceError($"Error logging user permissions and roles during session initialization: {ex}");
            }

            // Log the roles contributing to permissions for auditing
            var rolePermissionMap = new Dictionary<string, List<string>>();
            foreach (var r in roles)
            {
                try
                {
                    rolePermissionMap[r.RoleName] = Role.GetPermissionsForRole(r.RoleID);
                }
                catch (Exception ex)
                {
                    // Log the error or handle gracefully
                    rolePermissionMap[r.RoleName] = new List<string>();
                }
            }
            HttpContext.Current.Session["RolePermissionMap"] = rolePermissionMap;


            HttpContext.Current.Session["StyleSheet"] = userData.StyleSheet;
            HttpContext.Current.Session["isAdministrator"] = userData.IsAdministrator;
            HttpContext.Current.Session["reviewArticulations"] = userData.ReviewArticulations;
            HttpContext.Current.Session["isArticulationOfficer"] = userData.IsArticulationOfficer;
            HttpContext.Current.Session["PendingDataIntake"] = userData.PendingDataIntake;
            HttpContext.Current.Session["UserStageID"] = norco_db.GetStageIDByRoleId(userData.CollegeID, primaryRoleID);
            HttpContext.Current.Session["UserStageOrder"] = norco_db.GetStageOrderByRoleId(userData.CollegeID, primaryRoleID);
            HttpContext.Current.Session["CollegeLogo"] = userData.CollegeLogo;
            HttpContext.Current.Session["OnBoarding"] = userData.Welcome.ToString();
            HttpContext.Current.Session["SuperUser"] = userData.SuperUser;
            HttpContext.Current.Session["DistrictAdministrator"] = userData.DistrictAdministrator;
            HttpContext.Current.Session["ChangedPassword"] = Controllers.User.CheckChangedPassword(userData.UserID);
            HttpContext.Current.Session["SystemNotificationUpdate"] = true;
            HttpContext.Current.Session["SystemNotificationAlert"] = true;
            HttpContext.Current.Session["rcRoleID"] = "";
            HttpContext.Current.Session["rcCollegeID"] = "";
            HttpContext.Current.Session["isTestCollege"] = userData.IsTestCollege;
            // New 2FA-related session variables.k
            HttpContext.Current.Session["TwoFactorAuthentication"] = userData.TwoFactorAuthentication;
            HttpContext.Current.Session["TwoFactorActivationDate"] = userData.TwoFactorActivationDate;
            HttpContext.Current.Session["Enable2FAForTesting"] = userData.Enable2FAForTesting;
            HttpContext.Current.Session["AcceptedTOS"] = userData.AcceptedTOS;
        }



        public static void ClearUserSession()
        {
            HttpContext.Current.Session.Clear();
        }


        public static void LogOut()
        {
            FormsAuthentication.SignOut();
            HttpContext.Current.Session.Abandon();

            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            HttpContext.Current.Response.Cookies.Add(cookie1);

            SessionStateSection sessionStateSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            HttpCookie cookie2 = new HttpCookie(sessionStateSection.CookieName, "");
            cookie2.Expires = DateTime.Now.AddYears(-1);
            HttpContext.Current.Response.Cookies.Add(cookie2);
        }


        public static void SignOutAndGoToLoginPage(bool goToHomePageOnLogin, HttpSessionState session, HttpResponse httpResponse)
        {
            FormsAuthentication.SignOut();
            session.Abandon();

            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            httpResponse.Cookies.Add(cookie1);

            SessionStateSection sessionStateSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            HttpCookie cookie2 = new HttpCookie(sessionStateSection.CookieName, "");
            cookie2.Expires = DateTime.Now.AddYears(-1);
            httpResponse.Cookies.Add(cookie2);

            if (goToHomePageOnLogin)
            {
                httpResponse.Redirect("/modules/security/Login.aspx", true);
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();
                httpResponse.End();
            }
        }

        private static bool IsHigherPermissionLevel(string newLevel, string existingLevel)
        {
            // Define the hierarchy of permission levels
            var levels = new List<string> { "view", "edit", "admin" };

            // Compare the indices of the levels in the hierarchy
            return levels.IndexOf(newLevel) > levels.IndexOf(existingLevel);
        }
    }
}