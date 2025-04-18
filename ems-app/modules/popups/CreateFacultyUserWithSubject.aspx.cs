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
using ems_app;
using ems_app.Utility;
using System.Collections.Generic;
using System.Linq;
using ems_app.Controllers;

public class CollegeFacultyRole
{
    public int RoleID { get; set; }
    public string RoleName { get; set; }
}

public partial class CreateFacultyUserWithSubject : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Retrieve the subject IDs from the URL
            string subjectIdsParam = Request.QueryString["subjectIDs"];
            // Split the comma-separated string into an array of strings
            string[] subjectIdsArray = subjectIdsParam.Split('-');
            // Convert the array of strings to a list of integers
            List<int> subjectIds = subjectIdsArray.Select(int.Parse).ToList();
            // Populate the RadComboBox with subject IDs
            foreach (int subjectId in subjectIds)
            {
                RadComboBoxItem item = new RadComboBoxItem(GetSubjectName(subjectId), subjectId.ToString());
                rcbSubjectIds.Items.Add(item);
            }
            // Automatically select the only item if there is just one item
            if (rcbSubjectIds.Items.Count == 1)
            {
                rcbSubjectIds.Items[0].Checked = true;
                rcbSubjectIds.Enabled = false; // Disable the combobox to prevent deselection
                rlAutoAssignSubject.Visible = true;
                rlAutoAssignSubject.Text = $"Subject: {GetSubjectName(subjectIds[0])}";
            }
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
        {
            SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
        }
    }
    protected void rcbSubjectIds_OnSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        foreach (RadComboBoxItem item in rcbSubjectIds.CheckedItems)
        {
            string subjectName = item.Text;
            string subjectId = item.Value;
            Debug.WriteLine($"Selected Subject: {subjectName}, Subject ID: {subjectId}");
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

    protected void rbAddFacultyUser_Click(object sender, EventArgs e)
    {
        Page.Validate();
        if (Page.IsValid)
        {
            // generate password (in background)
            string newFacultyUserGeneratedPassword = autoGeneratePassword();
            var insertUser = ems_app.Controllers.User.InsertUser(
                userName: rtbUserName.Text,
                password: GlobalUtil.Encrypt(newFacultyUserGeneratedPassword),
                firstName: rtbFirstName.Text,
                lastName: rtbLastName.Text,
                email: rtbEmail.Text,
                roleID: GetCollegeFacultyRoleIdAndName().RoleID,
                collegeID: Convert.ToInt32(Session["CollegeID"]),
                automaticNotify: true,
                welcome: true,
                superUser: false,
                districtAdministrator: false,
                enable2FAForTesting: false
            );
            // successful user insertion
            if (insertUser > 0)
            {
                // send email to faculty user with credentials
                sendCredentialsEmail("User Credentials", newFacultyUserGeneratedPassword);
                // assign selected subject(s) to faculty user
                int userId = GetUserIDFromUserName(rtbUserName.Text);
                foreach (RadComboBoxItem item in rcbSubjectIds.CheckedItems)
                {
                    int subjectId = Convert.ToInt32(item.Value);
                    UpdateFacultyUserWithSpecifiedSubject(userId, subjectId);
                }
                // return to parent page
                ScriptManager.RegisterStartupScript(this, this.GetType(), "refreshParentAndClose", "refreshParentAndClose();", true);
            }
            // user already exists 
            else
            {
                string userExistMessage = Resources.Messages.UserExist;
                cvAllFields.IsValid = false;
                cvAllFields.ErrorMessage = userExistMessage;
            }
        }
    }

    private string autoGeneratePassword()
    {
        PasswordGenerator passwordGenerator = new PasswordGenerator();
        return passwordGenerator.getNewAutoGeneratedPassword();
    }

    private void sendCredentialsEmail(string subject, string generatedPassword)
    {
        var decryptedPwd = generatedPassword;
        var _subject = subject;
        var _body = GetEmailBody_Password(generatedPassword);
        var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
        var _to = rtbEmail.Text;
        var _cc = rtbEmail.Text; // GlobalUtil.ReadSetting("SystemNotificationEmail");
        var _isBodyHtml = true;
        GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml);
    }
    private string GetEmailBody_Password(string generatedPassword)
    {
        var _body = "";
        var userName = rtbUserName.Text.Trim();
        var decryptedPwd = generatedPassword;
        var siteName = HttpContext.Current.Request.Url.Host;
        var college = Session["College"].ToString().Trim();
        var roleName = GetCollegeFacultyRoleIdAndName().RoleName.Trim();
        _body += $"<p>College : {college}</p><p>Role : {roleName}</p><p>Username : {userName}</p><p>Password : {decryptedPwd}</p>";
        _body += $"<br /> <a href='{siteName}/modules/security/Login.aspx'>Click here to Sign into MAP</a>";
        return _body;
    }

    private CollegeFacultyRole GetCollegeFacultyRoleIdAndName()
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT r.RoleID, r.RoleName FROM [ROLES] r LEFT OUTER JOIN Stages S ON R.RoleID = S.RoleId WHERE r.[CollegeID] = @CollegeID AND RoleName = 'Faculty'";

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
                        return new CollegeFacultyRole
                        {
                            RoleID = Convert.ToInt32(reader["RoleID"]),
                            RoleName = reader["RoleName"].ToString()
                        };
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error: " + ex.Message);
                }
            }
        }

        return null;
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

    private int GetUserIDFromUserName(string userName)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT UserID FROM TBLUSERS WHERE UserName = @UserName";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserName", userName);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error: " + ex.Message);
                }
            }
        }
        return -1;
    }

    protected void ValidateAllFields(object source, ServerValidateEventArgs args)
    {
        bool isValid = true;
        List<string> errorFields = new List<string>();

        if (string.IsNullOrWhiteSpace(rtbFirstName.Text))
        {
            isValid = false;
            errorFields.Add("First Name");
        }

        if (string.IsNullOrWhiteSpace(rtbLastName.Text))
        {
            isValid = false;
            errorFields.Add("Last Name");
        }

        if (string.IsNullOrWhiteSpace(rtbEmail.Text))
        {
            isValid = false;
            errorFields.Add("Email");
        }

        if (string.IsNullOrWhiteSpace(rtbUserName.Text))
        {
            isValid = false;
            errorFields.Add("User Name");
        }

        if (rcbSubjectIds.CheckedItems.Count == 0)
        {
            isValid = false;
            errorFields.Add("At Least One Subject");
        }

        args.IsValid = isValid;

        if (!isValid)
        {
            string errorMessage;
            if (errorFields.Count == 1)
            {
                errorMessage = errorFields[0] + " is required.";
            }
            else
            {
                errorMessage = string.Join(", ", errorFields.Take(errorFields.Count - 1));
                errorMessage += " and " + errorFields.Last() + " is required.";
            }
            cvAllFields.ErrorMessage = errorMessage;
        }
    }

}
