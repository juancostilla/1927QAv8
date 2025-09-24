using ems_app.Common.infrastructure;
using System;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.SessionState;
using static ems_app.Common.infrastructure.Security;
using static ems_app.Controllers.User;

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
            HttpContext.Current.Session["RoleID"] = userData.RoleID;
            HttpContext.Current.Session["RoleName"] = userData.RoleName;
            HttpContext.Current.Session["StyleSheet"] = userData.StyleSheet;
            HttpContext.Current.Session["isAdministrator"] = userData.IsAdministrator;
            HttpContext.Current.Session["reviewArticulations"] = userData.ReviewArticulations;
            HttpContext.Current.Session["isArticulationOfficer"] = userData.IsArticulationOfficer;
            HttpContext.Current.Session["PendingDataIntake"] = userData.PendingDataIntake;
            HttpContext.Current.Session["UserStageID"] = norco_db.GetStageIDByRoleId(userData.CollegeID, userData.RoleID);
            HttpContext.Current.Session["UserStageOrder"] = norco_db.GetStageOrderByRoleId(userData.CollegeID, userData.RoleID);
            HttpContext.Current.Session["CollegeLogo"] = userData.CollegeLogo;
            HttpContext.Current.Session["OnBoarding"] = userData.Welcome.ToString();
            HttpContext.Current.Session["SuperUser"] = userData.SuperUser;
            HttpContext.Current.Session["DistrictAdministrator"] = userData.DistrictAdministrator;
            HttpContext.Current.Session["ChangedPassword"] = Controllers.User.CheckChangedPassword(userData.UserID);
            HttpContext.Current.Session["SystemNotificationUpdate"] = true;
            HttpContext.Current.Session["SystemNotificationAlert"] = true;

            // Union-of-Roles: Initialize comprehensive role data
            var userRoles = RolePermissions.GetUserRoles(userData.UserID); // Declare and initialize userRoles here
            HttpContext.Current.Session["UserRoles"] = userRoles;
            HttpContext.Current.Session["HighestRole"] = RolePermissions.GetHighestRole(userRoles);

            // Union-of-Roles: Set active role ID based on contextual role
            var activeRoleId = RolePermissions.GetActiveRoleId(userRoles, userData.UserID, userData.CollegeID ?? 0);
            HttpContext.Current.Session["rcRoleID"] = activeRoleId;
            HttpContext.Current.Session["ActiveRoleID"] = activeRoleId;
            HttpContext.Current.Session["rcCollegeID"] = "";
            HttpContext.Current.Session["isTestCollege"] = userData.IsTestCollege;
            HttpContext.Current.Session["TwoFactorAuthentication"] = userData.TwoFactorAuthentication;
            HttpContext.Current.Session["TwoFactorActivationDate"] = userData.TwoFactorActivationDate;
            HttpContext.Current.Session["Enable2FAForTesting"] = userData.Enable2FAForTesting;
            HttpContext.Current.Session["AcceptedTOS"] = userData.AcceptedTOS;

            // Set contextual active role based on current page/context
            var contextualRole = RolePermissions.GetContextualActiveRole(userRoles);
            HttpContext.Current.Session["ContextualRole"] = contextualRole;

            // Update session with union-of-roles data
            RolePermissions.UpdateSessionWithUnionRoles(userData.UserID, userData.CollegeID ?? 0);

            // Log session initialization for audit purposes
            if (userRoles.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"AUDIT: Union-of-roles session initialized for user {userData.UserID} with roles: {string.Join(", ", userRoles)}");
            }

            // store the user's encrypted session cookie in the database for use by the next.js application
            var cookie = Security.CookieHelper.GetCookie("ASP.NET_SessionId");
            if (cookie != null)
            {
                var encryptedSessionId = Encrypt(cookie.Value, Setting.GetSessionIdEncryptionKey());
                HttpContext.Current.Session["EncryptedSessionID"] = encryptedSessionId;
                UserToken.StoreToken(userData.UserID, 1, 0, UserToken.TokenPurpose.SessionId, encryptedSessionId);
                UserToken.UpdateSessionCollege(userData.UserID, UserToken.TokenPurpose.SessionId, encryptedSessionId, userData.CollegeID ?? 0);
            }
        }

        public static void ClearUserSession()
        {
            HttpContext.Current.Session.Clear();
        }

        public static void LogOut()
        {
            UserToken.DisableTokens((int)HttpContext.Current.Session["UserID"], UserToken.TokenPurpose.SessionId);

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

        public static void SignOutAndGoToLoginPage()
        {
            LogOut();

            FormsAuthentication.RedirectToLoginPage();
            HttpContext.Current.Response.End();
        }

        // deprecated - use the method with no parameters. There are no calls where goToHomePageOnLogin is true and the other parameters are not necessary.
        public static void SignOutAndGoToLoginPage(bool goToHomePageOnLogin, HttpSessionState session, HttpResponse httpResponse)
        {
            SignOutAndGoToLoginPage();
        }

        public static string GetEncryptedSessionIdUrlEncoded()
        {
            if (HttpContext.Current.Session["EncryptedSessionID"] != null)
            {
                string encryptedSessionID = HttpContext.Current.Session["EncryptedSessionID"].ToString();
                string encodedSessionID = Uri.EscapeDataString(encryptedSessionID); // <- %2B, %3D, etc.
                return encodedSessionID;
            }
            return "";
        }
    }
}
