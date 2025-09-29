using ems_app.Common.infrastructure;
using ems_app.Controllers;
using ems_app.Utility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Reporting;
using Telerik.Web.UI;
using static ems_app.Controllers.User;
using DocumentFormat.OpenXml.Wordprocessing;
using Control = System.Web.UI.Control;

namespace ems_app.modules.security
{
    public partial class Users : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        public static string userPasswordValue;
        public static string userOldPassword;
        public static string userPasswordDots;
        static int _MenuID = 16;
        string userToken = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try { 
                if (!IsPostBack)
                {
                    pnlSubjects.Visible = false;
                    rcbSubjectsFilter.DataBind();
                    hvFilterByFacultySubject.Value = "0";
                    //hvCollegeRoleFilter.Value = "";
                    //hvPrimaryRoleFilter.Value = "";
                    //hvAdditionalRoleFilter.Value = "";
                    Session["ApplicationID"] = GlobalUtil.ReadSetting("AppID");
                    //tbUserID.Style.Add("display", "none");

                    initializeNewUserSettings();
                    pnlUser.Visible = false;

                    RadTabStrip1.Visible = false;
                    RadMultiPage1.Visible = false;
                    SyncPrimaryRoleValidator();

                    foreach (RadComboBoxItem itm in rcbSubjectsFilter.Items)
                    {
                        itm.Checked = true;
                    }
                    hvSelectedSubjects.Value = SetSelectedIndexChange("rcbSubjectsFilter").ToString();
                    sqlUsers.DataBind();
                    rgUsers.DataBind();
                    rgUsers.PageSizeChanged += new GridPageSizeChangedEventHandler(rgUsers_PageSizeChanged);
                    //BindContactLogData();
                    //LoadContactDataSilently();
                    toggleUserRoles(Convert.ToInt32(Session["UserID"]));

                
                    if (Session["CollegeID"].ToString() != "1")
                    {
                        rchkSuperUser.Visible = false;
                        rchkDistrictAdministrator.Visible = false;
                    }
                    else
                    {
                        if ((bool)Session["SuperUser"])
                        {
                            rchkSuperUser.Visible = true;
                            rchkDistrictAdministrator.Visible = true;
                            rtPassword.Enabled = true;
                        }
                        else
                        {
                            rtPassword.Enabled = false;
                        }
                        if ((bool)Session["DistrictAdministrator"])
                        {
                            rchkDistrictAdministrator.Visible = true;
                        }
                    }

                    // only show the "enable 2fa for testing" checkbox if the setting is enabled in the web.config
                    rchkEnable2FAForTesting.Visible = GlobalUtil.ReadSetting("Enable2FATestingMode") == "true";

                    Logger.LogException(null,
                           "Access detected",
                           "",
                           4,
                           _MenuID,
                           Int32.Parse(Session["UserID"].ToString()),
                           null);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "loading User Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Store original settings
                int originalPageSize = rgUsers.PageSize;
                bool originalAllowPaging = rgUsers.AllowPaging;

                // Disable paging to export all data
                rgUsers.AllowPaging = false;
                rgUsers.PageSize = int.MaxValue;

                // Configure export settings
                rgUsers.ExportSettings.ExportOnlyData = true;
                rgUsers.ExportSettings.IgnorePaging = true;
                rgUsers.ExportSettings.OpenInNewWindow = true;
                rgUsers.ExportSettings.HideStructureColumns = true;
                rgUsers.ExportSettings.Excel.Format = GridExcelExportFormat.Xlsx;
                rgUsers.ExportSettings.FileName = "Users_Export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                // Force data rebind without paging
                rgUsers.DataBind();
                rgUsers.Rebind();

                // Perform the export
                rgUsers.MasterTableView.ExportToExcel();

                // Restore original settings
                rgUsers.AllowPaging = originalAllowPaging;
                rgUsers.PageSize = originalPageSize;
                rgUsers.DataBind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Export to Excel", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                lblUserMessage.CssClass = "alert alert-danger";
                lblUserMessage.Text = "Error exporting to Excel: " + ex.Message;
            }
        }

        private void LoadContactDataSilently()
        {
            try
            {
                DataTable dtMAPCohortContacts = GetMAPCohortContactData();

                if (dtMAPCohortContacts != null && dtMAPCohortContacts.Rows.Count > 0)
                {
                    DataRow dr = dtMAPCohortContacts.Rows[0];

                    // Load MAP Workflow contacts
                    rtbEditLeadManager.Text = dr["LEAD_MANAGER"]?.ToString() ?? "";
                    rtbEditLeadManagerEmail.Text = dr["LEAD_MANAGER_EMAIL"]?.ToString() ?? "";
                    rtbEditLeadInitiator.Text = dr["LEAD_INITIATOR"]?.ToString() ?? "";
                    rtbEditLeadInitiatorEmail.Text = dr["LEAD_INITIATOR_EMAIL"]?.ToString() ?? "";
                    rtbEditFacultyLead.Text = dr["FACULTY_LEAD"]?.ToString() ?? "";
                    rtbEditFacultyLeadEmail.Text = dr["FACULTY_LEAD_EMAIL"]?.ToString() ?? "";
                    rtbEditArticulationOfficer.Text = dr["ARTICULATION_OFFICER"]?.ToString() ?? "";
                    rtbEditArticulationOfficerEmail.Text = dr["ARTICULATION_OFFICER_EMAIL"]?.ToString() ?? "";

                    // Load Veterans Resource contacts
                    rtbEditSchoolCertifyingOfficial.Text = dr["SCHOOL_CERTIFYING_OFFICIAL"]?.ToString() ?? "";
                    rtbEditSchoolCertifyingOfficialEmail.Text = dr["VETERAN_SCHOOL_CERTIFYING_OFFICIAL_EMAIL"]?.ToString() ?? "";
                    rtbEditVeteranRepCounselor.Text = dr["VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION"]?.ToString() ?? "";
                    rtbEditVeteranRepCounselorEmail.Text = dr["VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION_EMAIL"]?.ToString() ?? "";

                    // Load Institution contacts
                    rtbEditPrimaryContact.Text = dr["PRIMARY_CONTACT"]?.ToString() ?? "";
                    rtbEditPrimaryContactEmail.Text = dr["PRIMARY_CONTACT_EMAIL"]?.ToString() ?? "";
                    rtbEditCPLCounselorContact.Text = dr["CPL_COUNCELOR_CONTACT"]?.ToString() ?? "";
                    rtbEditCPLCounselorContactEmail.Text = dr["CPL_COUNCELOR_CONTACT_EMAIL"]?.ToString() ?? "";
                    rtbEditCPLCoordinator.Text = dr["CPL_COORDINATOR"]?.ToString() ?? "";
                    rtbEditCPLCoordinatorEmail.Text = dr["CPL_COORDINATOR_EMAIL"]?.ToString() ?? "";
                    rtbEditAcademicSenatePresident.Text = dr["ACADEMIC_SENATE_PRESIDENT"]?.ToString() ?? "";
                    rtbEditAcademicSenatePrezEmail.Text = dr["ACADEMIC_SENATE_PRESIDENT_EMAIL"]?.ToString() ?? "";
                    rtbEditCollegePresident.Text = dr["CEO"]?.ToString() ?? "";
                    rtbEditCollegePrezEmail.Text = dr["CEO_EMAIL"]?.ToString() ?? "";
                    rtbEditCurriculumSpecialist.Text = dr["IT_CONTACT"]?.ToString() ?? "";
                    rtbEditCurriculumSpecialistEmail.Text = dr["IT_CONTACT_EMAIL"]?.ToString() ?? "";
                    rtbEditVPAA.Text = dr["VPAA"]?.ToString() ?? "";
                    rtbEditVPAAEmail.Text = dr["VPAA_EMAIL"]?.ToString() ?? "";
                    rtbEditVPSS.Text = dr["VPSS"]?.ToString() ?? "";
                    rtbEditVPSSEmail.Text = dr["VPSS_EMAIL"]?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                // Log error but don't show to user during page load
                Logger.LogException(ex, "Error pre-loading contact data", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private void BindContactLogData()
        {
            try
            {
                sqlMAPInitiativeContacts.DataBind();
                sqlStudentInquiryContacts.DataBind();
                rptMAPInitiativeContacts.DataBind();
                rptStudentInquiryContacts.DataBind();

                BindMAPCohortContactData();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error binding contact log data", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void BindMAPCohortContactData()
        {
            try
            {
                DataTable dtMAPCohortContacts = GetMAPCohortContactData();

                if (dtMAPCohortContacts != null && dtMAPCohortContacts.Rows.Count > 0)
                {
                    // Bind to all the new repeaters with MAPCohort data
                    rptMAPAmbassador.DataSource = dtMAPCohortContacts;
                    rptMAPAmbassador.DataBind();

                    rptLeadInitiator.DataSource = dtMAPCohortContacts;
                    rptLeadInitiator.DataBind();

                    rptFacultyLead.DataSource = dtMAPCohortContacts;
                    rptFacultyLead.DataBind();

                    rptArticulationOfficer.DataSource = dtMAPCohortContacts;
                    rptArticulationOfficer.DataBind();

                    rptSchoolCertifyingOfficial.DataSource = dtMAPCohortContacts;
                    rptSchoolCertifyingOfficial.DataBind();

                    rptVeteranRepCounselor.DataSource = dtMAPCohortContacts;
                    rptVeteranRepCounselor.DataBind();

                    rptVPAAContact.DataSource = dtMAPCohortContacts;
                    rptVPAAContact.DataBind();

                    rptPrimaryContactMAPCohort.DataSource = dtMAPCohortContacts;
                    rptPrimaryContactMAPCohort.DataBind();

                    rptCPLCounselorContact.DataSource = dtMAPCohortContacts;
                    rptCPLCounselorContact.DataBind();

                    rptCPLCoordinatorContact.DataSource = dtMAPCohortContacts;
                    rptCPLCoordinatorContact.DataBind();

                    rptAcademicSenatePresident.DataSource = dtMAPCohortContacts;
                    rptAcademicSenatePresident.DataBind();

                    rptCollegePresident.DataSource = dtMAPCohortContacts;
                    rptCollegePresident.DataBind();

                    rptCurriculumSpecialist.DataSource = dtMAPCohortContacts;
                    rptCurriculumSpecialist.DataBind();

                    rptVPSSContact.DataSource = dtMAPCohortContacts;
                    rptVPSSContact.DataBind();
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error binding MAPCohort contact data", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private DataTable GetMAPCohortContactData()
        {
            try
            {
                return GlobalUtil.GetAdditionalInformation(Session["College"].ToString());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error getting MAPCohort contact data", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                return null;
            }
        }

        protected string FormatContactDisplay(object name, object email)
        {
            string nameStr = name as string;
            string emailStr = email as string;

            // Check if both name and email are null/empty
            if (string.IsNullOrEmpty(nameStr) && string.IsNullOrEmpty(emailStr))
            {
                return "<span class=\"institution-not-assigned\">Not assigned</span>";
            }

            // If both name and email exist
            if (!string.IsNullOrEmpty(nameStr) && !string.IsNullOrEmpty(emailStr))
            {
                return $"<a href=\"mailto:{emailStr}\" class=\"institution-contact-person\">{nameStr} | {emailStr}</a>";
            }
            // If only name exists
            else if (!string.IsNullOrEmpty(nameStr))
            {
                return $"<span class=\"institution-contact-person\">{nameStr}</span>";
            }
            // If only email exists
            else if (!string.IsNullOrEmpty(emailStr))
            {
                return $"<a href=\"mailto:{emailStr}\" class=\"institution-contact-person\">{emailStr}</a>";
            }

            return "<span class=\"institution-not-assigned\">Not assigned</span>";
        }

        // Update the RefreshContactLogData method
        private void RefreshContactLogData()
        {
            //BindContactLogData();
        }

        protected string FormatContactInfo(object name, object email)
        {
            string nameStr = name as string;
            string emailStr = email as string;

            // both name and email exists
            if (!string.IsNullOrEmpty(nameStr) && !string.IsNullOrEmpty(emailStr))
            {
                return $"{nameStr} | <a href=\"mailto:{emailStr}\">{emailStr}</a>";
            }
            // only name exists
            else if (!string.IsNullOrEmpty(nameStr))
            {
                return nameStr;
            }
            // only email exists
            else if (!string.IsNullOrEmpty(emailStr))
            {
                return $"<a href=\"mailto:{emailStr}\">{emailStr}</a>";
            }
            // name and email does not exist
            else
            {
                return string.Empty;
            }
        }

        protected void btnSaveContacts_Click(object sender, EventArgs e)
        {
            try
            {
                // Save the contact information
                UpdateAllContactFields();

                // Refresh ONLY the contact displays without full page refresh
                BindMAPCohortContactData();

                // Show success message
                lblUserMessage.CssClass = "alert alert-success";
                lblUserMessage.Text = "Institution contacts updated successfully.";

                // Close the modal and stay on Contact Log tab
                ScriptManager.RegisterStartupScript(this, this.GetType(), "closeContactModal",
                    @"closeContactEditModal(); 
                      // Ensure we stay on Contact Log tab
                      if (typeof switchToContactLogTab === 'function') {
                          switchToContactLogTab();
                      }", true);
            }
            catch (Exception ex)
            {
                lblUserMessage.CssClass = "alert alert-danger";
                lblUserMessage.Text = "Error updating contacts: " + ex.Message;
            }
        }

        private void LoadContactData()
        {
            try
            {
                DataTable dtMAPCohortContacts = GetMAPCohortContactData();
        
                if (dtMAPCohortContacts != null && dtMAPCohortContacts.Rows.Count > 0)
                {
                    DataRow dr = dtMAPCohortContacts.Rows[0];
            
                    // Load MAP Workflow contacts
                    rtbEditLeadManager.Text = dr["LEAD_MANAGER"]?.ToString() ?? "";
                    rtbEditLeadManagerEmail.Text = dr["LEAD_MANAGER_EMAIL"]?.ToString() ?? "";
                    rtbEditLeadInitiator.Text = dr["LEAD_INITIATOR"]?.ToString() ?? "";
                    rtbEditLeadInitiatorEmail.Text = dr["LEAD_INITIATOR_EMAIL"]?.ToString() ?? "";
                    rtbEditFacultyLead.Text = dr["FACULTY_LEAD"]?.ToString() ?? "";
                    rtbEditFacultyLeadEmail.Text = dr["FACULTY_LEAD_EMAIL"]?.ToString() ?? "";
                    rtbEditArticulationOfficer.Text = dr["ARTICULATION_OFFICER"]?.ToString() ?? "";
                    rtbEditArticulationOfficerEmail.Text = dr["ARTICULATION_OFFICER_EMAIL"]?.ToString() ?? "";
            
                    // Load Veterans Resource contacts
                    rtbEditSchoolCertifyingOfficial.Text = dr["SCHOOL_CERTIFYING_OFFICIAL"]?.ToString() ?? "";
                    rtbEditSchoolCertifyingOfficialEmail.Text = dr["VETERAN_SCHOOL_CERTIFYING_OFFICIAL_EMAIL"]?.ToString() ?? "";
                    rtbEditVeteranRepCounselor.Text = dr["VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION"]?.ToString() ?? "";
                    rtbEditVeteranRepCounselorEmail.Text = dr["VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION_EMAIL"]?.ToString() ?? "";
            
                    // Load Institution contacts
                    rtbEditPrimaryContact.Text = dr["PRIMARY_CONTACT"]?.ToString() ?? "";
                    rtbEditPrimaryContactEmail.Text = dr["PRIMARY_CONTACT_EMAIL"]?.ToString() ?? "";
                    rtbEditCPLCounselorContact.Text = dr["CPL_COUNCELOR_CONTACT"]?.ToString() ?? "";
                    rtbEditCPLCounselorContactEmail.Text = dr["CPL_COUNCELOR_CONTACT_EMAIL"]?.ToString() ?? "";
                    rtbEditCPLCoordinator.Text = dr["CPL_COORDINATOR"]?.ToString() ?? "";
                    rtbEditCPLCoordinatorEmail.Text = dr["CPL_COORDINATOR_EMAIL"]?.ToString() ?? "";
                    rtbEditAcademicSenatePresident.Text = dr["ACADEMIC_SENATE_PRESIDENT"]?.ToString() ?? "";
                    rtbEditAcademicSenatePrezEmail.Text = dr["ACADEMIC_SENATE_PRESIDENT_EMAIL"]?.ToString() ?? "";
                    rtbEditCollegePresident.Text = dr["CEO"]?.ToString() ?? "";
                    rtbEditCollegePrezEmail.Text = dr["CEO_EMAIL"]?.ToString() ?? "";
                    rtbEditCurriculumSpecialist.Text = dr["IT_CONTACT"]?.ToString() ?? "";
                    rtbEditCurriculumSpecialistEmail.Text = dr["IT_CONTACT_EMAIL"]?.ToString() ?? "";
                    rtbEditVPAA.Text = dr["VPAA"]?.ToString() ?? "";
                    rtbEditVPAAEmail.Text = dr["VPAA_EMAIL"]?.ToString() ?? "";
                    rtbEditVPSS.Text = dr["VPSS"]?.ToString() ?? "";
                    rtbEditVPSSEmail.Text = dr["VPSS_EMAIL"]?.ToString() ?? "";
                }

                ScriptManager.RegisterStartupScript(this, this.GetType(), "ensureModalVisible",
                    @"
                    if (document.getElementById('contactEditModal').style.display !== 'block') {
                        document.getElementById('contactEditModal').style.display = 'block';
                        document.body.style.overflow = 'hidden';
                    }
                    ", true);
            }
            catch (Exception ex)
            {
                lblUserMessage.CssClass = "alert alert-danger";
                lblUserMessage.Text = "Error loading contact data: " + ex.Message;
            }
        }


        private void UpdateAllContactFields()
        {
            // Update MAP Workflow fields
            UpdateMAPCohortByField("LEAD_MANAGER", rtbEditLeadManager.Text);
            UpdateMAPCohortByField("LEAD_MANAGER_EMAIL", rtbEditLeadManagerEmail.Text);
            UpdateMAPCohortByField("LEAD_INITIATOR", rtbEditLeadInitiator.Text);
            UpdateMAPCohortByField("LEAD_INITIATOR_EMAIL", rtbEditLeadInitiatorEmail.Text);
            UpdateMAPCohortByField("FACULTY_LEAD", rtbEditFacultyLead.Text);
            UpdateMAPCohortByField("FACULTY_LEAD_EMAIL", rtbEditFacultyLeadEmail.Text);
            UpdateMAPCohortByField("ARTICULATION_OFFICER", rtbEditArticulationOfficer.Text);
            UpdateMAPCohortByField("ARTICULATION_OFFICER_EMAIL", rtbEditArticulationOfficerEmail.Text);

            // Update Veterans Resource fields
            UpdateMAPCohortByField("SCHOOL_CERTIFYING_OFFICIAL", rtbEditSchoolCertifyingOfficial.Text);
            UpdateMAPCohortByField("VETERAN_SCHOOL_CERTIFYING_OFFICIAL_EMAIL", rtbEditSchoolCertifyingOfficialEmail.Text);
            UpdateMAPCohortByField("VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION", rtbEditVeteranRepCounselor.Text);
            UpdateMAPCohortByField("VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION_EMAIL", rtbEditVeteranRepCounselorEmail.Text);

            // Update Institution Contact fields
            UpdateMAPCohortByField("PRIMARY_CONTACT", rtbEditPrimaryContact.Text);
            UpdateMAPCohortByField("PRIMARY_CONTACT_EMAIL", rtbEditPrimaryContactEmail.Text);
            UpdateMAPCohortByField("CPL_COUNCELOR_CONTACT", rtbEditCPLCounselorContact.Text);
            UpdateMAPCohortByField("CPL_COUNCELOR_CONTACT_EMAIL", rtbEditCPLCounselorContactEmail.Text);
            UpdateMAPCohortByField("CPL_COORDINATOR", rtbEditCPLCoordinator.Text);
            UpdateMAPCohortByField("CPL_COORDINATOR_EMAIL", rtbEditCPLCoordinatorEmail.Text);
            UpdateMAPCohortByField("ACADEMIC_SENATE_PRESIDENT", rtbEditAcademicSenatePresident.Text);
            UpdateMAPCohortByField("ACADEMIC_SENATE_PRESIDENT_EMAIL", rtbEditAcademicSenatePrezEmail.Text);
            UpdateMAPCohortByField("CEO", rtbEditCollegePresident.Text);
            UpdateMAPCohortByField("CEO_EMAIL", rtbEditCollegePrezEmail.Text);
            UpdateMAPCohortByField("IT_CONTACT", rtbEditCurriculumSpecialist.Text);
            UpdateMAPCohortByField("IT_CONTACT_EMAIL", rtbEditCurriculumSpecialistEmail.Text);
            UpdateMAPCohortByField("VPAA", rtbEditVPAA.Text);
            UpdateMAPCohortByField("VPAA_EMAIL", rtbEditVPAAEmail.Text);
            UpdateMAPCohortByField("VPSS", rtbEditVPSS.Text);
            UpdateMAPCohortByField("VPSS_EMAIL", rtbEditVPSSEmail.Text);
        }

        private void UpdateMAPCohortByField(string tableField, string valueToChange)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UpdateMAPCohortByField", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("CollegeName", Session["College"].ToString());
                cmd.Parameters.AddWithValue("TableField", tableField);
                cmd.Parameters.AddWithValue("NewTexttoChange", valueToChange);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }

        public void ClearInputs()
        {
            try
            {
                // CLEAR ALL TEXT FIELDS
                rtFirstName.Text = "";
                rtLastName.Text = "";
                rtPassword.Text = "";
                rtUserName.Text = "";
                rtbEmail.Text = "";
                rtTitle.Text = "";

                // CLEAR ALL COMBO BOX SELECTIONS
                rcbRoles.ClearSelection();
                rcbCollegeRoles.ClearSelection();
                rcbAdditionalRoles.ClearSelection();
                rcbUserSubjects.ClearSelection();

                // RESET DROPDOWN TO FIRST ITEM (USUALLY EMPTY)
                if (rcbRoles.Items.Count > 0)
                {
                    rcbRoles.SelectedIndex = 0;
                    rcbRoles.Text = "";
                }

                // UNCHECK ALL ITEMS IN MULTI-SELECT COMBO BOXES
                foreach (RadComboBoxItem item in rcbCollegeRoles.Items)
                {
                    item.Checked = false;
                }
                foreach (RadComboBoxItem item in rcbAdditionalRoles.Items)
                {
                    item.Checked = false;
                }
                foreach (RadComboBoxItem item in rcbUserSubjects.Items)
                {
                    item.Checked = false;
                }

                // SET DEFAULT CHECKBOX VALUES FOR NEW USER
                rchkAutomaticNotification.Checked = true;
                rchkWelcome.Checked = true;
                rchkSuperUser.Checked = false;
                rchkDistrictAdministrator.Checked = false;
                rchkActive.Checked = true;
                rchkStudentInquiry.Checked = false;
                rchkMAPInitiative.Checked = false;
                rchkEnable2FAForTesting.Checked = false;
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error clearing input fields", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void EditUser(GridDataItem item)
        {
            ClearInputs();
            sqlAdditionalRoles.SelectParameters["HideImplementation"].DefaultValue = "false";
            Int32 userID = Convert.ToInt32(item["UserID"].Text);
            UserData p = Controllers.User.GetUserDataById(userID);
            bool isFaculty = false;

            hfUserID.Value = userID.ToString();

            if (newUserExplanation != null)
            {
                newUserExplanation.Style["display"] = "none";
            }

            sqlRoles.DataBind();
            rcbRoles.DataBind();

            rtFirstName.Text = p.FirstName;
            rtLastName.Text = p.LastName;
            if (IsNoLoginUsername(p.UserName))
            {
                rtUserName.Text = string.Empty; // show blank to user
                rtUserName.Attributes["data-nologin-username"] = p.UserName; // keep original placeholder
            }
            else
            {
                rtUserName.Text = p.UserName;
                rtUserName.Attributes.Remove("data-nologin-username");
            }
            rtbEmail.Text = p.Email;

            rtTitle.Text = item["Title"].Text == "&nbsp;" ? "" : item["Title"].Text;

            rtPassword.Text = getUserPassword(GlobalUtil.Decrypt(p.Password));

            string userRoleID = GetUserPrimaryRole(userID, p.RoleID);

            sqlAdditionalRoles.DataBind();
            sqlUserSubjects.DataBind();
            rcbAdditionalRoles.DataBind();
            rcbUserSubjects.DataBind();

            rcbRoles.SelectedValue = userRoleID;

            //PopulateCollegeRoles(item["CollegeRoles"].Text);
            PopulateCollegeRolesFromDatabase(userID);
            PopulateAdditionalRoles(userID);
            PopulateUserSubjects(userID);

            isFaculty = UserHasFacultyRoleAnyType(userID);
            rchkAutomaticNotification.Checked = p.AutomaticNotify;
            rchkWelcome.Checked = p.Welcome;
            rchkSuperUser.Checked = p.SuperUser;
            rchkDistrictAdministrator.Checked = p.DistrictAdministrator;
            rchkActive.Visible = true;
            rchkActive.Checked = GetActive(p.UserID);

            PopulateUserCheckboxes(userID);

            if (norco_db.GetStageOrderByRoleId(p.CollegeID, p.RoleID) != 4)
            {
                sqlRoles.SelectParameters["HideImplementation"].DefaultValue = "true";
                sqlAdditionalRoles.SelectParameters["HideImplementation"].DefaultValue = "true";

                sqlRoles.DataBind();
                sqlAdditionalRoles.DataBind();
                rcbRoles.DataBind();
                rcbAdditionalRoles.DataBind();

                rcbRoles.SelectedValue = userRoleID;
                PopulateAdditionalRoles(userID);
            }
            rchkEnable2FAForTesting.Checked = p.Enable2FAForTesting;

            pnlUserSubjects.Visible = false;
            if (isFaculty)
            {
                pnlUserSubjects.Visible = true;
            }
            rbUpdate.Visible = true;
            rbSave.Visible = false;

            toggleUserRoles(userID, isFaculty);
            lblUserMessage.Text = string.Empty;
            lblUserMessage.CssClass = string.Empty;

            rbResetPassword.Visible = (bool)Session["SuperUser"] == true ? false : true;

            // FIXED: Properly set Resend Credentials button visibility
            btnResendCredentials.Visible = !string.IsNullOrEmpty(hfUserID.Value) && hfUserID.Value != "0";
            if (btnResendCredentials.Visible)
            {
                btnResendCredentials.Style.Remove("display");
                btnResendCredentials.Style["display"] = "inline-flex";
            }

            rtPassword.Enabled = (bool)Session["SuperUser"];
            rgUserSubjects.DataBind();

            string JavaScript = "Reset_passwordChangedIndicator();";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", JavaScript, true);

            rtUserInfoTab.Text = "Existing User Information";
            pnlUser.Visible = true;

            RadTabStrip1.Visible = true;
            RadMultiPage1.Visible = true;

            string showFormScript = @"openUserModal('Edit User');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "showUserForm", showFormScript, true);

            string initializeScript = @"
                setTimeout(function() {
                    initializeSubjectsDropdown();
                    // FIXED: Ensure all fields are properly initialized without conflicts
                    initUsernameRoleAccess();
                    setTimeout(function() {
                        initializeSubjectsDropdown();
                        initUsernameRoleAccess();
                    }, 100);
                }, 300);";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "initSubjectsAfterLoad", initializeScript, true);
        }

        private string GetUserPrimaryRole(int userID, int? userDataRoleID)
        {
            if (userDataRoleID.HasValue && userDataRoleID.Value > 0)
            {
                return userDataRoleID.Value.ToString();
            }

            // If null or 0, check ROLES_USER table for default role
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string query = @"SELECT RoleID FROM ROLES_USER 
                           WHERE UserID = @UserID AND DefaultRole = 1";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        return result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error getting user primary role", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }

            return "0"; 
        }
        private void PopulateCollegeRolesFromDatabase(int userID)
        {
            rcbCollegeRoles.ClearSelection();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string query = @"SELECT CollegeRoles FROM TBLUSERS WHERE UserID = @UserID";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string collegeRoles = result.ToString();
                        if (!string.IsNullOrEmpty(collegeRoles))
                        {
                            string[] roles = collegeRoles.Split(',');
                            foreach (string role in roles)
                            {
                                string trimmedRole = role.Trim();
                                var item = rcbCollegeRoles.Items.FindItemByValue(trimmedRole);
                                if (item != null)
                                {
                                    item.Checked = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error populating college roles from database", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        protected void rgUsers_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try {
                if (e.CommandName == "EditUser")
                {
                    GridDataItem item = (GridDataItem)e.Item;
                    EditUser(item);
                }
                //else if (e.CommandName == "RowClick")
                //{
                //    GridDataItem item = (GridDataItem)rgUsers.MasterTableView.Items[rgUsers.SelectedItems[0].ItemIndex];
                //    sqlAdditionalRoles.SelectParameters["HideImplementation"].DefaultValue = "false";
                //    Int32 userID = Convert.ToInt32(item["UserID"].Text);
                //    UserData p = Controllers.User.GetUserDataById(userID);
                //    bool isFaculty = false;

                //    hfUserID.Value = userID.ToString();


                //    sqlRoles.DataBind();
                //    rcbRoles.DataBind();

                    

                //    //tbUserID.Text = p.UserID.ToString();
                //    rtFirstName.Text = p.FirstName;
                //    rtLastName.Text = p.LastName;
                //    rtUserName.Text = p.UserName;
                //    rtbEmail.Text = p.Email;

                //    rtTitle.Text = item["Title"].Text == "&nbsp;" ? "" : item["Title"].Text;

                //    rtPassword.Text = getUserPassword(GlobalUtil.Decrypt(p.Password));

                //    rcbRoles.SelectedValue = item["RoleID"].Text== "&nbsp;" ? "0":p.RoleID.ToString();

                //    sqlAdditionalRoles.DataBind();

                //    sqlUserSubjects.DataBind();

                //    rcbAdditionalRoles.DataBind();
                //    rcbUserSubjects.DataBind();

                //    PopulateCollegeRoles(item["CollegeRoles"].Text);

                //    PopulateAdditionalRoles(userID);

                //    PopulateUserSubjects(userID);


                //    isFaculty = Convert.ToBoolean(p.ReviewArticulations);
                //    rchkAutomaticNotification.Checked = p.AutomaticNotify;
                //    rchkWelcome.Checked = p.Welcome;
                //    rchkSuperUser.Checked = p.SuperUser;
                //    rchkDistrictAdministrator.Checked = p.DistrictAdministrator;
                //    rchkActive.Visible = true;
                //    rchkActive.Checked = GetActive(p.UserID);

                //    bool studentInquiry = false;
                //    bool mapInitiative = false;

                //    //if (bool.TryParse(item["StudentInquiry"].Text, out studentInquiry))
                //    //{
                //    //    rchkStudentInquiry.Checked = studentInquiry;
                //    //}

                //    //if (bool.TryParse(item["MAPInitiative"].Text, out mapInitiative))
                //    //{
                //    //    rchkMAPInitiative.Checked = mapInitiative;
                //    //}

                //    //bool.TryParse(item["StudentInquiry"].Text, out studentInquiry);
                //    //rchkStudentInquiry.Checked = studentInquiry;

                //    //// Parse and set MAPInitiative checkbox - always set the checkbox value  
                //    //bool.TryParse(item["MAPInitiative"].Text, out mapInitiative);
                //    //rchkMAPInitiative.Checked = mapInitiative;

                //    PopulateUserCheckboxes(userID);


                //    if (norco_db.GetStageOrderByRoleId(p.CollegeID, p.RoleID) != 4)
                //    {
                //        sqlRoles.SelectParameters["HideImplementation"].DefaultValue = "true";
                //        sqlAdditionalRoles.SelectParameters["HideImplementation"].DefaultValue = "true";

                //        sqlRoles.DataBind();
                //        sqlAdditionalRoles.DataBind();
                //        rcbRoles.DataBind();
                //        rcbAdditionalRoles.DataBind(); // Add this line

                //        rcbRoles.SelectedValue = item["RoleID"].Text == "&nbsp;" ? "0" : p.RoleID.ToString();
                //        PopulateAdditionalRoles(userID);
                //    }
                //    rchkEnable2FAForTesting.Checked = p.Enable2FAForTesting;

                //    pnlUserSubjects.Visible = false;
                //    if (isFaculty)
                //    {
                //        pnlUserSubjects.Visible = true;
                //    }
                //    rbUpdate.Visible = true;
                //    rbSave.Visible = false;
                    
                    
                //    toggleUserRoles(userID, isFaculty);
                //    lblUserMessage.Text = string.Empty;
                //    lblUserMessage.CssClass = string.Empty;
                    
                //    rbResetPassword.Visible = (bool)Session["SuperUser"] == true ? false : true;
                //    rbResend.Visible = (bool)Session["SuperUser"];
                //    rtPassword.Enabled = (bool)Session["SuperUser"];
                //    rgUserSubjects.DataBind();

                //    string JavaScript = "Reset_passwordChangedIndicator();";
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", JavaScript, true);

                //    rtUserInfoTab.Text = "Existing User Information";
                //    pnlUser.Visible = true;

                //    RadTabStrip1.Visible = true;
                //    RadMultiPage1.Visible = true;
                //}
                if (e.CommandName == "Filter")
                {
                    RadGrid grid = (RadGrid)sender;
                    var excludedColumns = new string[] {};
                    ViewState["FilterAndSortBuilder"] = new RadGridFilterAndSortSqlBuilder(excludedColumns);
                    var filterPair = (Pair)e.CommandArgument;
                    var filterValue = grid.MasterTableView.GetColumn(filterPair.Second.ToString()).CurrentFilterValue.ToString();
                    var filterAndSortBuilder = (RadGridFilterAndSortSqlBuilder)ViewState["FilterAndSortBuilder"];
                    var filter = new RadGridFilterAndSortSqlBuilder.RadGridFilter()
                    {
                        FilterFunction = filterPair.First.ToString(),
                        ColumnName = filterPair.Second.ToString(),
                        Value = filterValue,
                        ColumnPrefix = "u",
                        ParameterLength = 300
                    };
                    filterAndSortBuilder.AddFilter(filter);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Click/Filter User Grid", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }



        protected void rbUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear any previous error messages
                lblUserMessage.Text = "";
                lblUserMessage.CssClass = "";

                if (unselectedMailRole())
                {
                    // Validation failed - modal should stay open
                    return;
                }

                updateUserData();
                RefreshUsersGrid();

                // Success - clear messages and close modal
                lblUserMessage.Text = "";
                lblUserMessage.CssClass = "";

                ScriptManager.RegisterStartupScript(this, this.GetType(), "updateCompleteAndClose",
                    "closeUserModal();", true);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Update user button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                lblUserMessage.CssClass = "alert alert-warning";
                lblUserMessage.Text = "Error Message: " + ex.Message;

                // Keep modal open on exception
                ScriptManager.RegisterStartupScript(this, this.GetType(), "keepModalOpenUpdateError",
                    "document.getElementById('userModal').style.display = 'block';", true);
                return;
            }
        }

        protected void rbResend_Click(object sender, EventArgs e)
        {
            try
            {
                updateUserData();
                sendCredentialsEmail("MAP Account Recovery Information");
                lblUserMessage.CssClass = "alert alert-warning";
                lblUserMessage.Text = "Message: User credentials Sent Successfully";
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Resend Email button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                lblUserMessage.CssClass = "alert alert-warning";
                lblUserMessage.Text = "Error Message: " + ex.Message;
            }
        }

        private void PopulateCollegeRoles(string collegeRolesText)
        {
            rcbCollegeRoles.ClearSelection();
            if (!string.IsNullOrEmpty(collegeRolesText) && collegeRolesText != "&nbsp;")
            {
                string[] roles = collegeRolesText.Split(',');
                foreach (string role in roles)
                {
                    string trimmedRole = role.Trim();
                    var item = rcbCollegeRoles.Items.FindItemByValue(trimmedRole);
                    if (item != null)
                    {
                        item.Checked = true;
                    }
                }
            }
        }

        protected void cvCollegeRoles_ServerValidate(object source, ServerValidateEventArgs args)
        {
            try
            {
                // Check if any college roles are selected
                var checkedItems = rcbCollegeRoles.CheckedItems;
                args.IsValid = checkedItems != null && checkedItems.Count > 0;

                if (!args.IsValid)
                {
                    cvCollegeRoles.ErrorMessage = "* At least one College Role must be selected";
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error validating college roles", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                args.IsValid = false;
                cvCollegeRoles.ErrorMessage = "* Validation error occurred";
            }
        }

        private void PopulateAdditionalRoles(int userID)
        {
            rcbAdditionalRoles.ClearSelection();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string query = @"SELECT R.RoleID, R.RoleName 
                    FROM ROLES_USER RU 
                    JOIN ROLES R ON RU.RoleID = R.RoleID 
                    WHERE RU.UserID = @UserID 
                    AND R.IsAdditionalRole = 1 
                    AND RU.DefaultRole = 0";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string roleId = reader["RoleID"].ToString();
                            var item = rcbAdditionalRoles.Items.FindItemByValue(roleId);
                            if (item != null)
                            {
                                item.Checked = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error populating additional roles", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void PopulateUserSubjects(int userID)
        {
            rcbUserSubjects.ClearSelection();
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string query = @"SELECT US.SubjectID 
                            FROM UserSubjects US 
                            WHERE US.UserID = @UserID";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string subjectId = reader["SubjectID"].ToString();
                            var item = rcbUserSubjects.Items.FindItemByValue(subjectId);
                            if (item != null)
                            {
                                item.Checked = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error populating user subjects", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void PopulateUserCheckboxes(int userID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string query = @"SELECT StudentInquiry, MAPInitiative 
                           FROM TBLUSERS 
                           WHERE UserID = @UserID";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Handle StudentInquiry
                            bool studentInquiry = false;
                            if (reader["StudentInquiry"] != DBNull.Value)
                            {
                                studentInquiry = Convert.ToBoolean(reader["StudentInquiry"]);
                            }
                            rchkStudentInquiry.Checked = studentInquiry;

                            // Handle MAPInitiative
                            bool mapInitiative = false;
                            if (reader["MAPInitiative"] != DBNull.Value)
                            {
                                mapInitiative = Convert.ToBoolean(reader["MAPInitiative"]);
                            }
                            rchkMAPInitiative.Checked = mapInitiative;
                        }
                        else
                        {
                            // User not found, set defaults
                            rchkStudentInquiry.Checked = false;
                            rchkMAPInitiative.Checked = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error populating user checkboxes", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                // Set defaults on error
                rchkStudentInquiry.Checked = false;
                rchkMAPInitiative.Checked = false;
            }
        }

        private const string NoLoginPrefix = "__NOLOGIN__";

        private bool IsNoLoginUsername(string userName)
        {
            return !string.IsNullOrEmpty(userName) &&
                   userName.StartsWith(NoLoginPrefix, StringComparison.Ordinal);
        }

        private string GenerateNoLoginUsername()
        {
            // Short, unique, non-colliding placeholder
            return NoLoginPrefix + Guid.NewGuid().ToString("N").Substring(0, 10);
        }

        /* Returns the value that should be persisted to DB:
         * - Real username if provided
         * - Existing placeholder (stored in attribute) if still blank
         * - New placeholder if first time blank
         * Also sets/maintains the attribute for subsequent edits.
         */
        private string ResolveUserNameForPersistence()
        {
            var typed = rtUserName.Text?.Trim();

            if (!string.IsNullOrEmpty(typed))
            {
                // User provided a real username; clear any placeholder attribute
                rtUserName.Attributes.Remove("data-nologin-username");
                return typed;
            }

            // Still blank; see if we have a stored placeholder from a previous edit
            var existingPlaceholder = rtUserName.Attributes["data-nologin-username"];
            if (!string.IsNullOrEmpty(existingPlaceholder))
            {
                return existingPlaceholder;
            }

            // First creation with no username
            var newPlaceholder = GenerateNoLoginUsername();
            rtUserName.Attributes["data-nologin-username"] = newPlaceholder;
            return newPlaceholder;
        }

        private void updateUserData()
        {
            try
            {
                if (unselectedMailRole())
                {
                    return;
                }

                int roleId = 0;
                int.TryParse(rcbRoles.SelectedValue, out roleId);

                string userNameToPersist = ResolveUserNameForPersistence();
                bool hasRealUserName = !IsNoLoginUsername(userNameToPersist);

                String oldPassword = userOldPassword;
                userPasswordValue = rtPassword.Text;
                int updUser = 0;

                if (Session["SuperUser"].ToString() == "False")
                {
                    updUser = Controllers.User.UpdateNotSuperUser(
                        userNameToPersist,
                        rtFirstName.Text,
                        rtLastName.Text,
                        rtbEmail.Text,
                        roleId,
                        Convert.ToInt32(hfUserID.Value),
                        rchkAutomaticNotification.Checked,
                        rchkWelcome.Checked,
                        rchkSuperUser.Checked,
                        rchkDistrictAdministrator.Checked,
                        rchkEnable2FAForTesting.Checked);
                }
                else
                {
                    updUser = Controllers.User.UpdateUser(
                        userNameToPersist,
                        GlobalUtil.Encrypt(userPasswordValue),
                        rtFirstName.Text,
                        rtLastName.Text,
                        rtbEmail.Text,
                        roleId,
                        Convert.ToInt32(hfUserID.Value),
                        rchkAutomaticNotification.Checked,
                        rchkWelcome.Checked,
                        rchkSuperUser.Checked,
                        rchkDistrictAdministrator.Checked,
                        rchkEnable2FAForTesting.Checked);
                }

                if (updUser == 0)
                {
                    UpdateAdditionalUserFields(Convert.ToInt32(hfUserID.Value));
                    UpdateUserPrimaryRole(Convert.ToInt32(hfUserID.Value), Convert.ToInt32(rcbRoles.SelectedValue));

                    SetActiveUser(Convert.ToInt32(hfUserID.Value), (bool)rchkActive.Checked);
                    lblUserMessage.CssClass = "alert alert-success";
                    lblUserMessage.Text = Resources.Messages.UserUpdated;
                    rtPassword.Text = getUserPassword(userPasswordValue);

                    RefreshContactLogData();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "closeModal", "closeUserModal();", true);
                }
                else
                {
                    lblUserMessage.CssClass = "alert-warning";
                    lblUserMessage.Text = Resources.Messages.UserExist;
                }

                bool isPrimaryFaculty = rcbRoles.Text.Trim() == "Faculty";
                bool hasAdditionalFaculty = UserHasFacultyRoleAnyType(Convert.ToInt32(hfUserID.Value));
                bool isFaculty = isPrimaryFaculty || hasAdditionalFaculty;
                DeleteFacultySubjectsForNotFaculties(Convert.ToInt32(hfUserID.Value), isFaculty);
                toggleUserRoles(Convert.ToInt32(hfUserID.Value), isFaculty);
                rgUserRoles.DataBind();

                int currentUserID = Convert.ToInt32(hfUserID.Value);

                //rgUsers.DataBind();
                rgUserSubjects.Rebind();


            }
            catch (Exception ex)
            {
                lblUserMessage.CssClass = "alert alert-warning";
                lblUserMessage.Text = "Error Message: " + ex.Message;
            }
        }

        private void UpdateUserPrimaryRole(int userID, int roleID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    // First, remove any existing DefaultRole = true entries for this user
                    string clearQuery = @"UPDATE ROLES_USER SET DefaultRole = 0 WHERE UserID = @UserID";
                    SqlCommand clearCmd = new SqlCommand(clearQuery, connection);
                    clearCmd.Parameters.AddWithValue("@UserID", userID);
                    clearCmd.ExecuteNonQuery();

                    // Check if this role already exists in ROLES_USER for this user
                    string checkQuery = @"SELECT COUNT(*) FROM ROLES_USER WHERE UserID = @UserID AND RoleID = @RoleID";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, connection);
                    checkCmd.Parameters.AddWithValue("@UserID", userID);
                    checkCmd.Parameters.AddWithValue("@RoleID", roleID);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        // Update existing entry to be the default role
                        string updateQuery = @"UPDATE ROLES_USER SET DefaultRole = 1 WHERE UserID = @UserID AND RoleID = @RoleID";
                        SqlCommand updateCmd = new SqlCommand(updateQuery, connection);
                        updateCmd.Parameters.AddWithValue("@UserID", userID);
                        updateCmd.Parameters.AddWithValue("@RoleID", roleID);
                        updateCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        // Insert new entry as default role
                        string insertQuery = @"INSERT INTO ROLES_USER (UserID, RoleID, DefaultRole) VALUES (@UserID, @RoleID, 1)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                        insertCmd.Parameters.AddWithValue("@UserID", userID);
                        insertCmd.Parameters.AddWithValue("@RoleID", roleID);
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error updating user primary role", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                throw;
            }
        }

        private void RefreshUsersGrid()
        {
            try
            {
                // Store current page size to preserve "All" selection
                int currentPageSize = rgUsers.PageSize;

                sqlUsers.DataBind();
                rgUsers.DataBind();

                // Restore page size if it was set to "All" (large number)
                if (currentPageSize > 1000) // Assume values > 1000 indicate "All" was selected
                {
                    var data = sqlUsers.Select(DataSourceSelectArguments.Empty) as DataView;
                    if (data != null && data.Count > 0)
                    {
                        rgUsers.PageSize = data.Count;
                    }
                }

                rgUsers.Rebind();

                RefreshContactLogData();

                if (rbSave.Visible) // If Save button is visible, we're adding a new user
                {
                    hfUserID.Value = "";
                }

                // Clear any messages after a delay
                ScriptManager.RegisterStartupScript(this, this.GetType(), "clearMessage",
                    "setTimeout(function() { document.querySelector('#lblUserMessage').innerHTML = ''; }, 3000);", true);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error refreshing users grid", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private void UpdateAdditionalUserFields(int userID)
        {
            try
            {
                // Update Title field
                UpdateUserTitle(userID, rtTitle.Text);

                // Update College Roles
                UpdateUserCollegeRoles(userID, GetSelectedComboBoxValues(rcbCollegeRoles));

                // Update Additional Roles
                UpdateUserAdditionalRoles(userID, GetSelectedComboBoxValues(rcbAdditionalRoles));

                // Update User Subjects  
                UpdateUserSubjects(userID, GetSelectedComboBoxValues(rcbUserSubjects));

                // Update new checkboxes
                UpdateUserCheckboxes(userID,
                    rchkStudentInquiry.Checked ?? false,
                    rchkMAPInitiative.Checked ?? false);

                // Update CreatedDate to current date/time
                UpdateUserCreatedDate(userID);

            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error updating additional user fields", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                throw;
            }
        }

        private void UpdateUserCreatedDate(int userID)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string query = "UPDATE TBLUSERS SET CreatedDate = @CreatedDate WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@UserID", userID);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateUserTitle(int userID, string title)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string query = "UPDATE TBLUSERS SET Title = @Title WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@UserID", userID);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateUserCollegeRoles(int userID, string collegeRoles)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string query = "UPDATE TBLUSERS SET CollegeRoles = @CollegeRoles WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@CollegeRoles", collegeRoles);
                cmd.Parameters.AddWithValue("@UserID", userID);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateUserAdditionalRoles(int userID, string additionalRoleIDs)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                // Delete only additional roles (not primary roles)
                string deleteQuery = @"DELETE FROM ROLES_USER 
                                     WHERE UserID = @UserID 
                                     AND RoleID IN (SELECT RoleID FROM ROLES WHERE IsAdditionalRole = 1)
                                     AND DefaultRole = 0";
                SqlCommand deleteCmd = new SqlCommand(deleteQuery, connection);
                deleteCmd.Parameters.AddWithValue("@UserID", userID);

                connection.Open();
                deleteCmd.ExecuteNonQuery();

                if (!string.IsNullOrEmpty(additionalRoleIDs))
                {
                    string[] roleIds = additionalRoleIDs.Split(',');
                    foreach (string roleId in roleIds)
                    {
                        if (!string.IsNullOrEmpty(roleId.Trim()))
                        {

                            string checkPrimaryQuery = @"SELECT COUNT(*) FROM ROLES_USER 
                                                       WHERE UserID = @UserID AND RoleID = @RoleID AND DefaultRole = 1";
                            SqlCommand checkPrimaryCmd = new SqlCommand(checkPrimaryQuery, connection);
                            checkPrimaryCmd.Parameters.AddWithValue("@UserID", userID);
                            checkPrimaryCmd.Parameters.AddWithValue("@RoleID", Convert.ToInt32(roleId.Trim()));
                            int primaryExists = (int)checkPrimaryCmd.ExecuteScalar();


                            if (primaryExists == 0)
                            {
                                string insertQuery = @"INSERT INTO ROLES_USER (UserID, RoleID, DefaultRole) 
                                                     VALUES (@UserID, @RoleID, 0)";
                                SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                                insertCmd.Parameters.AddWithValue("@UserID", userID);
                                insertCmd.Parameters.AddWithValue("@RoleID", Convert.ToInt32(roleId.Trim()));
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
        }

        private void UpdateUserSubjects(int userID, string subjectIDs)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string deleteQuery = "DELETE FROM UserSubjects WHERE UserID = @UserID";
                SqlCommand deleteCmd = new SqlCommand(deleteQuery, connection);
                deleteCmd.Parameters.AddWithValue("@UserID", userID);

                connection.Open();
                deleteCmd.ExecuteNonQuery();

                if (!string.IsNullOrEmpty(subjectIDs))
                {
                    string[] subjectIdArray = subjectIDs.Split(',');
                    foreach (string subjectId in subjectIdArray)
                    {
                        if (!string.IsNullOrEmpty(subjectId.Trim()))
                        {
                            string insertQuery = "INSERT INTO UserSubjects (UserID, SubjectID) VALUES (@UserID, @SubjectID)";
                            SqlCommand insertCmd = new SqlCommand(insertQuery, connection);
                            insertCmd.Parameters.AddWithValue("@UserID", userID);
                            insertCmd.Parameters.AddWithValue("@SubjectID", Convert.ToInt32(subjectId.Trim()));
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void UpdateUserCheckboxes(int userID, bool studentInquiry, bool mapInitiative)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string query = @"UPDATE TBLUSERS 
                        SET StudentInquiry = @StudentInquiry, 
                            MAPInitiative = @MAPInitiative 
                        WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@StudentInquiry", studentInquiry);
                cmd.Parameters.AddWithValue("@MAPInitiative", mapInitiative);
                cmd.Parameters.AddWithValue("@UserID", userID);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
        private string GetSelectedComboBoxValues(RadComboBox comboBox)
        {
            List<string> selectedValues = new List<string>();
            foreach (RadComboBoxItem item in comboBox.CheckedItems)
            {
                selectedValues.Add(item.Value);
            }
            return string.Join(",", selectedValues);
        }
        private string getUserPassword(string password)
        {
            userOldPassword = password;
            userPasswordValue = password;
            userPasswordDots = Session["SuperUser"].ToString() == "False" ? "".Trim().PadRight(password.Length, '*') : userPasswordValue;
            return userPasswordDots;
        }

        protected string FormatSubjectsAsBubbles(object subjectsData)
        {
            if (subjectsData == null || subjectsData == DBNull.Value)
                return string.Empty;

            string subjects = subjectsData.ToString();

            if (string.IsNullOrEmpty(subjects) || subjects == "&nbsp;")
                return string.Empty;

            
            string[] subjectArray = subjects.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var bubbles = new List<string>();

            
            var trimmedSubjects = subjectArray.Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToArray();

            if (trimmedSubjects.Length == 0)
                return string.Empty;

            
            int maxDisplay = Math.Min(2, trimmedSubjects.Length);
            for (int i = 0; i < maxDisplay; i++)
            {
                bubbles.Add($"<span class=\"subject-bubble\">{HttpUtility.HtmlEncode(trimmedSubjects[i])}</span>");
            }

            
            if (trimmedSubjects.Length > 2)
            {
                int remainingCount = trimmedSubjects.Length - 2;
                bubbles.Add($"<span class=\"subject-bubble\">+{remainingCount}</span>");
            }

            return string.Join("", bubbles);
        }



        
        protected void SubjectsFilter_TextChanged(object sender, EventArgs e)
        {
            RadTextBox textBox = (RadTextBox)sender;
            GridItem gridItem = (GridItem)textBox.NamingContainer;

            gridItem.OwnerTableView.GetColumn("Subjects").CurrentFilterValue = textBox.Text;
            gridItem.OwnerTableView.Rebind();
        }
        protected string FormatCollegeRolesAsBubbles(object collegeRolesData)
        {
            if (collegeRolesData == null || collegeRolesData == DBNull.Value)
                return string.Empty;

            string collegeRoles = collegeRolesData.ToString();

            if (string.IsNullOrEmpty(collegeRoles) || collegeRoles == "&nbsp;")
                return string.Empty;

            
            string displayRoles = ConvertCollegeRolesToDisplayText(collegeRoles);

            if (string.IsNullOrEmpty(displayRoles))
                return string.Empty;

            
            string[] roles = displayRoles.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var bubbles = new List<string>();

            foreach (string role in roles)
            {
                string trimmedRole = role.Trim();
                if (!string.IsNullOrEmpty(trimmedRole))
                {
                    bubbles.Add($"<span class=\"role-bubble\">{HttpUtility.HtmlEncode(trimmedRole)}</span>");
                }
            }

            return string.Join("", bubbles);
        }

        
        protected void CollegeRolesFilter_TextChanged(object sender, EventArgs e)
        {
            RadTextBox textBox = (RadTextBox)sender;
            GridItem gridItem = (GridItem)textBox.NamingContainer;

            gridItem.OwnerTableView.GetColumn("CollegeRoles").CurrentFilterValue = textBox.Text;
            gridItem.OwnerTableView.Rebind();
        }

        protected string FormatAdditionalRolesAsBubbles(object additionalRolesData)
        {
            if (additionalRolesData == null || additionalRolesData == DBNull.Value)
                return string.Empty;

            string additionalRoles = additionalRolesData.ToString();

            if (string.IsNullOrEmpty(additionalRoles) || additionalRoles == "&nbsp;")
                return string.Empty;

            // Split the roles and create grey bubbles
            string[] roles = additionalRoles.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var bubbles = new List<string>();

            foreach (string role in roles)
            {
                string trimmedRole = role.Trim();
                if (!string.IsNullOrEmpty(trimmedRole))
                {
                    bubbles.Add($"<span class=\"additional-role-bubble\">{HttpUtility.HtmlEncode(trimmedRole)}</span>");
                }
            }

            return string.Join("", bubbles);
        }

        protected void RadComboBoxAdditionalRoles_DataBound(object sender, EventArgs e)
        {
            try
            {
                RadComboBox combo = (RadComboBox)sender;
                GridItem gridItem = (GridItem)combo.NamingContainer;

                // Get the current filter value safely
                string currentFilterValue = gridItem.OwnerTableView.GetColumn("AdditionalRoles").CurrentFilterValue;

                // Only try to set SelectedValue if we have a valid filter value and it exists in the combo
                if (!string.IsNullOrEmpty(currentFilterValue))
                {
                    // Try to find the item by text (role name) since we're filtering by role names
                    RadComboBoxItem matchingItem = combo.Items.FindItemByText(currentFilterValue);
                    if (matchingItem != null)
                    {
                        matchingItem.Selected = true;
                    }
                    else
                    {
                        // If not found by text, try by value (role ID)
                        matchingItem = combo.Items.FindItemByValue(currentFilterValue);
                        if (matchingItem != null)
                        {
                            matchingItem.Selected = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception but don't throw it to prevent breaking the grid
                Logger.LogException(ex, "Error in RadComboBoxAdditionalRoles_DataBound", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void rbResetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                updateUserData();
                sendCredentialsEmail("Map Account Recovery Information");
                lblUserMessage.CssClass = "alert alert-warning";
                lblUserMessage.Text = "Message: Password Email Sent Successfully";
            }
            catch (Exception ex)
            {
                lblUserMessage.CssClass = "alert alert-warning";
                lblUserMessage.Text = "Error Message: " + ex.Message;
            }
        }

        private string GenerateToken(int userId)
        {
            string generatedToken = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("InsertUserTokenAndReturn", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int)).Value = userId;
                        SqlParameter outputParam = new SqlParameter("@GeneratedToken", SqlDbType.VarChar, 30)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outputParam);
                        connection.Open();
                        command.ExecuteNonQuery();
                        generatedToken = outputParam.Value.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating token", ex);
            }
            return generatedToken;
        }

        private void sendCredentialsEmail(string subject)
        {
            if (Session["RoleName"].ToString() == "Ambassador")
            {
                userToken = GenerateToken(Convert.ToInt32(hfUserID.Value));
            }
            var systemNotificationEmail = GlobalUtil.ReadSetting("SystemNotificationEmail");
            var decryptedPwd = userPasswordValue;
            var _subject = subject;
            var _body = String.Empty;
            // 01/28/2025 - temporarily disable this code and use same code as "forgot password" until it can be fixed - ls
            if (subject == "User Credentials")
            {
                _body = GetEmailBody_Password();
                _subject = "Your MAP Account Information"; 
            }
            else {
                _body = Controllers.User.GetUser(rtbEmail.Text);
            }
            var _from = GlobalUtil.ReadSetting("SystemNotificationEmail");
            var _to = rtbEmail.Text;
            var _cc = systemNotificationEmail;
            var _isBodyHtml = true;
            GlobalUtil.SendEmail(_subject, _body, _from, _to, _cc, _isBodyHtml);
        }

        // 01/28/2025 - temporarily disable this code until it can be fixed - ls
        private string GetEmailBody_Password()
        {
            var _body = "";
            var firstName = rtFirstName.Text.Trim();
            var lastName = rtLastName.Text.Trim();
            var userName = rtUserName.Text.Trim();
            var decryptedPwd = userPasswordValue;
            var siteName = HttpContext.Current.Request.Url.Host;
            //var siteName = HttpContext.Current.Request.Url.Host + ":" + HttpContext.Current.Request.Url.Port;
            var college = Session["College"].ToString().Trim();
            var roleName = rcbRoles.Text.Trim();

            // Added by P.BERNAL on 12/10/2024: Updated email body format to match the new design, including all data in the ticket 1559 and a new text.
            _body += $"<p>Dear {firstName + " " + lastName},</p>";
            _body += "<p>Here's your account information for the Mapping Articulated Pathways (MAP) Platform:</p>";
            _body += $"<p>College: {college}</p>";
            _body += $"<p>Role: {roleName}</p>";
            _body += $"<p>Username: {userName}</p>";
            _body += $"<p>Temporary password: {decryptedPwd}</p>";
            _body += $"<p>To set your password and access your account, please log in to: <a href='https://{siteName}/modules/security/TokenVerify.aspx?token={userToken}'>MAP.</a></p>";
            //_body += $"<p>To set your password and access your account, please log in to: <a href='{siteName}/modules/security/Login.aspx'>Click here to Sign into MAP</a></p>";
            //_body += "<p>If you need any assistance, our support team is here to help:</p>";
            //_body += "<p>Chelsea.marada@theinfotechpartners.com</p>";
            return _body;
        }

        protected void rbSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear any previous error messages first
                lblUserMessage.Text = "";
                lblUserMessage.CssClass = "";

                if (unselectedMailRole())
                {
                    // Validation failed - modal should stay open
                    return;
                }

                if (Session["CollegeID"] == null || Convert.ToInt32(Session["CollegeID"]) == 0)
                {
                    lblUserMessage.CssClass = "alert alert-warning";
                    lblUserMessage.Text = "There was a problem creating a new user. Please log out of MAP and back in before trying again.";

                    // Keep modal open for session errors
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "keepModalOpenSession",
                        "document.getElementById('userModal').style.display = 'block';", true);
                    return;
                }
                else
                {
                    if ((bool)Session["SuperUser"] == true)
                    {
                        userPasswordValue = rtPassword.Text.Trim() != "" ? rtPassword.Text.Trim() : userPasswordValue;
                    }

                    int roleId = 0;
                    int.TryParse(rcbRoles.SelectedValue, out roleId);

                    string userNameToPersist = ResolveUserNameForPersistence();
                    bool hasRealUserName = !IsNoLoginUsername(userNameToPersist);

                    var insertUser = Controllers.User.InsertUser(
                        userNameToPersist,
                        GlobalUtil.Encrypt(userPasswordValue),
                        rtFirstName.Text,
                        rtLastName.Text,
                        rtbEmail.Text,
                        roleId,
                        Convert.ToInt32(Session["CollegeID"]),
                        rchkAutomaticNotification.Checked,
                        rchkWelcome.Checked,
                        rchkSuperUser.Checked,
                        rchkDistrictAdministrator.Checked,
                        rchkEnable2FAForTesting.Checked
                    );

                    if (insertUser > 0)
                    {
                        // SUCCESS - Clear messages and close modal
                        lblUserMessage.Text = "";
                        lblUserMessage.CssClass = "";

                        hfUserID.Value = insertUser.ToString();

                        if (roleId > 0)
                        {
                            UpdateUserPrimaryRole(insertUser, roleId);
                        }
                        UpdateAdditionalUserFields(insertUser);

                        hfUserID.Value = insertUser.ToString();
                        if (hasRealUserName)
                        {
                            sendCredentialsEmail("User Credentials");
                        }

                        // Show success message briefly before closing
                        lblUserMessage.CssClass = "alert alert-success";
                        lblUserMessage.Text = Resources.Messages.UserInserted;

                        ClearInputs();
                        rtPassword.Text = autoGeneratePassword();

                        RefreshUsersGrid();
                        RefreshContactLogData();

                        // ONLY close modal on successful save
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "saveCompleteAndRefresh",
                            @"setTimeout(function() { 
                        closeUserModal(); 
                        var grid = $find('" + rgUsers.ClientID + @"');
                        if (grid) { grid.get_masterTableView().rebind(); }
                    }, 200);", true);
                    }
                    else
                    {
                        // User already exists - show error and keep modal open
                        lblUserMessage.CssClass = "alert alert-warning";
                        lblUserMessage.Text = Resources.Messages.UserExist;

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "keepModalOpenUserExists",
                            "document.getElementById('userModal').style.display = 'block';", true);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Save new student button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                lblUserMessage.CssClass = "alert alert-warning";
                lblUserMessage.Text = "Error Message: " + ex.Message;

                // Keep modal open for exceptions
                ScriptManager.RegisterStartupScript(this, this.GetType(), "keepModalOpenException",
                    "document.getElementById('userModal').style.display = 'block';", true);
                return;
            }
        }

        private bool IsPrimaryRoleRequired()
        {
            return !string.IsNullOrWhiteSpace(rtUserName.Text);
        }
        private bool unselectedMailRole()
        {
            if (!IsPrimaryRoleRequired())
                return false;

            bool hasValidRole = false;

            // Check if a valid role is selected
            if (!string.IsNullOrWhiteSpace(rcbRoles.SelectedValue) && rcbRoles.SelectedValue != "0")
            {
                hasValidRole = true;
            }

            if (!hasValidRole)
            {
                lblUserMessage.CssClass = "alert alert-warning";
                lblUserMessage.Text = "If username is filled in, a primary role must be selected";

                // Force the modal to stay open by registering a script
                ScriptManager.RegisterStartupScript(this, this.GetType(), "keepModalOpen",
                    "document.getElementById('userModal').style.display = 'block';", true);

                return true;
            }

            return false;
        }
        protected void rbNewUser_Click(object sender, EventArgs e)
        {
            setNewUser();

        }
        protected bool IsInRole(object collegeRoles, string roleToCheck)
        {
            if (collegeRoles == null || collegeRoles == DBNull.Value)
                return false;

            string roles = collegeRoles.ToString();
            if (string.IsNullOrEmpty(roles))
                return false;

            return roles.Contains(roleToCheck);
        }

        protected bool HasRoleInData(Control container, string roleToCheck)
        {
            
            return false;
        }

        private void BindInstitutionContactData()
        {
            try
            {
                ////sqlMAPWorkflowContacts.DataBind();
                ////sqlVeteransResourceContacts.DataBind();
                ////sqlInstitutionContacts.DataBind();

                //rptMAPAmbassadors.DataBind();
                //rptLeadInitiators.DataBind();
                //rptFacultyLeads.DataBind();
                //rptArticulationOfficers.DataBind();
                //rptVPAA.DataBind();
                //rptVPSS.DataBind();
                //rptSCO.DataBind();
                //rptVeteranCounselors.DataBind();
                //rptPrimaryContacts.DataBind();
                //rptCPLCounselors.DataBind();
                //rptCPLCoordinators.DataBind();
                //rptSenatePresidents.DataBind();
                //rptCollegePresidents.DataBind();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error binding institution contact data", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        public void setNewUser()
        {
            hfUserID.Value = "";
            sqlRoles.SelectParameters["HideImplementation"].DefaultValue = "true";
            sqlAdditionalRoles.SelectParameters["HideImplementation"].DefaultValue = "true";
            sqlAdditionalRoles.DataBind();
            sqlSubjects.DataBind();
            rcbRoles.DataBind();
            rcbAdditionalRoles.DataBind();
            rcbUserSubjects.DataBind();
            rcbCollegeRoles.DataBind();
            ClearInputs();
            rcbRoles.Focus();
            rcbRoles.ClearSelection();
            rcbAdditionalRoles.ClearSelection();
            rcbUserSubjects.ClearSelection();
            rcbCollegeRoles.ClearSelection();
            rbUpdate.Visible = false;
            btnResendCredentials.Style["display"] = "none";
            btnResendCredentials.Visible = false;
            rbSave.Visible = true;
            pnlUserSubjects.Visible = false;
            pnlUserRoles.Visible = false;
            rchkActive.Visible = true;
            rbResetPassword.Visible = false;
            rtPassword.Text = autoGeneratePassword();
            rtUserInfoTab.Text = "New User";
            pnlUser.Visible = true;

            if (newUserExplanation != null)
            {
                newUserExplanation.Style["display"] = "block";
            }

            RadTabStrip1.Visible = true;
            RadMultiPage1.Visible = true;

            string showFormScript = @"openUserModal('New User');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "showUserForm", showFormScript, true);

            string initializeScript = @"
                setTimeout(function() {
                    initializeSubjectsDropdown();
                    updatePasswordFieldVisibility();
                    setTimeout(function() {
                        initializeSubjectsDropdown();
                        updatePasswordFieldVisibility();
                    }, 100);
                }, 300);";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "initSubjectsAfterLoad", initializeScript, true);

        }

        private void HideUserForm()
        {
            pnlUser.Visible = false;
            RadTabStrip1.Visible = false;
            RadMultiPage1.Visible = false;

            string hideFormScript = @"
                document.querySelector('.col-12.col-md-3').classList.remove('user-selected');
            ";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideUserForm", hideFormScript, true);
        }
        private void initializeNewUserSettings()
        {
            ClearInputs();
            sqlRoles.SelectParameters["HideImplementation"].DefaultValue = "true";
            sqlAdditionalRoles.SelectParameters["HideImplementation"].DefaultValue = "true";
            rcbRoles.DataBind();
            rbUpdate.Visible = false;
            btnResendCredentials.Visible = false;
            rbSave.Visible = true;
            pnlUserSubjects.Visible = false;
            pnlUserRoles.Visible = false;
            rchkActive.Visible = true;
            rbResetPassword.Visible = false;
            rtPassword.Text = autoGeneratePassword();
            rtUserInfoTab.Text = "New User";

            string hidePasswordScript = @"
                setTimeout(function() {
                    updatePasswordFieldVisibility();
                }, 100);";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "initPasswordVisibility", hidePasswordScript, true);

        }

        private string autoGeneratePassword()
        {
            PasswordGenerator passwordGenerator = new PasswordGenerator();
            return getUserPassword(passwordGenerator.getNewAutoGeneratedPassword());
        }

        private Control FindControlRecursive(Control rootControl, string controlID)
        {
            if (rootControl.ID == controlID) return rootControl;

            foreach (Control controlToSearch in rootControl.Controls)
            {
                Control controlToReturn = FindControlRecursive(controlToSearch, controlID);
                if (controlToReturn != null) return controlToReturn;
            }
            return null;
        }

        public String SetSelectedIndexChange(string controlID)
        {
            RadComboBox listBox = (RadComboBox)FindControlRecursive(Page, controlID);
            int itemschecked = listBox.CheckedItems.Count;
            String[] DataFieldsArray = new String[itemschecked];
            var collection = listBox.CheckedItems;
            int i = 0;
            foreach (var item in collection)
            {
                String value = item.Value;
                DataFieldsArray[i] = value;
                i++;
            }
            return String.Join(",", DataFieldsArray);
        }

        protected void rcbFilterBySubject_CheckedChanged(object sender, EventArgs e)
        {
            pnlSubjects.Visible = false;
            hvFilterByFacultySubject.Value = "0";
            if (rcbFilterBySubject.Checked == true)
            {
                pnlSubjects.Visible = true;
                hvFilterByFacultySubject.Value = "1";
                hvSelectedSubjects.Value = SetSelectedIndexChange("rcbSubjectsFilter").ToString();
            }
            sqlUsers.DataBind();
            rgUsers.DataBind();
        }

        protected void rcbSubjectsFilter_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            hvSelectedSubjects.Value = SetSelectedIndexChange("rcbSubjectsFilter").ToString();
            sqlUsers.DataBind();
            rgUsers.DataBind();
        }

        private void toggleUserRoles(int userID, bool isFaculty = false)
        {
            pnlUserSubjects.Visible = false;
            pnlUserRoles.Visible = false;
            if (hfUserID.Value != "")
            {
                if (UserHasFacultyRoleAnyType(userID) || isFaculty == true)
                {
                    pnlUserSubjects.Visible = true;
                }
                pnlUserRoles.Visible = true;
            }
        }

        //protected void UserNameFilter_TextChanged(object sender, EventArgs e)
        //{
        //    RadTextBox textBox = (TextBox)sender;
        //    GridItem gridItem = (GridItem)textBox.NamingContainer;

        //    if (string.IsNullOrEmpty(textBox.Text))
        //    {
        //        gridItem.OwnerTableView.GetColumn("UserName").CurrentFilterFunction = GridKnownFunction.NoFilter;
        //        gridItem.OwnerTableView.GetColumn("UserName").CurrentFilterValue = string.Empty;
        //    }
        //    else
        //    {
        //        gridItem.OwnerTableView.GetColumn("UserName").CurrentFilterFunction = GridKnownFunction.Contains;
        //        gridItem.OwnerTableView.GetColumn("UserName").CurrentFilterValue = textBox.Text;
        //    }
        //    gridItem.OwnerTableView.Rebind();
        //}


        private string ConvertCollegeRolesToDisplayText(string collegeRolesValues)
        {
            if (string.IsNullOrEmpty(collegeRolesValues) || collegeRolesValues == "&nbsp;")
                return string.Empty;

            Dictionary<string, string> roleMapping = new Dictionary<string, string>()
    {
        {"AMBASSADOR", "Primary Ambassador"},
        {"INITIATOR", "Lead Initiator"},
        {"FACULTY_MEMBER", "Faculty"},
        {"FACULTY", "Faculty Lead"},
        {"ARTICULATION", "Lead Articulation Officer"},
        {"EVALUATOR", "Lead Evaluator"},
        {"VPAA", "VPAA"},
        {"VPSS", "VPSS"},
        {"SCO", "School Certifying Official"},
        {"VETERAN_COUNSELOR", "Veteran Rep/Counselor"},
        {"CONTACT", "Primary Contact"},
        {"CPL_COUNSELOR_MEMBER", "CPL Counselor"},
        {"CPL_COUNSELOR", "Lead CPL Counselor"},
        {"CPL_COORDINATOR", "CPL Coordinator"},
        {"SENATE", "Academic Senate President"},
        {"COLLEGE_PRESIDENT", "College President"},
        {"CURRICULUM", "Lead Curriculum Specialist"},
        {"REGISTRAR", "Registrar"},
        {"STUDENT_SERVICES", "Lead Student Services Coordinator"},
        {"ASSOCIATE_DEAN", "Associate Dean"},
        {"DEPARTMENT_CHAIR", "Department Chair"}
    };

            string[] roleValues = collegeRolesValues.Split(',');
            List<string> displayTexts = new List<string>();

            foreach (string roleValue in roleValues)
            {
                string trimmedValue = roleValue.Trim();
                if (roleMapping.ContainsKey(trimmedValue))
                {
                    displayTexts.Add(roleMapping[trimmedValue]);
                }
                else
                {
                    displayTexts.Add(trimmedValue); // fallback to original value
                }
            }

            return string.Join(", ", displayTexts);
        }
        protected void rgUsers_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                string collegeRoles = item["CollegeRoles"].Text;

                if (!string.IsNullOrEmpty(collegeRoles) && collegeRoles != "&nbsp;")
                {
                    item["CollegeRoles"].Text = ConvertCollegeRolesToDisplayText(collegeRoles);
                }

                RadDropDownList ddlStatus = (RadDropDownList)item.FindControl("ddlStatus");
                if (ddlStatus != null)
                {
                    int userID = Convert.ToInt32(item["UserID"].Text);
                    bool isActive = GetActive(userID);
                    ddlStatus.SelectedValue = isActive ? "1" : "0";
                }
            }
        }
        protected void rgUsers_PreRender(object sender, EventArgs e)
        {
            if (rgUsers.IsExporting)
            {
                foreach (GridFilteringItem item in rgUsers.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }
            }
        }

        public static bool GetActive(int user_id)
        {
            bool exists = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select Active from tblUsers where UserID = {user_id};";
                    exists = ((bool)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return exists;
        }

        private void SetActiveUser(int user_id, bool active)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                const string statement = "UPDATE [dbo].[tblUsers] SET [Active] = @Active WHERE UserID = @UserID";

                using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
                {
                    cmd.Parameters.AddWithValue("@Active", active);
                    cmd.Parameters.AddWithValue("@UserID", user_id);

                    try
                    {
                        connection.Open();
                        int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());

                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
        }

        protected void rgUsers_PageSizeChanged(object source, GridPageSizeChangedEventArgs e)
        {
            try
            {
                if (e.NewPageSize >= 99999) // "All" option selected (large number)
                {
                    // Get total record count
                    sqlUsers.DataBind();
                    var data = sqlUsers.Select(DataSourceSelectArguments.Empty) as DataView;
                    int totalRecords = data?.Count ?? 100;

                    // Set page size to total records (effectively shows all)
                    rgUsers.PageSize = Math.Max(totalRecords, 100);
                }
                else if (e.NewPageSize > 0)
                {
                    rgUsers.PageSize = e.NewPageSize;
                }
                else
                {
                    rgUsers.PageSize = 10; // fallback
                }

                rgUsers.CurrentPageIndex = 0;
                rgUsers.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Page size change", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rgUsers.PageSize = 10;
                rgUsers.CurrentPageIndex = 0;
                rgUsers.Rebind();
            }
        }



        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                RadDropDownList ddlStatus = (RadDropDownList)sender;
                GridDataItem item = (GridDataItem)ddlStatus.NamingContainer;
                int userID = Convert.ToInt32(item["UserID"].Text);
                bool isActive = ddlStatus.SelectedValue == "1";

                SetActiveUser(userID, isActive);
                RefreshUsersGrid();

                rgUsers.DataBind();

                Logger.LogException(null,
                    $"User status changed to {(isActive ? "Active" : "Inactive")} for UserID: {userID}",
                    "",
                    4,
                    _MenuID,
                    Convert.ToInt32(Session["UserID"]),
                    null);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Update user status dropdown", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }


        public bool GetUserActiveStatus(object userID)
        {
            if (userID != null && int.TryParse(userID.ToString(), out int id))
            {
                return GetActive(id);
            }
            return false;
        }

        private bool UserHasFacultyRoleAnyType(int userID)
        {
            try
            {
                if (GlobalUtil.CheckMultipleRoleIsFaculty(userID) == 1)
                {
                    return true;
                }

                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string query = @"SELECT COUNT(*) FROM ROLES_USER RU 
                           JOIN ROLES R ON RU.RoleID = R.RoleID 
                           WHERE RU.UserID = @UserID 
                           AND R.RoleName = 'Faculty'";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    connection.Open();
                    int facultyRoleCount = (int)cmd.ExecuteScalar();
                    return facultyRoleCount > 0;
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error checking if user has faculty role", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                return false;
            }
        }

        private void SyncPrimaryRoleValidator()
        {
            bool hasUsername = !string.IsNullOrWhiteSpace(rtUserName.Text);
            rfvPrimaryRole.Enabled = hasUsername;
            rfvPrimaryRole.Visible = hasUsername; 
        }


        protected void sqlUserRoles_Inserted(object sender, SqlDataSourceStatusEventArgs e)
        {
            if (e.Exception == null && e.AffectedRows > 0)
            {
                int id = (int)e.Command.Parameters["@InsertedID"].Value;
                rgUserSubjects.DataBind();
            }
        }

        public static string GetRoleName(int role_user_id)
        {
            string result = string.Empty;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT r.RoleName FROM ROLES_USER ru JOIN ROLES R ON ru.RoleID = R.RoleID WHERE RoleUserID = {role_user_id};";
                    result = ((string)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        protected void rgUserRoles_ItemInserted(object sender, GridInsertedEventArgs e)
        {
            try { 
                if (e.Exception == null)
                {
                    rgUserSubjects.Rebind();
                    bool isFaculty = rcbRoles.Text.Trim() == "Faculty" ? true : false;
                    toggleUserRoles(Convert.ToInt32(hfUserID.Value), isFaculty);
                    RefreshUsersGrid();

                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Add new Adicional Role button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void rgUserRoles_ItemDeleted(object sender, GridDeletedEventArgs e)
        {
            try { 
                if (e.Exception == null)
                {
                    bool isFaculty = rcbRoles.Text.Trim() == "Faculty" ? true : false;
                    DeleteFacultySubjectsForNotFaculties(Convert.ToInt32(hfUserID.Value),isFaculty);
                    rgUserSubjects.Rebind();
                    toggleUserRoles(Convert.ToInt32(hfUserID.Value), isFaculty);
                    RefreshUsersGrid();
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Delete new Adicional Role button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void rgUserSubjects_ItemDeleted(object sender, GridDeletedEventArgs e)
        {
            if (e.Exception == null)
            {
                RefreshUsersGrid();
            }
        }

        protected void rgUserSubjects_ItemInserted(object sender, GridInsertedEventArgs e)
        {
            if (e.Exception == null)
            {
                RefreshUsersGrid();
            }
        }

        protected void rgUserSubjects_PreRender(object sender, EventArgs e)
        {
            try
            {
                // Only setup batch editing controls if we have a valid user ID
                if (string.IsNullOrEmpty(hfUserID.Value) || hfUserID.Value == "0")
                {
                    return;
                }

                GridTableView masterTable = (sender as RadGrid).MasterTableView;
                GridTemplateColumnEditor categoryEditor = masterTable.GetBatchColumnEditor("SubjectID") as GridTemplateColumnEditor;

                if (categoryEditor != null && categoryEditor.ContainerControl != null)
                {
                    RadDropDownList ddlCategory = categoryEditor.ContainerControl.FindControl("SubjectIDDropDown") as RadDropDownList;

                    if (ddlCategory != null)
                    {
                        ddlCategory.DataSourceID = sqlSubjects.ID;
                        ddlCategory.DataTextField = "subject";
                        ddlCategory.DataValueField = "subject_id";
                        ddlCategory.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error in rgUserSubjects_PreRender", ex.Message, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void DeleteFacultySubjectsForNotFaculties(int userID, bool isFaculty)
        {
         
            if (GlobalUtil.CheckMultipleRoleIsFaculty(userID) == 0 && isFaculty == false)
            {
                Controllers.User.DeleteFacultySubjects(userID);
            }
          
        }
    }
}