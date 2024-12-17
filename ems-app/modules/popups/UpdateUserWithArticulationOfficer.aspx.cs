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

public partial class UpdateUserWithArticulationOfficer : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // handles logic for updating the role name for the no ao user alert
            UpdateAutoAssignArticulationOfficerLabel(Convert.ToInt32(Session["CollegeID"]));
        }
    }

    private void UpdateAutoAssignArticulationOfficerLabel(int collegeID)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT TOP 1 r.RoleName FROM [ROLES] r LEFT OUTER JOIN Stages S ON r.RoleID = S.RoleId WHERE r.[CollegeID] = @CollegeID AND r.RoleName = 'Articulation Officer' ORDER BY r.RoleID";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CollegeID", collegeID);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        string subject = result.ToString();
                        rlAutoAssignArticulationOfficer.Text = $"{subject}";
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                }
            }
        }
    }

    protected void rbAssignExistingUserArticulationOfficer_Click(object sender, EventArgs e)
    {
        if (int.TryParse(rcbUsersWithoutArticulationOfficer.SelectedValue, out int selectedUserId))
        {
            Debug.WriteLine("Selected User ID: " + selectedUserId);
            // Register the script to refresh the parent window and close the RadWindow
            ScriptManager.RegisterStartupScript(this, this.GetType(), "refreshParentAndClose", "refreshParentAndClose();", true);
        }
        else
        {
            rlErrorValidationMessage.Visible = true;
        }
    }

    protected void rcbUsersWithoutArticulationOfficer_OnSelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        rlErrorValidationMessage.Visible = false;
    }
}
