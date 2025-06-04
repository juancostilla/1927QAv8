using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ems_app.Common.infrastructure;
using ems_app.Controllers;
using System.Collections;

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

        // Added property to fix missing 'ContextualActiveRole' error in main.Master.cs
        public string ContextualActiveRole { get; set; }

private int GetRoleIDByName(string roleName)
{
    var allRoles = GlobalUtil.GetAllRoles();
    foreach (var role in allRoles)
    {
        // Add type check to avoid error if role is string
        if (role is string roleStr)
        {
            if (string.Equals(roleStr, roleName, StringComparison.OrdinalIgnoreCase))
            {
                // If role is string, no RoleID property, return -1 or handle accordingly
                return -1;
            }
        }
        else
        {
            // Assuming role has RoleName and RoleID properties
            var roleNameProp = role.GetType().GetProperty("RoleName");
            var roleIDProp = role.GetType().GetProperty("RoleID");
            if (roleNameProp != null && roleIDProp != null)
            {
                var currentRoleName = roleNameProp.GetValue(role) as string;
                if (string.Equals(currentRoleName, roleName, StringComparison.OrdinalIgnoreCase))
                {
                    var roleIDValue = roleIDProp.GetValue(role);
                    if (roleIDValue is int id)
                    {
                        return id;
                    }
                }
            }
        }
    }
    return -1; // Not found
}

protected void Page_Load(object sender, EventArgs e)
{
    if (!IsPostBack)
    {
        hfUsername.Value = Session["FirstName"]?.ToString() + " " + Session["LastName"]?.ToString();
        hfApplicationID.Value = GlobalUtil.ReadSetting("AppID")?.ToString();

        // Show assigned roles info and active role label
        IList<int> assignedRoles = null;
        if (Session["UserRoleIDs"] is IList<int> rolesList)
        {
            assignedRoles = rolesList;
        }
        else if (Session["UserRoleIDs"] is IEnumerable<object> rolesObjList)
        {
assignedRoles = rolesObjList
    .Select(r =>
    {
        if (r is int roleId) return roleId;
        if (int.TryParse(r?.ToString(), out int parsed)) return parsed;
        return -1;
    })
    .Where(roleId => roleId != -1)
    .ToList();
        }
        else if (Session["UserRoleIDs"] is string rolesString)
        {
            // Assuming comma separated string of role IDs
assignedRoles = rolesString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(s =>
    {
        if (int.TryParse(s.Trim(), out int parsed)) return parsed;
        return -1;
    })
    .Where(roleId => roleId != -1)
    .ToList();
        }
        else
        {
            assignedRoles = new List<int>();
        }

        if (assignedRoles != null && assignedRoles.Count > 0)
        {
            var roleNames = new List<string>();
            foreach (int rid in assignedRoles)
            {
                string rn = GlobalUtil.GetRoleNameByID(rid);
                if (!string.IsNullOrEmpty(rn))
                {
                    roleNames.Add(rn);
                }
            }
            roleNames.Sort();

            // Show assigned roles tooltip
            var assignedRolesInfo = FindControl("assignedRolesInfo") as System.Web.UI.HtmlControls.HtmlGenericControl;
            if (assignedRolesInfo != null)
            {
                string tooltipText = "Assigned Roles: " + string.Join(", ", roleNames);
                assignedRolesInfo.Attributes["title"] = tooltipText;
                var tooltipSpan = assignedRolesInfo.FindControl("tooltip-text") as System.Web.UI.HtmlControls.HtmlGenericControl;
                if (tooltipSpan != null)
                {
                    tooltipSpan.InnerText = tooltipText;
                }
            }

            // Show active role label based on page
            string activeRole = GetMostPermissiveRoleForPage(assignedRoles);
            var lblActingRole = FindControl("lblActingRole") as Label;
            if (lblActingRole != null)
            {
                lblActingRole.Text = $"Acting: {activeRole}";
                lblActingRole.ToolTip = $"You have multiple roles. {activeRole} grants the key permissions needed for this page.";
            }
        }
        else
        {
            var assignedRolesInfo = FindControl("assignedRolesInfo") as System.Web.UI.HtmlControls.HtmlGenericControl;
            if (assignedRolesInfo != null)
            {
                assignedRolesInfo.Attributes["title"] = "";
            }
            var lblActingRole = FindControl("lblActingRole") as Label;
            if (lblActingRole != null)
            {
                lblActingRole.Text = "";
            }
        }

        // Remove deprecated session variables related to manual role switching
        Session["RoleID"] = null;
        Session["RoleName"] = null;
        Session["ActiveRoleID"] = null;

        // Fix: Ensure rcRoleID is set correctly using GetRoleIDByName if RoleID is string
        if (string.IsNullOrEmpty(Session["rcRoleID"]?.ToString()) || Session["rcCollegeID"]?.ToString() != Session["CollegeID"]?.ToString())
        {
            var roleName = Session["RoleName"]?.ToString();
            if (!string.IsNullOrEmpty(roleName))
            {
                int roleId = GetRoleIDByName(roleName);
                Session["rcRoleID"] = roleId.ToString();
            }
            else
            {
                // If RoleID is stored as string, convert to int properly
                int roleId;
                if (int.TryParse(Session["RoleID"]?.ToString(), out roleId))
                {
                    Session["rcRoleID"] = roleId.ToString();
                }
                else
                {
                    Session["rcRoleID"] = null;
                }
            }
        }

        Session["rcCollegeID"] = Session["CollegeID"]?.ToString();

        HtmlGenericControl spanPopup = new HtmlGenericControl("span");
        spanPopup.InnerText = "Logout";

        HtmlGenericControl i = new HtmlGenericControl("i");
        i.Attributes.Add("class", "fa fa-sign-out pull-right");

        linkMenuLogout.Controls.Add(i);
        linkMenuLogout.Controls.Add(spanPopup);

        pnlAvailableRoles.Visible = false;

        if (((bool?)Session["SuperUser"] == true || (bool?)Session["DistrictAdministrator"] == true) && !HttpContext.Current.Request.Url.AbsoluteUri.Contains("SuperUser.aspx"))
        {
            litSuperUserMenuItem.Text = "<li><a class=\"dropdown-item\" href=\"../../modules/dashboard/SuperUser.aspx\">Choose Another College</a></li>";
            litSuperUserMenuItem.Visible = true;
        }

        PotentialBlurb.Visible = false;
        if (Session["CollegeID"] != null && assignedRoles != null && (assignedRoles.Contains(GetRoleIDByName("Ambassador")) || assignedRoles.Contains(GetRoleIDByName("Initiator"))) && Convert.ToInt32(GetPotentialUsersCount(Session["CollegeID"].ToString())) > 0)
        {
            PotentialBlurb.Visible = true;
            PotentialBlurb.Attributes.Add("title", $"You have {GetPotentialUsersCount(Session["CollegeID"].ToString())} new publicly uploaded students. Click here to view. Please enter student IDs on students that attend your college.");
            lnkPublicUpload.Text = GetPotentialUsersCount(Session["CollegeID"].ToString());
        }

        if (GlobalUtil.ReadSetting("IsTestEnvironment") == "1")     // QA or SANDBOX
        {
            litTestEnvironmentDescription.Text = "<B>* " + GlobalUtil.ReadSetting("TestEnvironmentDescription") + " SITE *</B>&nbsp;&nbsp;&nbsp;&nbsp;";
            hlkTickets.Target = "_blank";
            hlkTickets.Visible = true;
        }
        else          // PRODUCTION
        {
            hlkTickets.Target = "_blank";
        }
    }

            if (((bool?)Session["SuperUser"] == true || (bool?)Session["DistrictAdministrator"] == true) && !HttpContext.Current.Request.Url.AbsoluteUri.Contains("SuperUser.aspx"))
            {
                litSuperUserMenuItem.Text = "<li><a class=\"dropdown-item\" href=\"../../modules/dashboard/SuperUser.aspx\">Choose Another College</a></li>";
                litSuperUserMenuItem.Visible = true;
            }
            PotentialBlurb.Visible = false;
            var assignedRolesFinal = Session["UserRoleIDs"] as IList<int>;
            if (Session["CollegeID"] != null && assignedRolesFinal != null && (assignedRolesFinal.Contains(GetRoleIDByName("Ambassador")) || assignedRolesFinal.Contains(GetRoleIDByName("Initiator"))) && Convert.ToInt32(GetPotentialUsersCount(Session["CollegeID"].ToString())) > 0)
            {
                PotentialBlurb.Visible = true;
                PotentialBlurb.Attributes.Add("title", $"You have {GetPotentialUsersCount(Session["CollegeID"].ToString())} new publicly uploaded students. Click here to view. Please enter student IDs on students that attend your college.");
                lnkPublicUpload.Text = GetPotentialUsersCount(Session["CollegeID"].ToString());
            }
            else
            {
                PotentialBlurb.Visible = true;
                PotentialBlurb.Attributes.Add("title", $"You have {GetPotentialUsersCount(Session["CollegeID"].ToString())} new publicly uploaded students. Click here to view. Please enter student IDs on students that attend your college.");
                lnkPublicUpload.Text = GetPotentialUsersCount(Session["CollegeID"].ToString());
                // Deprecated session variables cleared
                Session["RoleID"] = null;
                Session["RoleName"] = null;
            }
        }

        private string GetMostPermissiveRoleForPage(IList<int> assignedRoles)
        {
            // Example mapping of pages/modules to roles with highest access
            // This should be customized as per actual business logic
            var page = HttpContext.Current.Request.Url.AbsolutePath.ToLower();

            // Define role priority per page/module
            var rolePriority = new Dictionary<string, List<string>>()
            {
                { "/modules/articulation/dashboard.aspx", new List<string> { "Initiator", "Ambassador" } },
                { "/modules/creditreview/default.aspx", new List<string> { "Credit Reviewer", "Ambassador" } },
                // Add other pages/modules and their role priorities here
            };

            List<string> priorityRoles;
            if (!rolePriority.TryGetValue(page, out priorityRoles))
            {
                // Default priority if page not found
                priorityRoles = new List<string> { "Ambassador", "Initiator" };
            }

            // Get role names from assignedRoles
            List<string> roleNames = new List<string>();
foreach (var ridObj in assignedRoles)
{
    int rid;
    if (ridObj is int)
    {
        rid = (int)ridObj;
    }
    else if (int.TryParse(ridObj.ToString(), out rid))
    {
        // parsed successfully
    }
    else
    {
        continue; // skip invalid entry
    }
    string rn = GlobalUtil.GetRoleNameByID(rid);
    if (!string.IsNullOrEmpty(rn))
    {
        roleNames.Add(rn);
    }
}

            // Find the highest priority role assigned to the user
            foreach (var pr in priorityRoles)
            {
                if (roleNames.Contains(pr))
                {
                    return pr;
                }
            }

            // If none matched, return first assigned role or empty
            return roleNames.Count > 0 ? roleNames[0] : string.Empty;
        }

        private void SetActingRoleLabel()
        {
            var assignedRoles = Session["UserRoleIDs"] as IList<int>;
            if (assignedRoles == null || assignedRoles.Count == 0)
            {
                var lblActingRole = FindControl("lblActingRole") as Label;
                if (lblActingRole != null)
                {
                    lblActingRole.Text = "";
                }
                return;
            }

            string actingRole = GetMostPermissiveRoleForPage(assignedRoles);

            var lblActingRoleFinal = FindControl("lblActingRole") as Label;
            if (lblActingRoleFinal != null)
            {
                lblActingRoleFinal.Text = $"Acting: {actingRole}";
                lblActingRoleFinal.ToolTip = $"You have multiple roles. {actingRole} grants the key permissions needed for this page.";
            }

            // Set assigned roles info icon tooltip text
            var lblAssignedRoles = FindControl("lblAssignedRoles") as Label;
            var assignedRolesInfo = FindControl("assignedRolesInfo") as System.Web.UI.HtmlControls.HtmlGenericControl;
            if (assignedRolesInfo != null && assignedRoles != null && assignedRoles.Count > 0)
            {
                List<string> roleNames = new List<string>();
                foreach (int rid in assignedRoles)
                {
                    string rn = GlobalUtil.GetRoleNameByID(rid);
                    if (!string.IsNullOrEmpty(rn))
                    {
                        roleNames.Add(rn);
                    }
                }
                roleNames.Sort();
                string tooltipText = "Assigned Roles: " + string.Join(", ", roleNames);
                assignedRolesInfo.Attributes["title"] = tooltipText;

                // Also set tooltip span text for client-side tooltip if needed
                var tooltipSpan = assignedRolesInfo.FindControl("tooltip-text") as System.Web.UI.HtmlControls.HtmlGenericControl;
                if (tooltipSpan != null)
                {
                    tooltipSpan.InnerText = tooltipText;
                }
            }
            else if (assignedRolesInfo != null)
            {
                assignedRolesInfo.Attributes["title"] = "";
            }
        }

        private void SetAssignedRolesDisplay()
        {
            // This method is no longer used since assigned roles are shown via info icon tooltip
            // You can remove this method if not used elsewhere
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
            string queryString = $"select isnull(count(*),0) from veteran where PotentialStudent = 1 and CollegeID = @CollegeID ";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();
                cmd.Parameters.Add(new SqlParameter("@CollegeID", CollegeID));
                var i = cmd.ExecuteScalar();
                if (i != null)
                    total = Convert.ToString(i);
            }

            return total;
        }

        protected void rcbRoles_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Session["RoleName"] = rcbRoles.SelectedItem.Text;
            Session["RoleID"] = rcbRoles.SelectedValue;
            Session["rcRoleID"] = rcbRoles.SelectedValue;
            //lblUserName.Text = string.Format("<strong>{0}</strong> - {1}", hfUsername.Value, rcbRoles.SelectedItem.Text);
            if (GlobalUtil.CheckMultipleRoleIsFaculty(Convert.ToInt32(Session["UserID"])) == 1)
            {
                Session["reviewArticulations"] = "true";
            }
            else
            {
                Session["reviewArticulations"] = "false";
            }
            //commented by card 1199 requirement
            //===================================
            //if (Convert.ToBoolean(Session["SuperUser"]) == true && Session["RoleName"].ToString() == "Ambassador") 
            //{ 
            //    Response.Redirect("/modules/dashboard/SuperUser.aspx"); 
            //} else
            //{
            Response.Redirect(Request.RawUrl);
            //}
        }

        protected void lnkPublicUpload_Click(object sender, EventArgs e)
        {
            Session["PotentialStudent"] = 1;
            Response.Redirect("/modules/military/StudentList.aspx");
        }

        public int GetRoleByCollege(int collegeID, string roleName)
        {
            int retRoleID = 0;
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand("GetRoleByCollege", conn);
                cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = collegeID;
                cmd.Parameters.Add("@RoleName", SqlDbType.VarChar).Value = roleName;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(myDataTable);
                if (myDataTable.Rows.Count > 0)
                {
                    DataRow row = myDataTable.Rows[0];
                    retRoleID = (int)row["RoleID"];
                }
            }
            finally
            {
                conn.Close();
            }
            return retRoleID;
        }
    }
}
