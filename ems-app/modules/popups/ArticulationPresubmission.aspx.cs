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
            // retrieve the selected course as outline ID via url
            int selectedCourseAsOutlineID = Convert.ToInt32(Request.QueryString["outlineID"]);
            // pass in the selected course as outline ID to the stored procedure to properly databind rgFacultyUsers
            sdsGetCollegeFacultyUsers.SelectParameters.Add("OutlineID", DbType.Int32, Request.QueryString["outlineID"]);
            // update the navigate url for the create and update faculty user with subject to pass in the selected course as outline ID as those popups use it too
            rwCreateFacultyUserWithSubject.NavigateUrl = $"CreateFacultyUserWithSubject.aspx?outlineID={selectedCourseAsOutlineID}";
            rwUpdateFacultyUserWithSubject.NavigateUrl = $"UpdateFacultyUserWithSubject.aspx?outlineID={selectedCourseAsOutlineID}";
            // pre-load all data needed
            rgFacultyUsers.DataBind();
            rgArticulationOfficers.DataBind();
            // update text in the no faculty for subject alert
            UpdateNoFacultyUsersForSubjectLabel(selectedCourseAsOutlineID);
            // handles logic to make the alert and radgrid visible and hide the grid if there are no faculty users for the selected course's subject
            CheckFacultyUsersForSubject();
            // handles logic to make the alert and radgrid visible and hide the grid if there are no articulation officers
            CheckArticulationOfficers();
            // handles bypass stages
            ToggleBasedOnBypassStages();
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
                        rlNoFacultyUserForSubjectAlertText.Text = $"No faculty user is assigned to the subject area: {subject}";
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception
                }
            }
        }
    }

    private void CheckFacultyUsersForSubject()
    {
        if (rgFacultyUsers.Items.Count > 0)
        {
            rgFacultyUsers.Visible = true;
            noFacultyUserForSubjectAlert.Visible = false;
        }
        else
        {
            rgFacultyUsers.Visible = false;
            noFacultyUserForSubjectAlert.Visible = true;
        }
    }

    private void CheckArticulationOfficers()
    {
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

    private void ToggleBasedOnBypassStages()
    {
        // Deactivate or activate RadWizard steps based on bypass stages
        RadWizardStep stepFacultyUsers = rwArticulationWizard.FindControl("rwsFacultyUsersWithSubject") as RadWizardStep;
        RadWizardStep stepArticulationOfficers = rwArticulationWizard.FindControl("rwsArticulationOfficers") as RadWizardStep;

        string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        string storedProcedure = "GetCollegeBypassStageStatus";
        int collegeId = Convert.ToInt32(Session["CollegeID"]);
        // Check for Faculty
        bool isFacultyBypassActive = ExecuteBypassStageStatus(connectionString, storedProcedure, collegeId, "Faculty");
        // Check for Articulation Officer
        bool isArticulationOfficerBypassActive = ExecuteBypassStageStatus(connectionString, storedProcedure, collegeId, "Articulation Officer");

        // enable/disable based on bypass activation
        if (stepFacultyUsers != null)
        {
            stepFacultyUsers.Enabled = !isFacultyBypassActive;
        }

        if (stepArticulationOfficers != null)
        {
            stepArticulationOfficers.Enabled = !isArticulationOfficerBypassActive;
        }
        
        // move user to first active step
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

        if (isFacultyBypassActive && isArticulationOfficerBypassActive)
        {
            bypassStagesAlert.Visible = true;
            rlBypassStagesAlertHeader.Text = "The following stages in the articulation process have been bypassed:";
            rlBypassStagesAlertText.Text = "Faculty and Articulation Officer";
        }
        else if (!isFacultyBypassActive && isArticulationOfficerBypassActive)
        {
            bypassStagesAlert.Visible = true;
            rlBypassStagesAlertHeader.Text = "The following stage in the articulation process have been bypassed:";
            rlBypassStagesAlertText.Text = "Articulation Officer";
        }
        else if (isFacultyBypassActive && !isArticulationOfficerBypassActive)
        {
            bypassStagesAlert.Visible = true;
            rlBypassStagesAlertHeader.Text = "The following stage in the articulation process have been bypassed:";
            rlBypassStagesAlertText.Text = "Faculty";
        }
        else
        {
            bypassStagesAlert.Visible = false;
        }
    }

    private bool ExecuteBypassStageStatus(string connectionString, string storedProcedure, int collegeId, string roleName)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(storedProcedure, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CollegeID", collegeId);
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

}
