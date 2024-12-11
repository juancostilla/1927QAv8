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
            // handles logic for updating the subject name for the no faculty user for subject alert
            UpdateNoFacultyUsersForSubjectLabel(Convert.ToInt32(Session["SelectedCourseAsOutlineID"]));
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
