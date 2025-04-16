using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Diagnostics;
using ems_app.Controllers;
public partial class UpdateUserWithArticulationOfficer : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
    }
    protected void Page_Init(object sender, EventArgs e)
    {
        if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
        {
            SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
        }
    }
    protected void rbAssignExistingUserArticulationOfficer_Click(object sender, EventArgs e)
    {
        if (int.TryParse(rcbUsersWithoutArticulationOfficer.SelectedValue, out int selectedUserId))
        {
            UpdateUserWithArticulationOfficerRole(selectedUserId, GetCollegeArticulationOfficerRoleID(Convert.ToInt32(Session["CollegeID"])));
            // Register the script to refresh the parent window and close the RadWindow
            ScriptManager.RegisterStartupScript(this, this.GetType(), "refreshParentAndClose", "refreshParentAndClose();", true);
        }
    }

    private void UpdateUserWithArticulationOfficerRole(int userId, int roleId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("UpdateUserWithSpecifiedRole", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@RoleID", roleId);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error executing stored procedure: " + ex.Message);
                }
            }
        }
    }

    protected void rcbUsersWithoutArticulationOfficer_OnSelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        // Check if a user is selected
        if (!string.IsNullOrEmpty(e.Value))
        {
            // Enable the button
            rbAssignExistingUserArticulationOfficer.Enabled = true;
        }
        else
        {
            // Disable the button if no user is selected
            rbAssignExistingUserArticulationOfficer.Enabled = false;
        }
    }

    private int GetCollegeArticulationOfficerRoleID(int collegeID)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT TOP 1 r.RoleId FROM [ROLES] r LEFT OUTER JOIN Stages S ON r.RoleID = S.RoleId WHERE r.[CollegeID] = @CollegeID AND r.RoleName = 'Articulation Officer' ORDER BY r.RoleID";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CollegeID", collegeID);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int roleId))
                    {
                        return roleId;
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                }
            }
        }
        return -1;
    }
}
