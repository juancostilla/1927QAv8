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
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

public partial class ArticulationPresubmission : System.Web.UI.Page 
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
            // parse outline ids (same as subject IDs)
            string outlineIdsParam = Request.QueryString["outlineIDs"];
            string[] outlineIdsArray = outlineIdsParam.Split('-');
            List<int> outlineIds = outlineIdsArray.Select(int.Parse).ToList();
            // update the navigate url for the create and update faculty user with subject to pass in the selected subject as subject ID as those popups use it too
            rwCreateFacultyUserWithSubject.NavigateUrl = $"CreateFacultyUserWithSubject.aspx?subjectIDs={Request.QueryString["subjectIDs"]}";
            rwUpdateFacultyUserWithSubject.NavigateUrl = $"UpdateFacultyUserWithSubject.aspx?subjectIDs={Request.QueryString["subjectIDs"]}";
            // pre-load all data needed
            LoadFacultyUsersWithSubjectRadGridsAndAlert(subjectIds);
            LoadArticulationOfficersRadGridAndAlert();
            // handles bypass stages
            bool manuallySkipFaculty = false;
            bool manuallySkipArticulationOfficer = false;
            if (Request.QueryString["sendToStage"] != null)
            {
                
                if (Request.QueryString["sendToStage"].Equals("ArticulationOfficer"))
                {
                    manuallySkipFaculty = true;
                }
                else if (Request.QueryString["sendToStage"].Equals("Implementation"))
                {
                    manuallySkipFaculty = true;
                    manuallySkipArticulationOfficer = true;
                }
            }
            ToggleElementsBasedOnBypassStages(subjectIds, manuallySkipFaculty, manuallySkipArticulationOfficer);
            // handles shared curriculum popup with outline (course) ids
            HandleSharedCurriculum(outlineIds);
        }
    }

    private void LoadFacultyUsersWithSubjectRadGridsAndAlert(List<int> subjectIds)
    {
        // Initialize a StringBuilder to collect subject names
        var subjectNames = new System.Text.StringBuilder();
        // Loop through each subject ID and create a RadGrid for each
        foreach (int subjectId in subjectIds)
        {
            // Create a new SqlDataSource for the specific subject radgrid
            SqlDataSource sdsGetCollegeFacultyUsersWithSubject = new SqlDataSource();
            sdsGetCollegeFacultyUsersWithSubject.ID = $"sdsGetCollegeFacultyUsersWithSubject_{subjectId}";
            sdsGetCollegeFacultyUsersWithSubject.ConnectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            sdsGetCollegeFacultyUsersWithSubject.SelectCommand = "GetCollegeFacultyUsersWithSubject";
            sdsGetCollegeFacultyUsersWithSubject.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
            sdsGetCollegeFacultyUsersWithSubject.SelectParameters.Add("CollegeID", DbType.Int32, Session["CollegeID"].ToString());
            sdsGetCollegeFacultyUsersWithSubject.SelectParameters.Add("SubjectID", DbType.Int32, subjectId.ToString());
            this.Page.Controls.Add(sdsGetCollegeFacultyUsersWithSubject);
            // Create a new subject RadGrid attached to the corresponding SqlDataSource
            RadGrid rgFacultyUsers = new RadGrid();
            rgFacultyUsers.ID = $"rgFacultyUsers_{subjectId}";
            rgFacultyUsers.DataSourceID = sdsGetCollegeFacultyUsersWithSubject.ID;
            rgFacultyUsers.AutoGenerateColumns = false;
            rgFacultyUsers.ClientSettings.Scrolling.AllowScroll = true;
            rgFacultyUsers.ClientSettings.Scrolling.ScrollHeight = Unit.Pixel(200);
            rgFacultyUsers.MasterTableView.Columns.Add(new GridBoundColumn
            {
                DataField = "FullName",
                HeaderText = "Full Name"
            });
            rgFacultyUsers.MasterTableView.Columns.Add(new GridBoundColumn
            {
                DataField = "Email",
                HeaderText = "Email"
            });
            rgFacultyUsers.MasterTableView.Columns.Add(new GridBoundColumn
            {
                DataField = "Subject",
                HeaderText = "Subject"
            });
            // Add the RadGrid to the faculty user with subject container
            facultyUserWithSubjectRadGrids.Controls.Add(rgFacultyUsers);
            rgFacultyUsers.DataBind();
            // hide radgrid of specific subject and add to no faculty user of subject text for that subject
            if (rgFacultyUsers.Items.Count == 0)
            {
                rgFacultyUsers.Visible = false;
                // if subject is not an area subject, add to the alert
                if (!CheckIfSubjectIsAreaSubject(subjectId))
                {
                    subjectNames.Append(GetSubjectName(subjectId) + ", ");
                }
            }
        }
        // Remove the last comma and space and unhide alert since there are at least one subject that needs faculty user
        if (subjectNames.Length > 0)
        {
            rlNoFacultyUserForSubjectAlertText.Text = "No faculty user is assigned to the following discipline(s): " + subjectNames.ToString().TrimEnd(',', ' ');
            noFacultyUserForSubjectAlert.Visible = true;
        }
    }

    private void LoadArticulationOfficersRadGridAndAlert()
    {
        rgArticulationOfficers.DataBind();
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

    private bool GetBypassStageStatus(string roleName)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("GetCollegeBypassStageStatus", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CollegeID", Convert.ToInt32(Session["CollegeID"]));
                command.Parameters.AddWithValue("@RoleName", roleName);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return Convert.ToBoolean(reader["BypassStage"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error executing stored procedure for {roleName}: {ex.Message}");
                }
            }
        }
        return false;
    }

    private bool GetSisterCollegeBypassStageStatus(string roleName, int collegeID)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("GetCollegeBypassStageStatus", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CollegeID", collegeID);
                command.Parameters.AddWithValue("@RoleName", roleName);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return Convert.ToBoolean(reader["BypassStage"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error executing stored procedure for {roleName}: {ex.Message}");
                }
            }
        }
        return false;
    }

    private void ToggleElementsBasedOnBypassStages(List<int> subjectIds, bool manuallySkipFaculty, bool manuallySkipArticulationOfficer)
    {
        // get college's bypass stage status on faculty and articulation officer
        bool isFacultyBypassActive = GetBypassStageStatus("Faculty") || manuallySkipFaculty;
        bool isArticulationOfficerBypassActive = GetBypassStageStatus("Articulation Officer") || manuallySkipArticulationOfficer;

        // Deactivate or activate RadWizard steps based on bypass stages
        RadWizardStep stepFacultyUsers = rwArticulationWizard.FindControl("rwsFacultyUsersWithSubject") as RadWizardStep;
        RadWizardStep stepArticulationOfficers = rwArticulationWizard.FindControl("rwsArticulationOfficers") as RadWizardStep;
        ToggleWizardStep(stepFacultyUsers, isFacultyBypassActive);
        ToggleWizardStep(stepArticulationOfficers, isArticulationOfficerBypassActive);
        // go through each subject and if all are area subjects, basically bypass faculty
        if (AreAllSubjectsAreaSubjects(subjectIds))
        {
            ToggleWizardStep(stepFacultyUsers, true);
        }
        // move user to first active radwizard step based on bypass stages
        foreach (RadWizardStep step in rwArticulationWizard.WizardSteps)
        {
            if (step.Enabled)
            {
                rwArticulationWizard.ActiveStepIndex = rwArticulationWizard.WizardSteps.IndexOf(step);
                break;
            }
        }

        // if faculty and articulation bypassed, enable the submit button and hide the bypass assignment
        if (isFacultyBypassActive && isArticulationOfficerBypassActive)
        {
            rcbBypassAssignment.Visible = false;
            rbSubmit.Enabled = true;
        }
        // if faculty bypassed but articulation officer is not, base it on the articulation officer count
        else if (isFacultyBypassActive && !isArticulationOfficerBypassActive)
        {
            if (rgArticulationOfficers.Items.Count > 0)
            {
                rcbBypassAssignment.Visible = false;
                rbSubmit.Enabled = true;
            }
            else
            {
                rcbBypassAssignment.Visible = true;
                rcbBypassAssignment.Text = "I agree to proceed without designating articulation officer users in the approval workflow.";
                rbSubmit.Enabled = false;
            }
        }
        // if articulation officer bypassed but faculty is not, base it on the faculty count
        else if (!isFacultyBypassActive && isArticulationOfficerBypassActive)
        {
            // case for only only subject being articulated
            if (subjectIds.Count == 1)
            {
                // case for non-area subject
                if (!CheckIfSubjectIsAreaSubject(subjectIds[0])) 
                {
                    // if there are faculty users, enable submit button
                    if (CheckAllSubjectsHaveFacultyUsers())
                    {
                        rcbBypassAssignment.Visible = false;
                        rbSubmit.Enabled = true;
                    }
                    // if there are no faculty users, disable submit button and show bypass assignment
                    else
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating faculty users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                }
                // case for area subject (no faculty users needed)
                else
                {
                    rcbBypassAssignment.Visible = false;
                    rbSubmit.Enabled = true;
                }
            }

            // case for multiple subjects being articulated
            else
            {
                // if all subjects are area subjects, enable submit button
                if (AreAllSubjectsAreaSubjects(subjectIds))
                {
                    rcbBypassAssignment.Visible = false;
                    rbSubmit.Enabled = true;
                }
                // case when there is at least one non-area subject
                else
                {
                    // if there are faculty users, enable submit button
                    if (CheckAllSubjectsHaveFacultyUsers())
                    {
                        rcbBypassAssignment.Visible = false;
                        rbSubmit.Enabled = true;
                    }
                    // if there are no faculty users, disable submit button and show bypass assignment
                    else
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating faculty users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                }
            }
        }
        // when there are no bypasses
        else
        {
            // case for only only subject being articulated
            if (subjectIds.Count == 1)
            {
                // case for non-area subject
                if (!CheckIfSubjectIsAreaSubject(subjectIds[0]))
                {
                    // if there are faculty users and articulation officer, enable submit button
                    if (CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count > 0)
                    {
                        rcbBypassAssignment.Visible = false;
                        rbSubmit.Enabled = true;
                    }
                    // case when no faculty user for non-area subject but articulation officer is present
                    else if (!CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count > 0)
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating faculty users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                    // case when faculty user for non-area subject but no articulation officer
                    else if (CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count == 0)
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating articulation officer users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                    // case when no faculty user for non-area subject and no articulation officer
                    else
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating faculty or articulation officer users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                }
                // case for area subject (no faculty users needed, instead check articulation officers)
                else
                {
                    if (rgArticulationOfficers.Items.Count > 0)
                    {
                        rcbBypassAssignment.Visible = false;
                        rbSubmit.Enabled = true;
                    }
                    else
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating articulation officer users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                }
            }
            // case for multiple subjects being articulated
            else
            {
                // if all subjects are area subjects, essentially bypass faculty and check articulation officers
                if (AreAllSubjectsAreaSubjects(subjectIds))
                {
                    if (rgArticulationOfficers.Items.Count > 0)
                    {
                        rcbBypassAssignment.Visible = false;
                        rbSubmit.Enabled = true;
                    }
                    else
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating articulation officer users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                }
                // case when there is at least one non-area subject
                else
                {
                    // if there are faculty users and articulation officer, enable submit button
                    if (CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count > 0)
                    {
                        rcbBypassAssignment.Visible = false;
                        rbSubmit.Enabled = true;
                    }
                    // case when no faculty user for non-area subject but articulation officer is present
                    else if (!CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count > 0)
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating faculty users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                    // case when faculty user for non-area subject but no articulation officer
                    else if (CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count == 0)
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating articulation officer users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                    // case when no faculty user for non-area subject and no articulation officer
                    else
                    {
                        rcbBypassAssignment.Visible = true;
                        rcbBypassAssignment.Text = "I agree to proceed without designating faculty or articulation officer users in the approval workflow.";
                        rbSubmit.Enabled = false;
                    }
                }
            }
        }

        // handles bypass alert in the finalize stage to tell the user that stage(s) have been bypassed
        if (isFacultyBypassActive || isArticulationOfficerBypassActive)
        {
            bypassStagesAlert.Visible = true;
            rlBypassStagesAlertHeader.Text = "The following stage(s) in the articulation process will be bypassed due to Ambassador settings:";
            rlBypassStagesAlertText.Text = (isFacultyBypassActive ? "Faculty" : "") + (isFacultyBypassActive && isArticulationOfficerBypassActive ? " and " : "") + (isArticulationOfficerBypassActive ? "Articulation Officer" : "");
        }
        else
        {
            bypassStagesAlert.Visible = false;
        }

        // handles visibility of previous button in articulation officer step if faculty is bypassed
        if (isFacultyBypassActive || AreAllSubjectsAreaSubjects(subjectIds))
        {
            rbPreviousFromArticulationOfficer.Visible = false;
        }
        if ((isFacultyBypassActive || AreAllSubjectsAreaSubjects(subjectIds)) && isArticulationOfficerBypassActive)
        {
            rbPreviousFromFinalize.Visible = false;
        }
    }

    private void ToggleWizardStep(RadWizardStep step, bool isBypassActive)
    {
        if (step != null)
        {
            step.Enabled = !isBypassActive;
        }
    }

    private bool CheckAllSubjectsHaveFacultyUsers()
    {
        foreach (Control control in facultyUserWithSubjectRadGrids.Controls)
        {
            if (control is RadGrid radGrid)
            {
                // Extract the subject ID from the RadGrid's ID
                string[] idParts = radGrid.ID.Split('_');
                if (idParts.Length > 1 && int.TryParse(idParts[1], out int subjectId))
                {
                    // Check if the subject is an area credit
                    if (CheckIfSubjectIsAreaSubject(subjectId))
                    {
                        // Skip checking this RadGrid
                        continue;
                    }
                }

                if (radGrid.Items.Count == 0)
                {
                    return false;
                }
            }
        }
        return true;
    }

    private bool CheckIfSubjectIsAreaSubject(int subjectId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT IsAreaCredit FROM tblSubjects WHERE subject_id = @subjectId";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@subjectId", subjectId);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToBoolean(result);
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error checking if subject is area subject: {ex.Message}");
                }
            }
        }
        return false;
    }
    private bool AreAllSubjectsAreaSubjects(List<int> subjectIds)
    {
        foreach (int subjectId in subjectIds)
        {
            if (!CheckIfSubjectIsAreaSubject(subjectId))
            {
                return false;
            }
        }
        return true;
    }

    private void HandleSharedCurriculum(List<int> outlineIds)
    {
        // go through each outline (course) and see if it has a shared curriculum with sister colleges
        foreach (int outlineId in outlineIds)
        {
            string result = GetSisterCollegesWithSharedCurriculum(outlineId);
            if (!string.IsNullOrEmpty(result))
            {
                rlSharedCurriculumText.Text += "<u><b>" + GetCourseNameOutlineID(outlineId) + "</b></u>" + "\n" + result;
            }
        }
    }
    private string GetSisterCollegesWithSharedCurriculum(int outlineId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string result = string.Empty;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("GetSisterCollegesWithSharedCurriculum", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CollegeID", Convert.ToInt32(Session["CollegeID"]));
                command.Parameters.AddWithValue("@OutlineID", outlineId);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string courseName = reader["CourseName"].ToString();
                            string sisterCollege = reader["College"].ToString();
                            string subject = reader["subject"].ToString();
                            int sisterCollegeId = Convert.ToInt32(reader["CollegeID"]);
                            bool hasArticulationOfficer = CheckCollegeArticulationOfficerExists(sisterCollegeId);
                            bool hasFacultyUsers = CheckCollegeFacultyUsersWithSubjectExists(sisterCollegeId, Convert.ToInt32(reader["subject_id"]));
                            // check if sister college bypassed stage(s)
                            bool sisterCollegeBypassFaculty = GetSisterCollegeBypassStageStatus("Faculty", sisterCollegeId);
                            bool sisterCollegeBypassArticulationOfficer = GetSisterCollegeBypassStageStatus("Articulation Officer", sisterCollegeId);

                            if ((!hasFacultyUsers && !sisterCollegeBypassFaculty) || (!hasArticulationOfficer && !sisterCollegeBypassArticulationOfficer))
                            {
                                result += $"<li>{sisterCollege} needs ";
                                if (!hasFacultyUsers && !sisterCollegeBypassFaculty)
                                {
                                    result += $"faculty user(s) assigned with <b>{subject}</b>";
                                }
                                if (!hasFacultyUsers && !sisterCollegeBypassFaculty && !hasArticulationOfficer && !sisterCollegeBypassArticulationOfficer)
                                {
                                    result += " and ";
                                }
                                if (!hasArticulationOfficer && !sisterCollegeBypassArticulationOfficer)
                                {
                                    result += "articulation officer(s)";
                                }
                                result += ".</li>";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error executing stored procedure for OutlineID {outlineId}: {ex.Message}");
                }
            }
        }
        return result;
    }

    private string GetCourseNameOutlineID(int outlineId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = @"
        SELECT CONCAT(tbls.subject, ' ', cif.course_number) AS CourseName
        FROM Course_IssuedForm cif
        INNER JOIN tblSubjects tbls ON cif.subject_id = tbls.subject_id 
        WHERE cif.outline_id = @OutlineID";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@OutlineID", outlineId);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        return result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error executing query for OutlineID {outlineId}: {ex.Message}");
                }
            }
        }
        return string.Empty;
    }

    private bool CheckCollegeFacultyUsersWithSubjectExists(int collegeId, int subjectId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("GetCollegeFacultyUsersWithSubject", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CollegeID", collegeId);
                command.Parameters.AddWithValue("@SubjectID", subjectId);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.HasRows;
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error executing stored procedure for CollegeID {collegeId} and SubjectID {subjectId}: {ex.Message}");
                }
            }
        }
        return false;
    }

    private bool CheckCollegeArticulationOfficerExists(int collegeId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("GetCollegeArticulationOfficers", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CollegeID", collegeId);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.HasRows;
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error executing stored procedure for CollegeID {collegeId}: {ex.Message}");
                }
            }
        }
        return false;
    }

    protected void rbSubmit_OnClick(object sender, EventArgs e)
    {
        // if shared curriculum, show shared curriculum warning
        if (!string.IsNullOrEmpty(rlSharedCurriculumText.Text))
        {
            rwSharedCurriculum.VisibleOnPageLoad = true;
        }
        // if not shared curriculum, just close the articulation presubmission window 
        else
        {
            string script = "closeArticulationPresubmissionWindow();";
            ScriptManager.RegisterStartupScript(this, GetType(), "closeArticulationPresubmissionWindow", script, true);
        }
    }
}

