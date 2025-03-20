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
using System.Collections.Generic;
using System.Linq;
using ems_app.Controllers;

public partial class UpdateFacultyUserWithSubject : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // preload faculty users with no specified subject dropdown
            rcbCollegeUsers.DataBind();
        }
    }
    protected void Page_Init(object sender, EventArgs e)
    {
        if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
        {
            SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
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
        if (int.TryParse(rcbCollegeUsers.SelectedValue, out int selectedUserId))
        {
            // if user does not have faculty role, assign it as additional role
            if (!UserHasFacultyRole(selectedUserId))
            {
                UpdateUserWithFacultyRole(selectedUserId, GetCollegeFacultyRoleID(Convert.ToInt32(Session["CollegeID"])));
            }
            // then, this guarantees user has faculty role (main or additional) to then assign subjects
            foreach (RadComboBoxItem item in rcbSubjectIds.CheckedItems)
            {
                int subjectId = Convert.ToInt32(item.Value);
                UpdateFacultyUserWithSpecifiedSubject(selectedUserId, subjectId);
            }
            // Register the script to refresh the parent window and close the RadWindow
            ScriptManager.RegisterStartupScript(this, this.GetType(), "refreshParentAndClose", "refreshParentAndClose();", true);
        }
        else
        {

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

    protected void rcbCollegeUsers_OnSelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        // Clear any existing items to be reloaded for the new selected user
        rcbSubjectIds.Items.Clear();
        // check if selected user has faculty role (main or additional)
        int selectedUserId;
        if (int.TryParse(e.Value, out selectedUserId))
        {
            attentionNeededBox.Visible = true;
            if (UserHasFacultyRole(selectedUserId))
            {
                // User has the 'Faculty' role
                // since user has faculty role, could potentially have subjects assigned to them
                List<int> userAssignedSubjectIds = GetFacultyUserSubjectIds(selectedUserId);
                // Retrieve the subject IDs from the URL
                string subjectIdsParam = Request.QueryString["subjectIDs"];
                // Split the comma-separated string into an array of strings
                string[] subjectIdsArray = subjectIdsParam.Split('-');
                // Convert the array of strings to a list of integers
                List<int> subjectIds = subjectIdsArray.Select(int.Parse).ToList();

                // Remove any subject IDs that are in userAssignedSubjectIds from availableSubjectIds
                List<int> availableSubjectIds = subjectIds.Except(userAssignedSubjectIds).ToList();
                // Populate the RadComboBox with the remaining available subject IDs
                foreach (int subjectId in availableSubjectIds)
                {
                    RadComboBoxItem item = new RadComboBoxItem(GetSubjectName(subjectId), subjectId.ToString());
                    rcbSubjectIds.Items.Add(item);
                }

                // if no subjects, means user selected has all available subjects assigned to them
                if (rcbSubjectIds.Items.Count <= 0)
                {
                    rcbSubjectIds.Enabled = false;
                    rbAssignExistingUser.Enabled = false;
                    attentionNeededBox.Attributes["class"] = "error-box";
                    rlNoFacultyUserForSubjectAlertHeader.Text = "Attention needed";
                    rlNoFacultyUserForSubjectAlertHeader.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B10000");
                    rlNoFacultyUserForSubjectAlertText.Text = "This faculty user is already assigned the necessary discipline(s).";
                    rlNoFacultyUserForSubjectAlertText.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B10000");
                }
                // Automatically select the only subject if there is just one item
                else if (rcbSubjectIds.Items.Count == 1)
                {
                    rcbSubjectIds.Items[0].Checked = true;
                    rcbSubjectIds.Enabled = false; // Disable the combobox to prevent deselection
                    rbAssignExistingUser.Enabled = true;
                    attentionNeededBox.Attributes["class"] = "attention-box";
                    rlNoFacultyUserForSubjectAlertHeader.Text = "Attention needed";
                    rlNoFacultyUserForSubjectAlertHeader.ForeColor = System.Drawing.ColorTranslator.FromHtml("#9B6205");
                    rlNoFacultyUserForSubjectAlertText.Text = $"The selected user has faculty assigned as a role. {GetSubjectName(Convert.ToInt32(rcbSubjectIds.Items[0].Value))} will be automatically assigned.";
                    rlNoFacultyUserForSubjectAlertText.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B18430");
                }
                // multiple subjects available to choose
                else
                {
                    rcbSubjectIds.Enabled = true;
                    rbAssignExistingUser.Enabled = false;
                    attentionNeededBox.Attributes["class"] = "attention-box";
                    rlNoFacultyUserForSubjectAlertHeader.Text = "Attention needed";
                    rlNoFacultyUserForSubjectAlertHeader.ForeColor = System.Drawing.ColorTranslator.FromHtml("#9B6205");
                    rlNoFacultyUserForSubjectAlertText.Text = $"The selected faculty user has multiple available subjects to assign to them. Please select at least one subject to assign to them to continue.";
                    rlNoFacultyUserForSubjectAlertText.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B18430");
                }
            }
            else
            {
                // User does not have the 'Faculty' role
                // since user does not have faculty role, load all subjects for selection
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
                // should not happen, but if no subjects are available, disable the combobox and radio button
                if (rcbSubjectIds.Items.Count <= 0)
                {
                    rcbSubjectIds.Enabled = false;
                    rbAssignExistingUser.Enabled = false;
                }
                // Automatically select the only subject if there is just one item
                else if (rcbSubjectIds.Items.Count == 1)
                {
                    rcbSubjectIds.Items[0].Checked = true;
                    rcbSubjectIds.Enabled = false; // Disable the combobox to prevent deselection
                    rbAssignExistingUser.Enabled = true;
                    attentionNeededBox.Attributes["class"] = "attention-box";
                    rlNoFacultyUserForSubjectAlertHeader.Text = "Attention needed";
                    rlNoFacultyUserForSubjectAlertHeader.ForeColor = System.Drawing.ColorTranslator.FromHtml("#9B6205");
                    rlNoFacultyUserForSubjectAlertText.Text = $"The selected user does not have Faculty as a role. The Faculty role and {GetSubjectName(Convert.ToInt32(rcbSubjectIds.Items[0].Value))} subject will be automatically assigned.";
                    rlNoFacultyUserForSubjectAlertText.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B18430");
                }
                // multiple subjects available to choose
                else
                {
                    rcbSubjectIds.Enabled = true;
                    rbAssignExistingUser.Enabled = false;
                    attentionNeededBox.Attributes["class"] = "attention-box";
                    rlNoFacultyUserForSubjectAlertHeader.Text = "Attention needed";
                    rlNoFacultyUserForSubjectAlertHeader.ForeColor = System.Drawing.ColorTranslator.FromHtml("#9B6205");
                    rlNoFacultyUserForSubjectAlertText.Text = $"The selected user does not have Faculty as a role and has multiple available subjects to assign to them. The Faculty role will be automatically assigned and please select at least one subject to assign to them to continue.";
                    rlNoFacultyUserForSubjectAlertText.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B18430");
                }
            }
        }
    }

    protected void rcbSubjectIds_OnSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        // Enable the assign exister user button if at least one subject is selected
        rbAssignExistingUser.Enabled = rcbSubjectIds.CheckedItems.Count > 0;
    }

    private bool UserHasFacultyRole(int userId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = @"SELECT RoleName FROM TBLUSERS u JOIN ROLES_USER ru ON u.UserID = ru.UserID JOIN roles r ON ru.RoleID = r.RoleID WHERE u.UserID = @UserID AND RoleName = 'Faculty' AND u.Active = 1";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserID", userId);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result != null;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error checking user role: " + ex.Message);
                    return false;
                }
            }
        }
    }

    private List<int> GetFacultyUserSubjectIds(int userId)
    {
        List<int> subjectIds = new List<int>();
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = @"SELECT s.subject_id FROM TBLUSERS u JOIN ROLES_USER ru ON u.UserID = ru.UserID JOIN roles r ON ru.RoleID = r.RoleID JOIN UserSubjects us ON us.UserID = u.UserID JOIN tblSubjects s ON s.subject_id = us.SubjectID WHERE u.UserID = @UserID AND r.RoleName = 'Faculty' AND u.Active = 1";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserID", userId);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            subjectIds.Add(reader.GetInt32(0));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error retrieving subject IDs: " + ex.Message);
                }
            }
        }

        return subjectIds;
    }

    private int GetCollegeFacultyRoleID(int collegeID)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT TOP 1 r.RoleId FROM [ROLES] r LEFT OUTER JOIN Stages S ON r.RoleID = S.RoleId WHERE r.[CollegeID] = @CollegeID AND r.RoleName = 'Faculty' ORDER BY r.RoleID";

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

    private void UpdateUserWithFacultyRole(int userId, int roleId)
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
}
