using System.Web;

namespace ems_app.Controllers
{
    public class SessionManager
    {
        
        public static void InitializeUserSession(GetUserDataByUserNameResult userData)
        {
            NORCODataContext norco_db = new NORCODataContext();
            HttpContext.Current.Session["UserID"] = userData.UserID;
            HttpContext.Current.Session["LastName"] = userData.LastName;
            HttpContext.Current.Session["FirstName"] = userData.FirstName;
            HttpContext.Current.Session["CollegeID"] = userData.CollegeID;
            HttpContext.Current.Session["College"] = userData.College;
            HttpContext.Current.Session["CollegeAbbreviation"] = Controllers.College.GetCollegeAbbreviation((int)userData.CollegeID);
            HttpContext.Current.Session["RoleID"] = userData.RoleID;
            HttpContext.Current.Session["RoleName"] = userData.RoleName;
            HttpContext.Current.Session["StyleSheet"] = userData.StyleSheet;
            HttpContext.Current.Session["isAdministrator"] = userData.isAdministrator;
            HttpContext.Current.Session["reviewArticulations"] = userData.reviewArticulations;
            HttpContext.Current.Session["isArticulationOfficer"] = userData.isArticulationOfficer;
            HttpContext.Current.Session["PendingDataIntake"] = userData.PendingDataIntake;
            HttpContext.Current.Session["UserStageID"] = norco_db.GetStageIDByRoleId(userData.CollegeID, userData.RoleID);
            HttpContext.Current.Session["UserStageOrder"] = norco_db.GetStageOrderByRoleId(userData.CollegeID, userData.RoleID);
            HttpContext.Current.Session["CollegeLogo"] = userData.CollegeLogo;
            HttpContext.Current.Session["OnBoarding"] = userData.Welcome.ToString();
            HttpContext.Current.Session["SuperUser"] = userData.SuperUser ?? false;
            HttpContext.Current.Session["DistrictAdministrator"] = userData.DistrictAdministrator ?? false;
            HttpContext.Current.Session["ChangedPassword"] = Controllers.User.CheckChangedPassword((int)userData.UserID);
            HttpContext.Current.Session["SystemNotificationUpdate"] = true;
            HttpContext.Current.Session["SystemNotificationAlert"] = true;
            HttpContext.Current.Session["rcRoleID"] = "";
            HttpContext.Current.Session["rcCollegeID"] = "";
            HttpContext.Current.Session["isTestCollege"] = userData.isTestCollege;
        }

        public static void ClearUserSession()
        {
            HttpContext.Current.Session.Clear();
        }
    }
}