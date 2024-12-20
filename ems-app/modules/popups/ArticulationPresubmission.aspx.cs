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
            // retrieve the selected subject via url
            int subject_id = Convert.ToInt32(Request.QueryString["subjectID"]);
            // update the navigate url for the create and update faculty user with subject to pass in the selected subject as subject ID as those popups use it too
            rwCreateFacultyUserWithSubject.NavigateUrl = $"CreateFacultyUserWithSubject.aspx?subjectID={subject_id}";
            rwUpdateFacultyUserWithSubject.NavigateUrl = $"UpdateFacultyUserWithSubject.aspx?subjectID={subject_id}";
            // pre-load all data needed
            sdsGetCollegeFacultyUsers.SelectParameters.Add("SubjectID", DbType.Int32, Request.QueryString["subjectID"]);
            rgFacultyUsers.DataBind();
            rgArticulationOfficers.DataBind();
            // update text in the no faculty for subject alert to have subject name
            rlNoFacultyUserForSubjectAlertText.Text = $"No faculty user is assigned to the subject area: {GetSubjectName(subject_id)}";
            // handles logic to make the respective alert and radgrid for faculty and AO visible/hide based on each radgrid's item count
            CheckFacultyUsersForSubject();
            CheckArticulationOfficers();
            // handles bypass stages
            ToggleBasedOnBypassStages();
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

    private void CheckFacultyUsersForSubject()
    {
        ToggleVisibility(rgFacultyUsers, noFacultyUserForSubjectAlert);
    }

    private void CheckArticulationOfficers()
    {
        ToggleVisibility(rgArticulationOfficers, noArticulationOfficersAlert);
    }

    private void ToggleVisibility(RadGrid grid, Control alert)
    {
        if (grid.Items.Count > 0)
        {
            grid.Visible = true;
            alert.Visible = false;
        }
        else
        {
            grid.Visible = false;
            alert.Visible = true;
        }
    }

    private void ToggleBasedOnBypassStages()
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
                rcbBypassAssignment.Text = "I understand to proceed without assigning articulation officers.";
                rlWarningText.Text = "By proceeding without assigning articulation officer(s), this articulation cannot move forward until users are assigned. Setting up faculty users for the required subjects and sending notifications from 'Set up Workflow/Users' section of the Ambassador screen is required to complete the process.";
                rbSubmit.Enabled = false;
            }
        }
        // if articulation officer bypassed but faculty is not, base it on the faculty count
        else if (!isFacultyBypassActive && isArticulationOfficerBypassActive)
        {
            if (rgFacultyUsers.Items.Count > 0)
            {
                rcbBypassAssignment.Visible = false;
                rbSubmit.Enabled = true;
            }
            else
            {
                rcbBypassAssignment.Visible = true;
                rcbBypassAssignment.Text = "I understand to proceed without assigning faculty users.";
                rlWarningText.Text = "By proceeding without assigning faculty user(s), this articulation cannot move forward until users are assigned. Setting up faculty users for the required subjects and sending notifications from 'Set up Workflow/Users' section of the Ambassador screen is required to complete the process.";
                rbSubmit.Enabled = false;
            }
        }
        // when there are no bypasses
        else
        {
            if (rgFacultyUsers.Items.Count > 0 && rgArticulationOfficers.Items.Count > 0)
            {
                rcbBypassAssignment.Visible = false;
                rbSubmit.Enabled = true;
            }
            else
            {
                rcbBypassAssignment.Visible = true;
                rbSubmit.Enabled = false;
                if (rgFacultyUsers.Items.Count == 0 && rgArticulationOfficers.Items.Count == 0)
                {
                    rcbBypassAssignment.Text = "I understand to proceed without assigning faculty users and articulation officers.";
                    rlWarningText.Text = "By proceeding without assigning faculty user(s) and articulation officer(s), this articulation cannot move forward until users are assigned. Setting up faculty users for the required subjects and sending notifications from 'Set up Workflow/Users' section of the Ambassador screen is required to complete the process.";
                }
                else if (rgFacultyUsers.Items.Count > 0 && rgArticulationOfficers.Items.Count == 0)
                {
                    rcbBypassAssignment.Text = "I understand to proceed without assigning articulation officers.";
                    rlWarningText.Text = "By proceeding without assigning articulation officer(s), this articulation cannot move forward until users are assigned. Setting up faculty users for the required subjects and sending notifications from 'Set up Workflow/Users' section of the Ambassador screen is required to complete the process.";
                }
                else if (rgFacultyUsers.Items.Count == 0 && rgArticulationOfficers.Items.Count > 0)
                {
                    rcbBypassAssignment.Text = "I understand to proceed without assigning faculty users.";
                    rlWarningText.Text = "By proceeding without assigning faculty user(s), this articulation cannot move forward until users are assigned. Setting up faculty users for the required subjects and sending notifications from 'Set up Workflow/Users' section of the Ambassador screen is required to complete the process.";
                }
            }
        }

        // handles bypass alert in the finalize stage to tell the user that stage(s) have been bypassed
        if (isFacultyBypassActive || isArticulationOfficerBypassActive)
        {
            bypassStagesAlert.Visible = true;
            rlBypassStagesAlertHeader.Text = "The following stage" + (isFacultyBypassActive && isArticulationOfficerBypassActive ? "s" : "") + " in the articulation process have been bypassed:";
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

    private void ToggleWizardStep(RadWizardStep step, bool isBypassActive)
    {
        if (step != null)
        {
            step.Enabled = !isBypassActive;
        }
    }

}
