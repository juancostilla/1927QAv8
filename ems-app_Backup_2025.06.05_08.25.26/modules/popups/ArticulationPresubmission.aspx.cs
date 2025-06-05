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
using ems_app.Controllers;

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
            HandleSharedCurriculum(outlineIds, manuallySkipFaculty, manuallySkipArticulationOfficer);
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        if (!HttpContext.Current.User.Identity.IsAuthenticated || HttpContext.Current.Session["UserID"] == null)
        {
            SessionManager.SignOutAndGoToLoginPage(false, Page.Session, Page.Response);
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
        bool isInitiatorBypassActive = GetBypassStageStatus("Initiator");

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
        if (isInitiatorBypassActive || isFacultyBypassActive || isArticulationOfficerBypassActive)
        {
            bypassStagesAlert.Visible = true;
            rlBypassStagesAlertHeader.Text = "The following stage(s) in the articulation process will be bypassed due to Ambassador settings:";
            List<string> bypassedStages = new List<string>();
            if (isInitiatorBypassActive) bypassedStages.Add("Initiator");
            if (isFacultyBypassActive) bypassedStages.Add("Faculty");
            if (isArticulationOfficerBypassActive) bypassedStages.Add("Articulation Officer");
            rlBypassStagesAlertText.Text = string.Join(", ", bypassedStages);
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

    private void HandleSharedCurriculum(List<int> outlineIds, bool manuallySkipFaculty, bool manuallySkipArticulationOfficer)
    {
        // key: subject id of originating college's outline (courses), value: sister college's subject id that shares the same subject as the outline (course)
        Dictionary<int, Dictionary<int, int>> sharedCurriculumInformation = new Dictionary<int, Dictionary<int, int>>();
        // key: sister college id, value: list of subject ids that the sister college needs faculty users for
        Dictionary<int, Dictionary<string, dynamic>> sisterCollegesFacultyAOInformation = new Dictionary<int, Dictionary<string, dynamic>>();
        // initialize list of outline (course) id's that share curriculum with sister colleges
        List<int> sharedCurriculumOutlineIds = new List<int>();
        // go through each outline (course) and see if it has a shared curriculum with sister colleges
        foreach (int outlineId in outlineIds)
        {
            // 1. Get originating college's outline (course) subject id
            int originatingCollegeSubjectID = GetSubjectIdFromOutlineId(outlineId);
            // 2. Get sister colleges with their subject id that shares the same subject as the outline (course)
            Dictionary<int, int> sisterCollegeToSubjectID = GetSisterCollegesWithSharedCurriculum(outlineId);
            // 3. Connect the originating college's outline (course) subject id with the sister colleges' subject id
            if (originatingCollegeSubjectID != -1 && sisterCollegeToSubjectID.Count > 0)
            {
                // Add the outline (course) id to the list of shared curriculum outline ids
                sharedCurriculumOutlineIds.Add(outlineId);
                // Case when originating college's outline (course) subject id does not exist
                if (!sharedCurriculumInformation.ContainsKey(originatingCollegeSubjectID))
                {
                    sharedCurriculumInformation.Add(originatingCollegeSubjectID, sisterCollegeToSubjectID);
                }
                // Case when originating college's outline (course) subject id exists
                else
                {
                    // Go through each sister college's subject id and add/update it to the originating college's outline (course) subject id
                    foreach (KeyValuePair<int, int> sisterCollegeInformation in sisterCollegeToSubjectID)
                    {
                        // does not have the sister college's subject id, add it
                        if (!sharedCurriculumInformation[originatingCollegeSubjectID].ContainsKey(sisterCollegeInformation.Key))
                        {
                            sharedCurriculumInformation[originatingCollegeSubjectID].Add(sisterCollegeInformation.Key, sisterCollegeInformation.Value);
                        }
                        // has the sister college's subject id, update it
                        else
                        {
                            sharedCurriculumInformation[originatingCollegeSubjectID][sisterCollegeInformation.Key] = sisterCollegeInformation.Value;
                        }
                    }
                }
            }
        }
        // 4. Go through each unique originating college subject id
        foreach (KeyValuePair<int, Dictionary<int, int>> result in sharedCurriculumInformation)
        {
            int originatingCollegeSubjectID = result.Key;
            Dictionary<int, int> sisterCollegesSharedCurriculumInformation = result.Value; // key: sister college id, value: sister college's subject id that shares the same subject as the outline (course)
            // Go through each sister college that share the same curriculum via subject
            foreach (KeyValuePair<int, int> sisterCollegeInformation in sisterCollegesSharedCurriculumInformation)
            {
                // 1. Access sister college information to determine if faculty and articulation officer is needed for that sister college
                int sisterCollegeID = sisterCollegeInformation.Key;
                int sisterCollegeSubjectID = sisterCollegeInformation.Value;
                bool facultyNeeded = !CheckCollegeFacultyUsersWithSubjectExists(sisterCollegeID, sisterCollegeSubjectID);
                bool articulationOfficerNeeded = !CheckCollegeArticulationOfficerExists(sisterCollegeID);
                // account for any special case bypassing (like sending to specific stage and area subject bypass faculty always)
                bool isSubjectAnArea = CheckIfSubjectIsAreaSubject(sisterCollegeSubjectID);
                bool sisterCollegeFacultyBypass = GetSisterCollegeBypassStageStatus("Faculty", sisterCollegeID);
                bool sisterCollegeArticulationOfficerBypass = GetSisterCollegeBypassStageStatus("Articulation Officer", sisterCollegeID);
                if (manuallySkipFaculty || isSubjectAnArea || sisterCollegeFacultyBypass)
                {
                    facultyNeeded = false;
                }
                if (manuallySkipArticulationOfficer || sisterCollegeArticulationOfficerBypass)
                {
                    articulationOfficerNeeded = false;
                }

                // 2. Add the sister college's faculty and articulation officer needs to the dictionary
                if (!sisterCollegesFacultyAOInformation.ContainsKey(sisterCollegeID))
                {
                    sisterCollegesFacultyAOInformation[sisterCollegeID] = new Dictionary<string, dynamic>
                    {
                        { "facultyNeeded", new List<int>() },
                        { "articulationOfficerNeeded", articulationOfficerNeeded }
                    };
                    if (facultyNeeded)
                    {
                        sisterCollegesFacultyAOInformation[sisterCollegeID]["facultyNeeded"].Add(originatingCollegeSubjectID);
                    }
                }
                else
                {
                    if (facultyNeeded)
                    {
                        sisterCollegesFacultyAOInformation[sisterCollegeID]["facultyNeeded"].Add(originatingCollegeSubjectID);
                    }
                    if (articulationOfficerNeeded)
                    {
                        sisterCollegesFacultyAOInformation[sisterCollegeID]["articulationOfficerNeeded"] = articulationOfficerNeeded;
                    }
                }
            }
        }
        // 5. Add shared courses to the shared curriculum course text
        List<string> courseNames = sharedCurriculumOutlineIds.Select(GetCourseNameOutlineID).ToList();
        rlSharedCurriculumCourseText.Text = "<b><u>" + string.Join(", ", courseNames) + "</u></b>";
        // 6. Go through each sister college and add the shared curriculum warning text
        foreach (KeyValuePair<int, Dictionary<string, dynamic>> sisterCollegeFacultyAOInformation in sisterCollegesFacultyAOInformation)
        {
            int sisterCollegeID = sisterCollegeFacultyAOInformation.Key;
            List<int> sisterCollegeFacultySubjectNeeded = sisterCollegeFacultyAOInformation.Value["facultyNeeded"];
            bool sisterCollegeArticulationOfficerNeeded = sisterCollegeFacultyAOInformation.Value["articulationOfficerNeeded"];

            // Get the subject names for the list of subject IDs
            List<string> subjectNames = sisterCollegeFacultySubjectNeeded.Select(GetSubjectName).ToList();
            string subjects = string.Join(", ", subjectNames);

            // Build the message
            string message = string.Empty;
            if (subjectNames.Count > 0)
            {
                message += $"faculty users with the following disciplines: <b>{subjects}</b>";
            }
            if (sisterCollegeArticulationOfficerNeeded)
            {
                if (subjectNames.Count > 0)
                {
                    message += " and ";
                }
                message += "articulation officers";
            }
            if (!string.IsNullOrEmpty(message))
            {
                rlSharedCurriculumCollegeText.Text += "<li>" + $"{GetCollegeNameByCollegeID(sisterCollegeID)} needs " + message + ".</li>";
            }

        }
    }
    private Dictionary<int, int> GetSisterCollegesWithSharedCurriculum(int outlineId)
    {
        // key: sister college id, value: the sister college's subject id that shares the same subject as the outline (course)
        Dictionary<int, int> sisterCollegeToSubjectID = new Dictionary<int, int>();
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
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
                            int sisterCollegeId = Convert.ToInt32(reader["CollegeID"]);
                            int sisterCollegeSubjectId = Convert.ToInt32(reader["subject_id"]);
                            sisterCollegeToSubjectID.Add(sisterCollegeId, sisterCollegeSubjectId);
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
        return sisterCollegeToSubjectID;
    }

    private int GetSubjectIdFromOutlineId(int outlineId)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string query = "SELECT subject_id FROM Course_IssuedForm WHERE outline_id = @OutlineID";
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
                        return Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error executing query for OutlineID {outlineId}: {ex.Message}");
                }
            }
        }
        return -1;
    }

    private string GetCollegeNameByCollegeID(int collegeID)
    {
        string query = "SELECT College FROM LookupColleges WHERE CollegeID = @CollegeID";
        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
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
                        return result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Debug.WriteLine($"Error executing query for CollegeID {collegeID}: {ex.Message}");
                }
            }
        }
        return string.Empty;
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
        if (!string.IsNullOrEmpty(rlSharedCurriculumCollegeText.Text))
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

