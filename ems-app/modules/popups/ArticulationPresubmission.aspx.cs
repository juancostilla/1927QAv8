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
            GetSubjectName(Convert.ToInt32(Session["SelectedCourseAsOutlineID"]));
            CheckFacultyUsers();
            CheckGridItems();
        }
    }

    // handles logic to toggle the facultly user alert
    private void CheckFacultyUsers()
    {
        rgFacultyUsers.DataBind();
        if (rgFacultyUsers.Items.Count > 0)
        {
            rgFacultyUsers.Visible = true;
            attentionBox.Visible = false;
        }
        else
        {
            rgFacultyUsers.Visible = false;
            attentionBox.Visible = true;
        }
    }

    // handles logic for getting the subject name for the faculty user alert
    private void GetSubjectName(int selectedCourseId)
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
                        rlAttentionText.Text = $"No faculty user is assigned to the subject area: {subject}";
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                }
            }
        }
    }

    protected void cvFacultyUserSelection_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = !string.IsNullOrEmpty(rddlFacultyUsersWithNonspecifiedSubject.SelectedValue);
    }

    protected void rbAssignExistingUser_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            if (int.TryParse(rddlFacultyUsersWithNonspecifiedSubject.SelectedValue, out int selectedUserId))
            {
                int outlineId = Convert.ToInt32(Session["SelectedCourseAsOutlineID"]);
                UpdateFacultyUserWithSpecifiedSubject(selectedUserId, outlineId);
                Response.Redirect(Request.RawUrl);
            }
            else
            {
                Debug.WriteLine("Failed to convert selected user ID to an integer.");
            }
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

    private void CheckGridItems()
    {
        if (rgFacultyUsers.Items.Count == 0)
        {
            rbSubmit.Enabled = false;
        }
        else
        {
            rbSubmit.Enabled = true;
        }
    }
}
