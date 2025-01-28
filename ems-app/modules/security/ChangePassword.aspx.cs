using ems_app.Common.infrastructure;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.modules.security
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        static int _MenuID = 16;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if ((HttpContext.Current.User.Identity.Name != null) && HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    String userName = User.Identity.Name;
                    var userData = norco_db.GetUserDataByUserName(userName, Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                    foreach (GetUserDataByUserNameResult p in userData)
                    {
                        hfUserID.Value = p.UserID.ToString();
                        hfCryptPwd.Value = p.Password;
                    }
                }
            }          
        }

        protected void ChangePassword1_ChangingPassword(object sender, LoginCancelEventArgs e)
        {
            if (!ChangePassword1.CurrentPassword.Equals(ChangePassword1.NewPassword, StringComparison.CurrentCultureIgnoreCase))
            {
                String userName = User.Identity.Name;
                var updatePwd = norco_db.UpdatePassword(userName, GlobalUtil.Encrypt(ChangePassword1.NewPassword), GlobalUtil.Encrypt(ChangePassword1.CurrentPassword));
              
                Logger.LogException(null,
                "User Data update by email",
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
                    lblMessage.CssClass = "alert-success";
                    lblMessage.Text = Resources.Messages.PasswordUpdated;
                    Session["ChangedPassword"] = true;
                    // Do login process once password changed
                    var userData = norco_db.GetUserDataByUserName(userName, Convert.ToInt32(GlobalUtil.ReadSetting("AppID")));
                    foreach (GetUserDataByUserNameResult p in userData)
                    {
                        Session["UserID"] = p.UserID;
                        Session["LastName"] = p.LastName;
                        Session["FirstName"] = p.FirstName;
                        Session["UserName"] = p.UserName;
                        Session["CollegeID"] = p.CollegeID;
                        Session["College"] = p.College;
                        Session["CollegeAbbreviation"] = GetCollegeAbbreviation(Convert.ToInt32(p.CollegeID));
                        Session["RoleID"] = p.RoleID;
                        Session["RoleName"] = p.RoleName;
                        Session["StyleSheet"] = p.StyleSheet;
                        Session["isAdministrator"] = p.isAdministrator;
                        Session["reviewArticulations"] = p.reviewArticulations;
                        Session["isArticulationOfficer"] = p.isArticulationOfficer;
                        Session["PendingDataIntake"] = p.PendingDataIntake;
                        Session["UserStageID"] = norco_db.GetStageIDByRoleId(p.CollegeID, p.RoleID);
                        Session["UserStageOrder"] = norco_db.GetStageOrderByRoleId(p.CollegeID, p.RoleID);
                        Session["CollegeLogo"] = p.CollegeLogo;
                        Session["OnBoarding"] = p.Welcome.ToString();
                        Session["SuperUser"] = p.SuperUser;
                        Session["DistrictAdministrator"] = p.DistrictAdministrator;
                        Session["SystemNotificationUpdate"] = true;
                        Session["SystemNotificationAlert"] = true;
                    }
                    Session["rcRoleID"] = "";
                    Session["rcCollegeID"] = "";
                    if (Convert.ToBoolean(Session["SuperUser"]) == true)
                    {
                        Response.Redirect("~/modules/dashboard/SuperUser.aspx");
                    }
                    else
                    {
                        Response.Redirect("/modules/dashboard/Default.aspx");
                    }
                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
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

        protected void ChangePassword1_CancelButtonClick(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Abandon();

            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie1);

            SessionStateSection sessionStateSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
            HttpCookie cookie2 = new HttpCookie(sessionStateSection.CookieName, "");
            cookie2.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie2);

            FormsAuthentication.RedirectToLoginPage();
        }

        public static string GetCollegeAbbreviation(int collegeid)
        {

            string result = string.Empty;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [CollegeAbbreviation] from LookupColleges where collegeid =  {collegeid};";
                    result = ((string)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }
    }
}