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
            // update the navigate url for the create and update faculty user with subject to pass in the selected subject as subject ID as those popups use it too
            rwCreateFacultyUserWithSubject.NavigateUrl = $"CreateFacultyUserWithSubject.aspx?subjectIDs={Request.QueryString["subjectIDs"]}";
            rwUpdateFacultyUserWithSubject.NavigateUrl = $"UpdateFacultyUserWithSubject.aspx?subjectIDs={Request.QueryString["subjectIDs"]}";
            // pre-load all data needed
            LoadFacultyUsersWithSubjectRadGridsAndAlert(subjectIds);
            LoadArticulationOfficersRadGridAndAlert();
            // handles bypass stages
            ToggleElementsBasedOnBypassStages();
            // handle area subject case
            ToggleElementsBasedOnAreaSubject(subjectIds);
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
                subjectNames.Append(GetSubjectName(subjectId) + ", ");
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

    private void ToggleElementsBasedOnBypassStages()
    {
        // get college's bypass stage status on faculty and articulation officer
        bool isFacultyBypassActive = GetBypassStageStatus("Faculty");
        bool isArticulationOfficerBypassActive = GetBypassStageStatus("Articulation Officer");

        // Deactivate or activate RadWizard steps based on bypass stages
        RadWizardStep stepFacultyUsers = rwArticulationWizard.FindControl("rwsFacultyUsersWithSubject") as RadWizardStep;
        RadWizardStep stepArticulationOfficers = rwArticulationWizard.FindControl("rwsArticulationOfficers") as RadWizardStep;
        ToggleWizardStep(stepFacultyUsers, isFacultyBypassActive);
        ToggleWizardStep(stepArticulationOfficers, isArticulationOfficerBypassActive);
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
            if (CheckAllSubjectsHaveFacultyUsers())
            {
                rcbBypassAssignment.Visible = false;
                rbSubmit.Enabled = true;
            }
            else
            {
                rcbBypassAssignment.Visible = true;
                rcbBypassAssignment.Text = "I agree to proceed without designating faculty users in the approval workflow.";
                rbSubmit.Enabled = false;
            }
        }
        // when there are no bypasses
        else
        {
            if (CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count > 0)
            {
                rcbBypassAssignment.Visible = false;
                rbSubmit.Enabled = true;
            }
            else
            {
                rcbBypassAssignment.Visible = true;
                rbSubmit.Enabled = false;
                if (!CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count == 0)
                {
                    rcbBypassAssignment.Text = "I agree to proceed without designating faculty or articulation officer users in the approval workflow.";
                }
                else if (CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count == 0)
                {
                    rcbBypassAssignment.Text = "I agree to proceed without designating articulation officer users in the approval workflow.";
                }
                else if (!CheckAllSubjectsHaveFacultyUsers() && rgArticulationOfficers.Items.Count > 0)
                {
                    rcbBypassAssignment.Text = "I agree to proceed without designating faculty users in the approval workflow.";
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
        if (isFacultyBypassActive)
        {
            rbPreviousFromArticulationOfficer.Visible = false;
        }
        if (isFacultyBypassActive && isArticulationOfficerBypassActive)
        {
            rbPreviousFromFinalize.Visible = false;
        }
    }

    private void ToggleElementsBasedOnAreaSubject(List<int> subjectIds)
    {
        // case when articulating one course
        if (subjectIds.Count == 1)
        {
            // extract subject id
            int subjectId = subjectIds[0];
            // if subject is an area subject, hide the faculty user step
            if (CheckIfSubjectIsAreaSubject(subjectId))
            {
                // disable the faculty user step
                RadWizardStep stepFacultyUsers = rwArticulationWizard.FindControl("rwsFacultyUsersWithSubject") as RadWizardStep;
                ToggleWizardStep(stepFacultyUsers, true);
                // move user to next active radwizard step
                foreach (RadWizardStep step in rwArticulationWizard.WizardSteps)
                {
                    if (step.Enabled)
                    {
                        rwArticulationWizard.ActiveStepIndex = rwArticulationWizard.WizardSteps.IndexOf(step);
                        break;
                    }
                }
                // enable/disable submit button and bypass checkbox
                if (rgArticulationOfficers.Items.Count == 0)
                {
                    if (GetBypassStageStatus("Articulation Officer"))
                    {
                        rbSubmit.Enabled = true;
                        rcbBypassAssignment.Visible = false;
                        rbPreviousFromFinalize.Visible = false;
                    }
                    else
                    {
                        rbSubmit.Enabled = false;
                        rcbBypassAssignment.Text = "I agree to proceed without designating articulation officer users in the approval workflow.";
                        rbPreviousFromArticulationOfficer.Visible = false;
                    }
                }
                else
                {
                    if (GetBypassStageStatus("Articulation Officer"))
                    {
                        rbSubmit.Enabled = true;
                        rcbBypassAssignment.Visible = false;
                        rbPreviousFromFinalize.Visible = false;
                    }
                    else
                    {
                        rbSubmit.Enabled = true;
                        rcbBypassAssignment.Visible = false;
                        rbPreviousFromArticulationOfficer.Visible = false;
                    }
                }
            }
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
}

