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
using System.Diagnostics;
using System.Data.SqlClient;

public partial class UpdateFacultyUserWithSubject : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // retrieve the selected course as outline ID via url
            int selectedCourseAsOutlineID = Convert.ToInt32(Request.QueryString["outlineID"]);
            // pass in the selected course as outline ID to the stored procedure to properly databind rcbFacultyUsersWithNonspecifiedSubject
            sdsGetFacultyUsersWithNonspecifiedSubject.SelectParameters.Add("OutlineID", DbType.Int32, Request.QueryString["outlineID"]);
            // preload faculty users with no specified subject dropdown
            rcbFacultyUsersWithNonspecifiedSubject.DataBind();
            // handles logic for updating the subject name for the no faculty user for subject alert
            UpdateAutoAssignSubjectLabel(selectedCourseAsOutlineID);
        }
    }

    private void UpdateAutoAssignSubjectLabel(int selectedCourseId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT ts.subject FROM Course_IssuedForm cif JOIN tblSubjects ts ON ts.subject_id = cif.subject_id WHERE outline_id = @OutlineID";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@OutlineID", selectedCourseId);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        string subject = result.ToString();
                        rlAutoAssignSubject.Text = $"{subject}";
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                }
            }
        }
    }

    protected void rbAssignExistingUser_Click(object sender, EventArgs e)
    {
        if (int.TryParse(rcbFacultyUsersWithNonspecifiedSubject.SelectedValue, out int selectedUserId))
        {
            UpdateFacultyUserWithSpecifiedSubject(selectedUserId, Convert.ToInt32(Request.QueryString["outlineID"]));
            // Register the script to refresh the parent window and close the RadWindow
            ScriptManager.RegisterStartupScript(this, this.GetType(), "refreshParentAndClose", "refreshParentAndClose();", true);
        }
        else
        {
            rlErrorValidationMessage.Visible = true;
        }
    }


    private void UpdateFacultyUserWithSpecifiedSubject(int userId, int outlineId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("UpdateFacultyUserWithSpecifiedSubject", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@OutlineID", outlineId);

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

    protected void rcbFacultyUsersWithNonspecifiedSubject_OnSelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        rlErrorValidationMessage.Visible = false;
    }
}
