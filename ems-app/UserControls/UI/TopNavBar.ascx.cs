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
            try
            {
                // CRITICAL FIX: Always update contextual role display on every page load
                // This ensures the active role changes based on the current page

                // Initialize union-of-roles session data
                Common.RoleAccessControl.UpdateSessionRoles();

                // Always set user display name and contextual role (not just on first load)
                SetUserDisplayName();

                // Set hidden field values with null checking
                SetHiddenFieldValues();

                // Union-of-Roles: Hide role switching panel by default
                pnlAvailableRoles.Visible = false;

                // Keep role label hidden - using new contextual role display
                lblRoleName.Visible = false;

                // CRITICAL FIX: Always display contextual role to ensure it updates per page
                DisplayContextualRole();

                if (!IsPostBack)
                {
                    // Future-proof: Keep role switching infrastructure for superuser needs
                    SetupRoleSwitchingForSuperUser();

                    // Setup super user menu item
                    SetupSuperUserMenuItem();

                    // Union-of-Roles: Dynamic potential users notification based on roles
                    SetupPotentialUsersNotification();

                    // Setup test environment display
                    SetupTestEnvironmentDisplay();
                }
            }
            catch (Exception ex)
            {
                // Log error and set default values
                System.Diagnostics.Debug.WriteLine($"ERROR in TopNavBar Page_Load: {ex.Message}");
                SetDefaultValues();
            }
        }

        private void SetUserDisplayName()
        {
            try
            {
                var userName = Session["UserName"]?.ToString() ?? "User";
                var firstName = Session["FirstName"]?.ToString() ?? "";
                var lastName = Session["LastName"]?.ToString() ?? "";

                // CRITICAL FIX: Enhanced contextual role display
                var userRoles = Session["UserRoles"] as List<string>;
                var currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";
                var activeRole = userRoles != null ?
                    Controllers.RolePermissions.GetMostPermissiveRoleForPage(userRoles, currentPage) :
                    Session["RoleName"]?.ToString() ?? "";

                string displayName = "";

                // Build the base name without role (cleaner display)
                if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName))
                    displayName = $"{firstName} {lastName}";
                else if (!string.IsNullOrEmpty(userName))
                    displayName = userName;
                else
                    displayName = "User";

                // CRITICAL FIX: Set user name without role for cleaner header
                lblUserName.Text = displayName;

                // CRITICAL FIX: Set active role in separate label for better visibility
                // This addresses: "Display ACTIVE role in header based on page"
                if (!string.IsNullOrEmpty(activeRole))
                {
                    var pageType = GetPageTypeFriendlyName(currentPage);
                    lblActiveRole.Text = $"Acting as {activeRole}";

                    // Enhanced tooltip with page context
                    var tooltip = $"Active Role: {activeRole} for {pageType}";
                    if (userRoles != null && userRoles.Count > 1)
                    {
                        tooltip += $"\nAll Roles: {string.Join(", ", userRoles)}";
                        tooltip += "\nThe system automatically selects the most appropriate role for each page.";
                    }
                    lblActiveRole.ToolTip = tooltip;
                    // lblUserName.ToolTip = tooltip;
                }
                else
                {
                    lblActiveRole.Text = "";
                }

                // Update session with current active role for this page
                Session["CurrentPageActiveRole"] = activeRole;
                Session["ActiveRole"] = activeRole;

                // Log role determination for debugging
                System.Diagnostics.Debug.WriteLine($"CONTEXTUAL_ROLE: User {displayName} on page {currentPage} using role {activeRole}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR setting user display name: {ex.Message}");
                lblUserName.Text = "User";
                lblActiveRole.Text = "";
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

        /// <summary>
        /// ISSUE RESOLUTION: Enhanced per-page role visibility display
        /// This addresses the highlighted issue: "We would need a way to indicate the most permissive role 
        /// on a per-page basis, and then show this role if the user has it, otherwise show the next most permissive role."
        /// </summary>
        private void DisplayContextualRole()
        {
            try
            {
                var userRoles = Session["UserRoles"] as List<string>;
                if (userRoles != null && userRoles.Count > 0)
                {
                    // Get the most permissive role for the current page
                    var currentPage = HttpContext.Current?.Request.Url.AbsolutePath ?? "";
                    var mostPermissiveRole = Controllers.RolePermissions.GetMostPermissiveRoleForPage(userRoles, currentPage);

                // Build comprehensive tooltip with role hierarchy
                // var roleHierarchy = BuildRoleHierarchyTooltip(userRoles, mostPermissiveRole, currentPage);
                // lblUserName.ToolTip = roleHierarchy;

                // Store the active role for this page in session for other components to use
                Session["ActivePageRole"] = mostPermissiveRole;

                // Log the role determination for audit purposes
                Controllers.RolePermissions.LogActionWithRole(
                    Convert.ToInt32(Session["UserID"] ?? "0"),
                    "page_access",
                    $"Accessing {currentPage} with {mostPermissiveRole} role"
                );
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR displaying contextual role: {ex.Message}");
            }
        }

        /// <summary>
        /// Builds a comprehensive tooltip showing role hierarchy and page-specific permissions
        /// </summary>
        private string BuildRoleHierarchyTooltip(List<string> userRoles, string activeRole, string currentPage)
        {
            var tooltip = $"Active Role: {activeRole}\n";
            tooltip += $"Page: {GetPageTypeFriendlyName(currentPage)}\n";
            tooltip += "---\n";
            tooltip += "All Your Roles:\n";

            // Sort roles by priority (highest first)
            var sortedRoles = userRoles.OrderByDescending(r => GetRolePriorityForTooltip(r)).ToList();

            foreach (var role in sortedRoles)
            {
                var indicator = role == activeRole ? "► " : "  ";
                var permissions = GetRolePermissionsForPage(role, currentPage);
                tooltip += $"{indicator}{role}";
                if (!string.IsNullOrEmpty(permissions))
                    tooltip += $" ({permissions})";
                tooltip += "\n";
            }

            tooltip += "---\n";
            tooltip += "► = Active role for this page\n";
            tooltip += "The system automatically uses the most appropriate role for each page.";

            return tooltip;
        }

        /// <summary>
        /// Gets a friendly name for the page type
        /// </summary>
        private string GetPageTypeFriendlyName(string currentPage)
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
        /// Gets role priority for tooltip sorting
        /// </summary>
        private int GetRolePriorityForTooltip(string role)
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

        /// <summary>
        /// Gets specific permissions a role grants for the current page type
        /// </summary>
        private string GetRolePermissionsForPage(string role, string currentPage)
        {
            var pageType = currentPage.ToLower();

            switch (role)
            {
                case "Superuser":
                    return "Full Access";

                case "Ambassador":
                    if (pageType.Contains("articulation")) return "Create, Review, Approve, Delete";
                    if (pageType.Contains("ambassador")) return "Full Module Access";
                    if (pageType.Contains("student")) return "Full Student Management";
                    return "Full Access";

                case "Initiator":
                    if (pageType.Contains("articulation")) return "Create, Review";
                    if (pageType.Contains("student")) return "Student Management";
                    return "Create & Review";

                case "Articulation Officer":
                    if (pageType.Contains("articulation")) return "AO Stage Review";
                    return "Review at AO Stage";

                case "Faculty":
                    if (pageType.Contains("articulation")) return "Faculty Stage Review";
                    return "Review at Faculty Stage";

                case "Student Intake Aide":
                    if (pageType.Contains("student")) return "Student Intake Management";
                    return "Student Intake Only";

                default:
                    return "Basic Access";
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

        // Control declarations
        protected global::System.Web.UI.WebControls.Label lblActiveRole;
    }
}
