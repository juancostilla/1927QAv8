using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ems_app.Common.infrastructure;

namespace ems_app.UserControls.UI
{
    public partial class TopNavBar : System.Web.UI.UserControl
    {
        private string user_name = "";
        private string role_name = "";
        private string college = "";
        private int user_id;

        public string UserName
        {
            get { return user_name; }
            set { user_name = value; }
        }
        public string RoleName
        {
            get { return role_name; }
            set { role_name = value; }
        }
        public string College
        {
            get { return college; }
            set { college = value; }
        }
        public int UserID { get { return user_id; } set { user_id = value; } }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                hfUsername.Value = Session["FirstName"].ToString() + " " + Session["LastName"].ToString();
                hfApplicationID.Value = GlobalUtil.ReadSetting("AppID").ToString();

                var roleInfo = RoleDisplayManager.GetUserRoleDisplay(Convert.ToInt32(Session["UserID"]));
                RoleDisplayManager.UpdateSessionWithCombinedPermissions(Session, roleInfo);

                lblUserName.Text = $"{hfUsername.Value} - {roleInfo.ActiveRole}";
                lblRoleName.Text = $"Assigned Roles: {roleInfo.AllRoles}";

                // Hide role switching panel as union-of-roles model is used
                pnlAvailableRoles.Visible = false;


                if (((bool)Session["SuperUser"] || (bool)Session["DistrictAdministrator"]) && !HttpContext.Current.Request.Url.AbsoluteUri.Contains("SuperUser.aspx"))
                {
                    litSuperUserMenuItem.Text = "<li><a class=\"dropdown-item\" href=\"../../modules/dashboard/SuperUser.aspx\">Choose Another College</a></li>";
                    litSuperUserMenuItem.Visible = true;
                }

                PotentialBlurb.Visible = false;
                if ((roleInfo.ActiveRole == "Ambassador" || roleInfo.ActiveRole == "Initiator") && Convert.ToInt32(GetPotentialUsersCount(Session["CollegeID"].ToString())) > 0)
                {
                    PotentialBlurb.Visible = true;
                    PotentialBlurb.Attributes.Add("title", $"You have {GetPotentialUsersCount(Session["CollegeID"].ToString())} new publicly uploaded students. Click here to view. Please enter student IDs on students that attend your college.");
                    lnkPublicUpload.Text = GetPotentialUsersCount(Session["CollegeID"].ToString());
                }

                if (GlobalUtil.ReadSetting("IsTestEnvironment") == "1")
                {
                    litTestEnvironmentDescription.Text = "<B>* " + GlobalUtil.ReadSetting("TestEnvironmentDescription") + " SITE *</B>&nbsp;&nbsp;&nbsp;&nbsp;";
                    hlkTickets.Target = "_blank";
                    hlkTickets.Visible = true;
                }
                else
                {
                    hlkTickets.Target = "_blank";
                }
            }
        }

        protected void linkTopLogout_Click(object sender, EventArgs e)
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

            Response.Redirect(GlobalUtil.ReadSetting("RedirectLoginPage"));
        }

        private string GetPotentialUsersCount(string CollegeID)
        {
            string total = "";
            string queryString = $"select isnull(count(*),0) from veteran where PotentialStudent = 1 and CollegeID = {@CollegeID} ";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                cmd.Parameters.Add(new SqlParameter("@VeteranID", CollegeID));
                var i = cmd.ExecuteScalar();
                if (i != null)
                    total = Convert.ToString(i);
            }

            return total;
        }

        protected void lnkPublicUpload_Click(object sender, EventArgs e)
        {
            Session["PotentialStudent"] = 1;
            Response.Redirect("/modules/military/StudentList.aspx");
        }
    }
}
