using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ems_app.Common;
using ems_app.Common.infrastructure;
using System.Collections.Generic;
using ems_app.Controllers;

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
        try
        {
            // Initialize union-of-roles session data
            Common.RoleAccessControl.UpdateSessionRoles();
            
            // Set user name from session with proper null checking
            SetUserDisplayName();
            
            // Set hidden field values with null checking
            SetHiddenFieldValues();

            // Union-of-Roles: Hide role switching panel by default
            pnlAvailableRoles.Visible = false;
            
            // Keep role label hidden - using new contextual role display
            lblRoleName.Visible = false;
            
            // Display contextual role in user name
            DisplayContextualRole();

            // Future-proof: Keep role switching infrastructure for superuser needs
            SetupRoleSwitchingForSuperUser();

            // Setup super user menu item
            SetupSuperUserMenuItem();

            // Union-of-Roles: Dynamic potential users notification based on roles
            SetupPotentialUsersNotification();

            // Setup test environment display
            SetupTestEnvironmentDisplay();
        }
        catch (Exception ex)
        {
            // Log error and set default values
            System.Diagnostics.Debug.WriteLine($"ERROR in TopNavBar Page_Load: {ex.Message}");
            SetDefaultValues();
        }
    }
}

private void SetUserDisplayName()
{
    try
    {
        var userName = Session["UserName"]?.ToString() ?? "User";
        var firstName = Session["FirstName"]?.ToString() ?? "";
        var lastName = Session["LastName"]?.ToString() ?? "";
        
        // Union-of-Roles: Get contextual role instead of static role
        var userRoles = Session["UserRoles"] as List<string>;
        var contextualRole = userRoles != null ? 
            Controllers.RolePermissions.GetContextualActiveRole(userRoles) : 
            Session["RoleName"]?.ToString() ?? "";
        
        string displayName = "";
        
        // Build the base name
        if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName))
            displayName = $"{firstName} {lastName}";
        else if (!string.IsNullOrEmpty(userName))
            displayName = userName;
        else
            displayName = "User";
        
        // Add contextual role if available
        if (!string.IsNullOrEmpty(contextualRole))
            displayName += $" - {contextualRole}";
        
        lblUserName.Text = displayName;
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"ERROR setting user display name: {ex.Message}");
        lblUserName.Text = "User";
    }
}

private void SetHiddenFieldValues()
{
    try
    {
        hfUsername.Value = lblUserName.Text ?? "User";
        
        var appId = GlobalUtil.ReadSetting("AppID");
        hfApplicationID.Value = appId?.ToString() ?? "1";
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"ERROR setting hidden field values: {ex.Message}");
        hfUsername.Value = "User";
        hfApplicationID.Value = "1";
    }
}

private void SetupRoleSwitchingForSuperUser()
{
    try
    {
        var superUser = Session["SuperUser"];
        var userId = Session["UserID"];
        
        if (superUser != null && userId != null && 
            Convert.ToBoolean(superUser) && 
            GlobalUtil.CheckMultipleRoles(Convert.ToInt32(userId)) == 1)
        {
            // FUTURE-READY: Infrastructure preserved for special role switching scenarios
            // - Impersonation features
            // - High-security approvals requiring explicit role context
            // - Audit trail requirements for specific role actions
            // To enable: pnlAvailableRoles.Visible = true;
            
            // Check if special role switching is enabled for this user
            var userRoles = Session["UserRoles"] as List<string>;
            if (userRoles != null && Controllers.RolePermissions.IsSpecialRoleSwitchingEnabled(userRoles))
            {
                // pnlAvailableRoles.Visible = true; // Uncomment when special features are implemented
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"ERROR setting up role switching: {ex.Message}");
    }
}

private void SetupSuperUserMenuItem()
{
    try
    {
        var superUser = Session["SuperUser"];
        var districtAdmin = Session["DistrictAdministrator"];
        
        if (((superUser != null && Convert.ToBoolean(superUser)) || 
             (districtAdmin != null && Convert.ToBoolean(districtAdmin))) && 
            !HttpContext.Current.Request.Url.AbsoluteUri.Contains("SuperUser.aspx"))
        {
            litSuperUserMenuItem.Text = "<li><a class=\"dropdown-item\" href=\"../../modules/dashboard/SuperUser.aspx\">Choose Another College</a></li>";
            litSuperUserMenuItem.Visible = true;
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"ERROR setting up super user menu: {ex.Message}");
        litSuperUserMenuItem.Visible = false;
    }
}

private void SetupTestEnvironmentDisplay()
{
    try
    {
        var isTestEnv = GlobalUtil.ReadSetting("IsTestEnvironment");
        if (isTestEnv == "1")     // QA or SANDBOX
        {
            var testDesc = GlobalUtil.ReadSetting("TestEnvironmentDescription");
            litTestEnvironmentDescription.Text = "<B>* " + (testDesc ?? "TEST") + " SITE *</B>&nbsp;&nbsp;&nbsp;&nbsp;";
            hlkTickets.Target = "_blank";
            hlkTickets.Visible = true;
        }
        else          // PRODUCTION
        {
            hlkTickets.Target = "_blank";
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"ERROR setting up test environment display: {ex.Message}");
    }
}

private void DisplayContextualRole()
{
    try
    {
        var userRoles = Session["UserRoles"] as List<string>;
        if (userRoles != null && userRoles.Count > 0)
        {
            var allRoles = string.Join(", ", userRoles);
            lblUserName.ToolTip = $"All roles: {allRoles}";
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"ERROR displaying contextual role: {ex.Message}");
    }
}

private void SetDefaultValues()
{
    try
    {
        lblUserName.Text = "User";
        hfUsername.Value = "User";
        hfApplicationID.Value = "1";
        pnlAvailableRoles.Visible = false;
        lblRoleName.Visible = false;
        litSuperUserMenuItem.Visible = false;
        PotentialBlurb.Visible = false;
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"ERROR setting default values: {ex.Message}");
    }
}

        private void SetupPotentialUsersNotification()
        {
            try
            {
                var userRoles = Session["UserRoles"] as List<string>;
                
                // Only show notification if user has Ambassador or Initiator role
                if (userRoles != null && 
                    (Controllers.RolePermissions.HasRole(userRoles, "Ambassador") || 
                     Controllers.RolePermissions.HasRole(userRoles, "Initiator")))
                {
                    var potentialCount = GetPotentialUsersCount(Session["CollegeID"]?.ToString() ?? "0");
                    var countValue = 0;
                    
                    if (int.TryParse(potentialCount, out countValue) && countValue > 0)
                    {
                        PotentialBlurb.Visible = true;
                        PotentialBlurb.Style["display"] = "inline-block";
                        PotentialBlurb.Attributes["data-count"] = countValue.ToString();
                        PotentialBlurb.Attributes["title"] = $"You have {countValue} new publicly uploaded students. Click here to view. Please enter student IDs on students that attend your college.";
                        lnkPublicUpload.Text = countValue.ToString();
                    }
                    else
                    {
                        PotentialBlurb.Visible = false;
                        PotentialBlurb.Style["display"] = "none";
                    }
                }
                else
                {
                    PotentialBlurb.Visible = false;
                    PotentialBlurb.Style["display"] = "none";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR setting up potential users notification: {ex.Message}");
                PotentialBlurb.Visible = false;
                PotentialBlurb.Style["display"] = "none";
            }
        }

        protected void linkTopLogout_Click(object sender, EventArgs e)
        {
            SessionManager.SignOutAndGoToLoginPage();
        }

        private string GetPotentialUsersCount(string CollegeID)
        {
            string total = "0";
            if (string.IsNullOrEmpty(CollegeID) || CollegeID == "0") return total;
            
            string queryString = "select isnull(count(*),0) from veteran where PotentialStudent = 1 and CollegeID = @CollegeID";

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
            // Union-of-Roles: This method is deprecated but kept for backward compatibility
            // Manual role switching is no longer used in normal operations
            
            // Log the attempted role switch for audit purposes
            var userId = Session["UserID"];
            if (userId != null)
            {
                Controllers.RolePermissions.LogActionWithRole(
                    Convert.ToInt32(userId), 
                    "role_switch_attempt", 
                    $"Attempted to switch to role: {rcbRoles.SelectedItem?.Text}"
                );
            }
            
            // For backward compatibility, update session but union-of-roles takes precedence
            Session["RoleName"] = rcbRoles.SelectedItem.Text;
            Session["RoleID"] = rcbRoles.SelectedValue;
            Session["rcRoleID"] = rcbRoles.SelectedValue;
            
            if (GlobalUtil.CheckMultipleRoleIsFaculty(Convert.ToInt32(Session["UserID"])) == 1)
            {
                Session["reviewArticulations"] = "true";
            }
            else
            {
                Session["reviewArticulations"] = "false";
            }
            
            // Refresh union-of-roles session data
            Common.RoleAccessControl.UpdateSessionRoles();
            
            // Update contextual role display
            SetUserDisplayName();
            DisplayContextualRole();
            
            Response.Redirect(Request.RawUrl);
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
