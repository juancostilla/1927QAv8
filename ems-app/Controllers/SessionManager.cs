using SendGrid;
using System;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.SessionState;
using System.Linq;
using ems_app.Controllers;
using ems_app.Utility;
using Common.Logging;

namespace ems_app.Controllers
{
    public class SessionManager
    {

        public static void InitializeUserSession(User.UserData userData)
        {
            NORCODataContext norco_db = new NORCODataContext();
            HttpContext.Current.Session["UserID"] = userData.UserID;
            HttpContext.Current.Session["UserName"] = userData.UserName;
            HttpContext.Current.Session["LastName"] = userData.LastName;
            HttpContext.Current.Session["FirstName"] = userData.FirstName;
            HttpContext.Current.Session["CollegeID"] = userData.CollegeID;
            HttpContext.Current.Session["College"] = userData.College;
            HttpContext.Current.Session["CollegeAbbreviation"] = Controllers.College.GetCollegeAbbreviation(userData.CollegeID ?? 0);

            // Get all roles for the user
            var roleIDs = GlobalUtil.GetUserRoleIDs(userData.UserID);
            HttpContext.Current.Session["UserRoleIDs"] = roleIDs;

            // Set default role for backward compatibility
            // TODO: Deprecate single active role session variables as union-of-roles model is used
            // int defaultRoleID = (int)userData.RoleID;
            // string defaultRoleName = userData.RoleName;
            // if (roleIDs != null && roleIDs.Count > 0)
            // {
            //     defaultRoleID = (int)roleIDs[0];
            //     // Optionally, get role name for defaultRoleID from DB if needed
            //     defaultRoleName = GlobalUtil.GetRoleNameByID(defaultRoleID);
            // }
            // HttpContext.Current.Session["RoleID"] = defaultRoleID;
            // HttpContext.Current.Session["RoleName"] = defaultRoleName;


            // Log initial role set event for auditing
            string assignedRoles = "";
            if (roleIDs != null && roleIDs.Count > 0)
            {
                var roleNames = roleIDs.Select(rid => GlobalUtil.GetRoleNameByID(rid)).Where(rn => !string.IsNullOrEmpty(rn)).OrderBy(rn => rn).ToList();
                assignedRoles = string.Join("+", roleNames);
            }
           

            // Ignore old active role preference stored in cookies or user settings for backward compatibility
            // This is now deprecated as manual role switching UI is hidden by default
            // Future: Remove related code and data cleanup as needed

            HttpContext.Current.Session["StyleSheet"] = userData.StyleSheet;
            HttpContext.Current.Session["isAdministrator"] = userData.IsAdministrator;
            HttpContext.Current.Session["reviewArticulations"] = userData.ReviewArticulations;
            HttpContext.Current.Session["isArticulationOfficer"] = userData.IsArticulationOfficer;
            HttpContext.Current.Session["PendingDataIntake"] = userData.PendingDataIntake;
            // TODO: Deprecate UserStageID and UserStageOrder session variables as they depend on single role
            // HttpContext.Current.Session["UserStageID"] = norco_db.GetStageIDByRoleId(userData.CollegeID, defaultRoleID);
            // HttpContext.Current.Session["UserStageOrder"] = norco_db.GetStageOrderByRoleId(userData.CollegeID, defaultRoleID);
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
    } 
}
