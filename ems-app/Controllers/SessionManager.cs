using System.Web;
using static ems_app.Controllers.User;

namespace ems_app.Controllers
{
    public class SessionManager
    {

        public static void InitializeUserSession(UserData userData)
        {
            NORCODataContext norco_db = new NORCODataContext();
            HttpContext.Current.Session["UserID"] = userData.UserID;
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
            HttpContext.Current.Session["rcRoleID"] = "";
            HttpContext.Current.Session["rcCollegeID"] = "";
            HttpContext.Current.Session["isTestCollege"] = userData.IsTestCollege;
            // New 2FA-related session variables.k
            HttpContext.Current.Session["TwoFactorAuthentication"] = userData.TwoFactorAuthentication;
            HttpContext.Current.Session["AuthProvider"] = userData.AuthProvider;
            HttpContext.Current.Session["TwoFactorActivationDate"] = userData.TwoFactorActivationDate;
            HttpContext.Current.Session["Enable2FAForTesting"] = userData.Enable2FAForTesting;
        }

        public static void ClearUserSession()
        {
            HttpContext.Current.Session.Clear();
        }
    }
}
