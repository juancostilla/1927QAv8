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
            // retrieve the selected subject as subject ID via url
            int subject_id = Convert.ToInt32(Request.QueryString["subjectID"]);
            // pass in the selected subject as subject ID to the stored procedure to properly databind rcbFacultyUsersWithNonspecifiedSubject
            sdsGetFacultyUsersWithNonspecifiedSubject.SelectParameters.Add("SubjectID", DbType.Int32, Request.QueryString["subjectID"]);
            // preload faculty users with no specified subject dropdown
            rcbFacultyUsersWithNonspecifiedSubject.DataBind();
            // handles logic for updating the subject name for the no faculty user for subject alert
            rlAutoAssignSubject.Text = $"{GetSubjectName(subject_id)}";
        }
    }

    private string GetSubjectName(int subject_id)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT subject FROM tblSubjects WHERE subject_id = @SubjectID";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SubjectID", subject_id);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        string subject = result.ToString();
                        return subject;
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                }
            }
        }

        return "";
    }

    protected void rbAssignExistingUser_Click(object sender, EventArgs e)
    {
        if (int.TryParse(rcbFacultyUsersWithNonspecifiedSubject.SelectedValue, out int selectedUserId))
        {
            UpdateFacultyUserWithSpecifiedSubject(selectedUserId, Convert.ToInt32(Request.QueryString["subjectID"]));
            // Register the script to refresh the parent window and close the RadWindow
            ScriptManager.RegisterStartupScript(this, this.GetType(), "refreshParentAndClose", "refreshParentAndClose();", true);
        }
        else
        {
            rlErrorValidationMessage.Visible = true;
        }
    }


    private void UpdateFacultyUserWithSpecifiedSubject(int userId, int subject_id)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("UpdateFacultyUserWithSpecifiedSubject", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@SubjectID", subject_id);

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
