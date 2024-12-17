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

public partial class ArticulationPresubmission : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // pre-load all data needed
            rgFacultyUsers.DataBind();
            rgArticulationOfficers.DataBind();
            // update text in the no faculty for subject alert
            UpdateNoFacultyUsersForSubjectLabel(Convert.ToInt32(Session["SelectedCourseAsOutlineID"]));
            // handles logic to make the alert and radgrid visible and hide the grid if there are no faculty users for the selected course's subject
            CheckFacultyUsersForSubject();
            // handles logic to make the alert and radgrid visible and hide the grid if there are no articulation officers
            CheckArticulationOfficers();
            // handles disabling/enabling the Assign Existing User button based on if there are faculty users for that dont have the subject
            ToggleAssignExistingUserButtonBasedOnFacultyUsersForNonsubject();
            // handles disabling/enabling the submit button based on if there are faculty users for the subject or not and if there are articulation officers or not
            ToggleSubmitButton();
        }
    }

    private void UpdateNoFacultyUsersForSubjectLabel(int selectedCourseId)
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
                        rlNoFacultyUserForSubjectAlertText.Text = $"No faculty user is assigned to the subject area: {subject}";
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                }
            }
        }
    }

    private void CheckFacultyUsersForSubject()
    {
        if (rgFacultyUsers.Items.Count > 0)
        {
            rgFacultyUsers.Visible = true;
            noFacultyUserForSubjectAlert.Visible = false;
        }
        else
        {
            rgFacultyUsers.Visible = false;
            noFacultyUserForSubjectAlert.Visible = true;
        }
    }

    private void CheckArticulationOfficers()
    {
        if (rgArticulationOfficers.Items.Count > 0)
        {
            rgArticulationOfficers.Visible = true;
            noArticulationOfficersAlert.Visible = false;
        }
        else
        {
            rgArticulationOfficers.Visible = false;
            noArticulationOfficersAlert.Visible = true;
        }
    }

    private void ToggleAssignExistingUserButtonBasedOnFacultyUsersForNonsubject()
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("GetFacultyUsersWithNonspecifiedSubject", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CollegeID", Session["CollegeID"]);
                command.Parameters.AddWithValue("@OutlineID", Session["SelectedCourseAsOutlineID"]);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            rbAssignExistingUser.Enabled = true;
                        }
                        else
                        {
                            rbAssignExistingUser.Enabled = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine("Error executing stored procedure: " + ex.Message);
                }
            }
        }
    }

    private void ToggleSubmitButton()
    {
        if (rgFacultyUsers.Items.Count > 0 && rgArticulationOfficers.Items.Count > 0 )
        {
            rbSubmit.Enabled = true;
        }
        else
        {
            rbSubmit.Enabled = false;
        }
    }
}
