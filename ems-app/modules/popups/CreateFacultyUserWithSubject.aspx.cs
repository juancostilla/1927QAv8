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

public partial class CreateFacultyUserWithSubject : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // handles logic to load primary role label text (faculty user primary role) for new user
            LoadPrimaryRole();
        }
    }

    private void LoadPrimaryRole()
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT RoleName FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.[CollegeID] = @CollegeID AND RoleName = 'Faculty'";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CollegeID", Session["CollegeID"]);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        rlPrimaryRole.Text = "Primary Role: " + reader["RoleName"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }

    protected void rbAddFacultyUser_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            if (true)
            {
                // register faculty user with subject
                ScriptManager.RegisterStartupScript(this, this.GetType(), "refreshParentAndClose", "refreshParentAndClose();", true);
            }
            else
            {
                Debug.WriteLine("Failed.");
            }
        }
    }
}
