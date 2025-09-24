using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using ems_app.Common;
using ems_app.Controllers;

namespace ems_app.UserControls.UI
{
    public partial class TreeviewMenu : System.Web.UI.UserControl
    {
        NORCODataContext norco_db = new NORCODataContext();


        private int role_id = 0;
        private int college_id = 0;
        private int application_id = 0;
        private int user_id = 0;

        public int RoleID
        {
            get { return role_id; }
            set { role_id = value; }
        }
        public int CollegeID
        {
            get { return college_id; }
            set { college_id = value; }
        }
        public int ApplicationID
        {
            get { return application_id; }
            set { application_id = value; }
        }
        public int UserID
        {
            get { return user_id; }
            set { user_id = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Update session roles for union-of-roles model
                RoleAccessControl.UpdateSessionRoles();

                sqlMenu.SelectParameters["CollegeID"].DefaultValue = CollegeID.ToString();

                // CRITICAL FIX: Enhanced role ID resolution for menu display
                int menuRoleId = GetMenuRoleId();
                sqlMenu.SelectParameters["RoleID"].DefaultValue = menuRoleId.ToString();

                sqlMenu.SelectParameters["ApplicationID"].DefaultValue = ApplicationID.ToString();
                sqlMenu.SelectParameters["UserID"].DefaultValue = UserID.ToString();
                hfUserID.Value = UserID.ToString();

                System.Diagnostics.Debug.WriteLine($"TreeviewMenu: Loading menu for User {UserID}, College {CollegeID}, Role {menuRoleId}");
            }

            this.PreRender += Page_PreRender;
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            HideSpecificMenuItems();
        }

        private void HideSpecificMenuItems()
        {
            foreach (RadTreeNode node in rtvMenu.GetAllNodes())
            {
                if (node.Text == "Programs of Study")
                {
                    node.Visible = false;
                    // Also hide any child nodes if they exist
                    foreach (RadTreeNode childNode in node.Nodes)
                    {
                        childNode.Visible = false;
                    }
                }
            }
        }

        /// <summary>
        /// CRITICAL FIX: Gets the appropriate role ID for menu display
        /// This addresses the issue: "when accessing any other college as a superuser, the menu is blank"
        /// </summary>
        private int GetMenuRoleId()
        {
            try
            {
                // ENHANCED FIX: Check for superuser/district admin first to prioritize their access
                bool isSuperUser = Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]);
                bool isDistrictAdmin = Session["DistrictAdministrator"] != null && Convert.ToBoolean(Session["DistrictAdministrator"]);

                System.Diagnostics.Debug.WriteLine($"TreeviewMenu: User {UserID}, College {CollegeID}, SuperUser: {isSuperUser}, DistrictAdmin: {isDistrictAdmin}");

                // For superusers accessing other colleges, always find the best available role
                if (isSuperUser || isDistrictAdmin)
                {
                    int bestRoleId = GetBestRoleForSuperUser(CollegeID);
                    if (bestRoleId > 0)
                    {
                        System.Diagnostics.Debug.WriteLine($"TreeviewMenu: SuperUser using role ID {bestRoleId} for college {CollegeID}");
                        return bestRoleId;
                    }
                }

                // Try to use the session roles if available (for regular users)
                var sessionRoles = Session["UserRoles"] as List<string>;
                if (sessionRoles != null && sessionRoles.Count > 0)
                {
                    // WORKAROUND: Directly fallback to current RoleID property
                    int activeRoleId = RoleID; // fallback to current RoleID property

                    System.Diagnostics.Debug.WriteLine($"TreeviewMenu: Using active role ID {activeRoleId} from session roles");
                    return activeRoleId;
                }

                // Try to use the current RoleID property if it's valid for this college
                if (RoleID > 0 && IsRoleValidForCollege(RoleID, CollegeID))
                {
                    System.Diagnostics.Debug.WriteLine($"TreeviewMenu: Using current role ID {RoleID}");
                    return RoleID;
                }

                // Try to find any role for this user in this college
                int anyRoleId = GetAnyUserRoleForCollege(UserID, CollegeID);
                if (anyRoleId > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"TreeviewMenu: Using any available role ID {anyRoleId} for user {UserID} in college {CollegeID}");
                    return anyRoleId;
                }

                // Final fallback - use the RoleID property even if it might not be perfect
                System.Diagnostics.Debug.WriteLine($"TreeviewMenu: Using fallback role ID {RoleID} (may not be optimal)");
                return RoleID;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in GetMenuRoleId: {ex.Message}");
                return RoleID; // Fallback to original behavior
            }
        }

        /// <summary>
        /// Checks if a role ID is valid for the specified college
        /// </summary>
        private bool IsRoleValidForCollege(int roleId, int collegeId)
        {
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    var cmd = new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM ROLES WHERE RoleID = @RoleID AND CollegeID = @CollegeID", connection);
                    cmd.Parameters.AddWithValue("@RoleID", roleId);
                    cmd.Parameters.AddWithValue("@CollegeID", collegeId);
                    connection.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the best available role for a superuser in the specified college
        /// </summary>
        private int GetBestRoleForSuperUser(int collegeId)
        {
            try
            {
                // Priority order for superuser roles (highest privilege first)
                string[] preferredRoles = { "Ambassador", "Initiator", "Articulation Officer", "Student Intake Aide" };

                using (var connection = new System.Data.SqlClient.SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    foreach (string roleName in preferredRoles)
                    {
                        var cmd = new System.Data.SqlClient.SqlCommand("SELECT TOP 1 RoleID FROM ROLES WHERE CollegeID = @CollegeID AND RoleName = @RoleName", connection);
                        cmd.Parameters.AddWithValue("@CollegeID", collegeId);
                        cmd.Parameters.AddWithValue("@RoleName", roleName);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            return Convert.ToInt32(result);
                        }
                    }

                    // If no preferred roles found, get any role for this college
                    var anyCmd = new System.Data.SqlClient.SqlCommand("SELECT TOP 1 RoleID FROM ROLES WHERE CollegeID = @CollegeID ORDER BY RoleID", connection);
                    anyCmd.Parameters.AddWithValue("@CollegeID", collegeId);
                    var anyResult = anyCmd.ExecuteScalar();
                    if (anyResult != null)
                    {
                        return Convert.ToInt32(anyResult);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in GetBestRoleForSuperUser: {ex.Message}");
            }

            return 0;
        }

        /// <summary>
        /// Gets any role for the specified user in the specified college
        /// </summary>
        private int GetAnyUserRoleForCollege(int userId, int collegeId)
        {
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    // First try to find a role from ROLES_USER table
                    var cmd = new System.Data.SqlClient.SqlCommand(@"
                        SELECT TOP 1 r.RoleID 
                        FROM ROLES r 
                        INNER JOIN ROLES_USER ru ON r.RoleID = ru.RoleID 
                        WHERE ru.UserID = @UserID AND r.CollegeID = @CollegeID
                        ORDER BY r.RoleID", connection);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@CollegeID", collegeId);

                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }

                    // Then try to find a role from TBLUSERS table
                    var userCmd = new System.Data.SqlClient.SqlCommand(@"
                        SELECT TOP 1 r.RoleID 
                        FROM ROLES r 
                        INNER JOIN TBLUSERS u ON r.RoleID = u.RoleID 
                        WHERE u.UserID = @UserID AND r.CollegeID = @CollegeID
                        ORDER BY r.RoleID", connection);
                    userCmd.Parameters.AddWithValue("@UserID", userId);
                    userCmd.Parameters.AddWithValue("@CollegeID", collegeId);

                    var userResult = userCmd.ExecuteScalar();
                    if (userResult != null)
                    {
                        return Convert.ToInt32(userResult);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in GetAnyUserRoleForCollege: {ex.Message}");
            }

            return 0;
        }

        protected void rtvMenu_ContextMenuItemClick(object sender, RadTreeViewContextMenuEventArgs e)
        {
            RadTreeNode clickedNode = e.Node;
            switch (e.MenuItem.Value)
            {
                case "Add":
                    if (clickedNode.NavigateUrl != "")
                    {
                        norco_db.UpdateFavorite(Convert.ToInt32(hfUserID.Value), Convert.ToInt32(clickedNode.Value));
                        sqlMenu.DataBind();
                        rtvMenu.DataBind();
                        Response.Redirect(Request.RawUrl);
                    }
                    break;
            }
        }

    }
}

