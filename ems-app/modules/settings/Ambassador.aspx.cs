using ems_app.Common.infrastructure;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using static ems_app.modules.settings.Ambassador;

namespace ems_app.modules.settings
{
    public partial class Ambassador : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        private bool _readOnly = false;
        static int _MenuID = 63;
        private const string AddNewSubjectValue = "__ADD_NEW_SUBJECT__";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["RoleName"].ToString() != "Ambassador")
                {
                    // Check if user is SuperUser to bypass readonly restriction
                    if (Session["SuperUser"] == null || Session["SuperUser"].ToString() != "True")
                    {
                        _readOnly = true;
                    }
                }

                if (!IsPostBack)
                {
                    hfDomain.Value = GlobalUtil.GetDatabaseSetting("SiteName");
                    //hfDomain.Value = "http://localhost:49573";
                    rpbPrograms.CollapseAllItems();
                    rpbSLOs.CollapseAllItems();
                    rpbCrossListed.CollapseAllItems();
                    //GetContactLog();

                    rsTooltips.Checked = bool.Parse(Session["OnBoarding"].ToString());

                    ViewState["ContactInfoSaved"] = false;

                    InitializeCollegeLevelCheckboxes();
                    InitializeChkEmailNotifTrigger();
                    toggleSharedCurriculum(chkSharedCurriculum.Checked);
                    ducCourses.SampleFilePath = "~/Common/sampleFiles/CoursesSample.csv?v=3";
                    ducSLOs.SampleFilePath = "~/Common/sampleFiles/StudentLearningOutcomesSample.csv?v=0";
                    ducSLOs.EditChoiceVisible = false;
                    ducSLOs.DeleteAndReplaceWarning = true;
                    ducCrossListed.SampleFilePath = "~/Common/sampleFiles/CrossListedFamiliesSample.csv?v=0";
                    ducCrossListed.EditChoiceVisible = false;
                    ducCrossListed.DeleteAndReplaceWarning = true;
                    ducExistingArticulations.SampleFilePath = "~/Common/sampleFiles/ExistingArticulationsSample.csv?v=1";
                    ducExistingArticulations.EditChoiceVisible = false;
                    ducPrograms.SampleFilePath = "~/Common/sampleFiles/ProgramsSample.csv?v=0";

                    if (_readOnly)
                    {
                        MakeFormReadOnly();
                    }

                    //get COCI LastUpdatedOn dates for College Data tab
                    DataTable dt = GlobalUtil.GetCOCILastUpdatedOn(System.Convert.ToInt32(Session["CollegeID"]));
                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];
                        if (dr["CatalogDescription_LastUpdatedOn"].ToString() != "1/1/1900 12:00:00 AM")
                            lblCatalogDescription_LastUpdatedOn.Text = "Last Updated: " + System.Convert.ToDateTime(dr["CatalogDescription_LastUpdatedOn"].ToString()).ToString("MM/dd/yyyy");
                        if (dr["StudentLearningOutcome_LastUpdatedOn"].ToString() != "1/1/1900 12:00:00 AM")
                            lblStudentLearningOutcome_LastUpdatedOn.Text = "Last Updated: " + System.Convert.ToDateTime(dr["StudentLearningOutcome_LastUpdatedOn"].ToString()).ToString("MM/dd/yyyy");
                        if (dr["ProgramDescription_LastUpdatedOn"].ToString() != "1/1/1900 12:00:00 AM")
                            lblProgramDescription_LastUpdatedOn.Text = "Last Updated: " + System.Convert.ToDateTime(dr["ProgramDescription_LastUpdatedOn"].ToString()).ToString("MM/dd/yyyy");
                        // label below is hidden - SHOW LABEL WHEN PLO RECORDS ARE FIXED -
                        if (dr["ProgramLearningOutcome_LastUpdatedOn"].ToString() != "1/1/1900 12:00:00 AM")
                            lblProgramLearningOutcome_LastUpdatedOn.Text = "Last Updated: " + System.Convert.ToDateTime(dr["ProgramLearningOutcome_LastUpdatedOn"].ToString()).ToString("MM/dd/yyyy");
                    }
                    RadGrid2.Rebind();
                    CollegeCPLSettings.CollegeID = System.Convert.ToInt32(Session["CollegeID"]);

                    if (Session["SuperUser"] != null && Session["SuperUser"].ToString() == "True")
                    {
                        rbProcessMajorityRulesAndNotify.Visible = true;
                    }

                    if (Session["activeStepIndexValue"] != null)
                    {
                        int activeStepIndex = Int32.Parse(Session["activeStepIndexValue"].ToString());
                        RadWizard1.ActiveStepIndex = activeStepIndex;
                    }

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
                Logger.LogException_Page(ex, "loading Ambassador Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        //private void GetContactLog()
        //{
        //    try
        //    {
        //        DataTable dtAdditionalInformation = GlobalUtil.GetAdditionalInformation(Session["College"].ToString());
        //        if (dtAdditionalInformation != null)
        //        {
        //            if (dtAdditionalInformation.Rows.Count > 0)
        //            {
        //                foreach (DataRow row in dtAdditionalInformation.Rows)
        //                {
        //                    rtbPrimaryContact.Text = row["PRIMARY_CONTACT"].ToString();
        //                    rtbPrimaryContactEmail.Text = row["PRIMARY_CONTACT_EMAIL"].ToString();
        //                    rtbCPLCouncelorContact.Text = row["CPL_COUNCELOR_CONTACT"].ToString();
        //                    rtbCPLCouncelorContactEmail.Text = row["CPL_COUNCELOR_CONTACT_EMAIL"].ToString();
        //                    rtbCPLCoordinator.Text = row["CPL_COORDINATOR"].ToString();
        //                    rtbCPLCoordinatorEmail.Text = row["CPL_COORDINATOR_EMAIL"].ToString();
        //                    rtbLeadInitiator.Text = row["LEAD_INITIATOR"].ToString();
        //                    rtbLeadInitiatorEmail.Text = row["LEAD_INITIATOR_EMAIL"].ToString();
        //                    rtbArticulationOfficer.Text = row["ARTICULATION_OFFICER"].ToString();
        //                    rtbArticulationOfficerEmail.Text = row["ARTICULATION_OFFICER_EMAIL"].ToString();
        //                    rtbAcademicSenatePresident.Text = row["ACADEMIC_SENATE_PRESIDENT"].ToString();
        //                    rtbAcademicSenatePresidentEmail.Text = row["ACADEMIC_SENATE_PRESIDENT_EMAIL"].ToString();
        //                    rtbFacultyLead.Text = row["FACULTY_LEAD"].ToString();
        //                    rtbFacultyLeadEmail.Text = row["FACULTY_LEAD_EMAIL"].ToString();
        //                    rtbSchoolCertifyngOfficial.Text = row["SCHOOL_CERTIFYING_OFFICIAL"].ToString();
        //                    rtbVeteranSchgoolCertifying.Text = row["VETERAN_SCHOOL_CERTIFYING_OFFICIAL_EMAIL"].ToString();
        //                    rtbVRCOfficial.Text = row["VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION"].ToString();
        //                    rtbVRCOfficialEmail.Text = row["VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION_EMAIL"].ToString();
        //                    rtbVPAA.Text = row["VPAA"].ToString();
        //                    rtbVPAAEmail.Text = row["VPAA_EMAIL"].ToString();
        //                    rtbLeadManager.Text = row["LEAD_MANAGER"].ToString();
        //                    rtbLeadManagerEmail.Text = row["LEAD_MANAGER_EMAIL"].ToString();
        //                    rtbCEO.Text = row["CEO"].ToString();
        //                    rtbCEOEmail.Text = row["CEO_EMAIL"].ToString();
        //                    rtbITContact.Text = row["IT_CONTACT"].ToString();
        //                    rtbITContactEmail.Text = row["IT_CONTACT_EMAIL"].ToString();
        //                    rtbStatus.Text = row["STATUS"].ToString();
        //                    rtbVeterans.Text = row["VETERANS"].ToString();
        //                    rtbVPSS.Text = row["VPSS"].ToString();
        //                    rtbVPSSEmail.Text = row["VPSS_EMAIL"].ToString();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogException_Page(ex, "Getting Contag Log Data", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
        //    }
        //}

        public void clearFields()
        {

        }

        public DataTable GetAmbassadorSetup(int college_id)
        {
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand("GetAmbassadorSetup", conn);
                cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = college_id;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }
            return myDataTable;
        }

        protected void RadGrid2_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            string selectQuery = @"SELECT concat(s.subject, ' ',c.course_number,' ',course_title) as 'course_area', concat(u2.FirstName, ' ', u2.LastName, ' (', (SELECT STRING_AGG(r.rolename, ', ') AS Rolename FROM roles r WHERE r.RoleID IN (SELECT RoleID FROM ROLES_USER WHERE UserID = u2.UserID)), ')') as 'ToUser', cp.Criteria, m.MessageID, u1.collegeID as FromUserCollegeID, u2.collegeID, u1.UserName as 'From_User', u2.UserName as 'To_User', m.ActionTaken, m.Body, m.Email, m.IsSent, m.Received FROM [Messages] m JOIN TBLUSERS u1 ON m.FromUserID = u1.UserID JOIN TBLUSERS u2 ON m.ToUserID = u2.UserID JOIN CriteriaPackage cp ON m.CriteriaPackageId = cp.id JOIN Course_IssuedForm c ON cp.outline_id = c.outline_id JOIN tblSubjects s ON c.subject_id = s.subject_id WHERE u2.collegeid = " + Session["CollegeID"].ToString() + " AND m.IsRead = 0 AND m.Deleted = 0 AND u2.AutomaticNotify = 1 AND CAST(m.Received AS date) >= CAST(dbo.ReturnPSTDate(GETDATE() - 30) AS date) ORDER BY m.MessageID DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    RadGrid2.DataSource = dataTable;
                }
            }
        }
        //protected void RadGrid2_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        //{
        //    string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
        //    string val_domain = GlobalUtil.GetDatabaseSetting("SiteName");

        //    if (Session["CollegeID"] != null && int.TryParse(Session["CollegeID"].ToString(), out int collegeID))
        //    {
        //        using (SqlConnection conn = new SqlConnection(connectionString))
        //        {
        //            using (SqlCommand cmd = new SqlCommand("Resend_Notification_Email", conn))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;

        //                cmd.Parameters.AddWithValue("CollegeID", collegeID);
        //                cmd.Parameters.AddWithValue("Domain", val_domain);

        //                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
        //                {
        //                    DataTable dataTable = new DataTable();
        //                    adapter.Fill(dataTable);

        //                    RadGrid2.DataSource = dataTable;
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        RadGrid2.DataSource = null;
        //    }
        //}
        //protected void RadGrid2_Init(object sender, System.EventArgs e)
        //{
        //    GridFilterMenu menu = RadGrid2.FilterMenu;
        //    int i = 0;
        //    while (i < menu.Items.Count)
        //    {
        //        if (menu.Items[i].Text == "NoFilter" || menu.Items[i].Text == "Contains" || menu.Items[i].Text == "EqualTo" || menu.Items[i].Text == "GreaterThan" || menu.Items[i].Text == "LessThan")
        //        {
        //            i++;
        //        }
        //        else
        //        {
        //            menu.Items.RemoveAt(i);
        //        }
        //    }
        //}
        protected void RadGrid2_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridFilterMenu menu = RadGrid2.FilterMenu;
                int i = 0;
                while (i < menu.Items.Count)
                {
                    if (menu.Items[i].Text == "NoFilter" || menu.Items[i].Text == "Contains" || menu.Items[i].Text == "EqualTo" || menu.Items[i].Text == "GreaterThan" || menu.Items[i].Text == "LessThan")
                    {
                        i++;
                    }
                    else
                    {
                        menu.Items.RemoveAt(i);
                    }
                }
                GridDataItem item = e.Item as GridDataItem;
                if (item.DataItem != null)
                {
                    string isSentValue = ((DataRowView)item.DataItem)["IsSent"].ToString();
                    //string dateReceived = ((DataRowView)item.DataItem)["Received"].ToString();
                    string dateReceived = Convert.ToDateTime(((DataRowView)item.DataItem)["Received"]).ToString("MM/dd/yyyy");
                    string dateEmailSentAt = DBNull.Value.Equals(((DataRowView)item.DataItem)["EmailSentAt"]) ? null : Convert.ToDateTime(((DataRowView)item.DataItem)["EmailSentAt"]).ToString("MM/dd/yyyy h:mm tt");
                    Image imgStatus = (Image)item.FindControl("imgStatus");
                    if (imgStatus != null) {
                        if (isSentValue == "True")
                        {
                            //item.BackColor = System.Drawing.Color.LightGreen;
                            imgStatus.ImageUrl = "~/Common/images/green_envelope.png";
                            imgStatus.AlternateText = "Sent";
                            imgStatus.ToolTip = "Successfully sent on " + (dateEmailSentAt == null? dateReceived : dateEmailSentAt);
                        }
                        else if (isSentValue == "False")
                        {
                            //item.BackColor = System.Drawing.Color.IndianRed;
                            imgStatus.ImageUrl = "~/Common/images/red_envelope.png";
                            imgStatus.AlternateText = "Not Sent";
                            imgStatus.ToolTip = "Failed to send on "+ dateReceived + ". Please resend email";
                        }
                    }
                    string v_MeesageID = ((DataRowView)item.DataItem)["MessageID"].ToString();
                    string v_FromUserCollegeID = ((DataRowView)item.DataItem)["FromUserCollegeID"].ToString();
                    HyperLink linkViewDetails = (HyperLink)item.FindControl("linkViewDetails");
                    linkViewDetails.NavigateUrl = $"{((DataRowView)item.DataItem)["url"].ToString()}&ReadOnly=true";
                    string tookAction = String.IsNullOrWhiteSpace(((DataRowView)item.DataItem)["TookAction"].ToString()) ? "" : ((DataRowView)item.DataItem)["TookAction"].ToString();
                    linkViewDetails.ToolTip = tookAction == "False" ? "Action pending email" : "Action was taken email";
                }
            }
        }

        private string getViewDetailURL(int messageID, int collegeID)
        {
            string viewDetailUrl = string.Empty;
            //string val_domain = GlobalUtil.GetDatabaseSetting("SiteName");
            string val_domain = "http://localhost:49573";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("Resend_Notification_Email", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("CollegeID", collegeID);
                    command.Parameters.AddWithValue("Domain", val_domain);
                    command.Parameters.AddWithValue("MessageIDToFind", messageID);
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            viewDetailUrl = (string)reader["txtHtml_bodyTable"];
                        }
                    }
                }
                finally
                {
                    connection.Close();
                }
            }

            string extractedUrl = "";
            String extractedLink = "";
            string strViewDetalias = viewDetailUrl;
            string pattern = @"<a\s+href='([^']*)'.*?>.*?<\/a>";
            Match match = Regex.Match(strViewDetalias, pattern);

            if (match.Success)
            {
                extractedLink = match.Value;
                string pattern2 = @"<a\s+href='([^']*)'";
                Match match2 = Regex.Match(extractedLink, pattern2);
                if (match2.Success)
                {
                    extractedUrl = match.Groups[1].Value;
                }
            }
            return extractedUrl;
        }
        protected void cbBypass_OnCheckChanged(object sender, EventArgs e)
        {
            try
            {
                // Check if user has permission to edit (Ambassador role or SuperUser)
                bool canEdit = Session["RoleName"].ToString() == "Ambassador" ||
                              (Session["SuperUser"] != null && Session["SuperUser"].ToString() == "True");

                if (!canEdit)
                {
                    return; // Exit if user doesn't have permission
                }

                var bypassCheckbox = (System.Web.UI.WebControls.CheckBox)sender;
                // Find the parent GridDataItem
                GridDataItem bypassCheckboxContainer = (GridDataItem)bypassCheckbox.NamingContainer;
                // Retrieve the specific approval stage
                int approvalStage = bypassCheckboxContainer.ItemIndex + 1;
                // get bypass stage checked status for the specific approval stage
                bool isChecked = (bool)bypassCheckbox.Checked;
                // update approval stage's bypass stage
                string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateAmbassadorBypassStage", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        // Add parameters to the command
                        cmd.Parameters.AddWithValue("@BypassStage", isChecked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@ApprovalStage", approvalStage);
                        cmd.Parameters.AddWithValue("@CollegeID", (int)Session["CollegeID"]);

                        try
                        {
                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                rgWorkflow.Rebind();

                string bypassStageName;
                switch (approvalStage)
                {
                    case 1:
                        bypassStageName = "Initiator";
                        break;
                    case 2:
                        bypassStageName = "Faculty";
                        break;
                    case 3:
                        bypassStageName = "Articulation Officer";
                        break;
                    default:
                        bypassStageName = "Unknown";
                        break;
                }

                Logger.LogException(null,
                          "Bypass Modified",
                          bypassStageName + (isChecked ? " bypass turned on" : " bypass turned off"),
                          4,
                          _MenuID,
                          Int32.Parse(Session["UserID"].ToString()),
                          null);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Bypass Modify check button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        //protected void rtChangeManager_Changed(object sender, EventArgs e)
        //{
        //    try { 
        //        // Check if user has permission to edit (Ambassador role or SuperUser)
        //        bool canEdit = Session["RoleName"].ToString() == "Ambassador" || 
        //                      (Session["SuperUser"] != null && Session["SuperUser"].ToString() == "True");
                
        //        if (!canEdit)
        //        {
        //            return; // Exit if user doesn't have permission
        //        }
                
        //        if (sender is RadTextBox)
        //        {
        //            RadTextBox tb = (RadTextBox)sender;
        //            var tableField = getFieldNameByTextBoxID(tb.ID);
        //            var newTexttoChange = tb.Text;
        //            try
        //            {
        //                UpdateAdditionalInformationByField(tableField, newTexttoChange);
        //                ViewState["ContactInfoSaved"] = true;
        //            }
        //                catch (Exception ex)
        //            {
        //                HandleException(ex);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogException_Page(ex, "Changing Iniciator text box", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
        //    }
        //}
        //private bool ValidateEmail()
        //{
        //    string email = rtbLeadManagerEmail.Text;
        //    string pattern = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
        //    bool isValid = Regex.IsMatch(email, pattern);

        //    if (!isValid)
        //    {
        //        rtbLeadManagerEmail.BackColor = System.Drawing.Color.Red;
        //        lblEmailError.Text = "Please enter a valid email address.";
        //        lblEmailError.Visible = true;
        //    }
        //    else
        //    {
        //        rtbLeadManagerEmail.BackColor = System.Drawing.Color.White;
        //        lblEmailError.Visible = false;
        //    }
        //    return isValid;
        //}

        //private string getFieldNameByTextBoxID(string ID)
        //{
        //    switch (ID)
        //    {
        //        case "rtbLeadManager":
        //            return "LEAD_MANAGER";
        //            break;
        //        case "rtbLeadManagerEmail":
        //            return "LEAD_MANAGER_EMAIL";
        //            break;
        //        case "rtbLeadInitiator":
        //            return "LEAD_INITIATOR";
        //            break;
        //        case "rtbLeadInitiatorEmail":
        //            return "LEAD_INITIATOR_EMAIL";
        //            break;
        //        case "rtbFacultyLead":
        //            return "FACULTY_LEAD";
        //            break;
        //        case "rtbFacultyLeadEmail":
        //            return "FACULTY_LEAD_EMAIL";
        //            break;
        //        case "rtbArticulationOfficer":
        //            return "ARTICULATION_OFFICER";
        //            break;
        //        case "rtbArticulationOfficerEmail":
        //            return "ARTICULATION_OFFICER_EMAIL";
        //            break;
        //        case "rtbVPAA":
        //            return "VPAA";
        //            break;
        //        case "rtbVPAAEmail":
        //            return "VPAA_EMAIL";
        //            break;
        //        case "rtbSchoolCertifyngOfficial":
        //            return "SCHOOL_CERTIFYING_OFFICIAL";
        //            break;
        //        case "rtbVeteranSchgoolCertifying":
        //            return "VETERAN_SCHOOL_CERTIFYING_OFFICIAL_EMAIL";
        //            break;
        //        case "rtbVRCOfficial":
        //            return "VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION";
        //            break;
        //        case "rtbVRCOfficialEmail":
        //            return "VRC_OFFICIAL_FROM_MAP_COHOERT_APPLICATION_EMAIL";
        //            break;
        //        case "rtbPrimaryContact":
        //            return "PRIMARY_CONTACT";
        //            break;
        //        case "rtbPrimaryContactEmail":
        //            return "PRIMARY_CONTACT_EMAIL";
        //            break;

        //        case "rtbCPLCouncelorContact":
        //            return "CPL_COUNCELOR_CONTACT";
        //            break;
        //        case "rtbCPLCouncelorContactEmail":
        //            return "CPL_COUNCELOR_CONTACT_EMAIL";
        //            break;
        //        case "rtbCPLCoordinator":
        //            return "CPL_COORDINATOR";
        //            break;
        //        case "rtbCPLCoordinatorEmail":
        //            return "CPL_COORDINATOR_EMAIL";
        //            break;
        //        case "rtbAcademicSenatePresident":
        //            return "ACADEMIC_SENATE_PRESIDENT";
        //            break;
        //        case "rtbAcademicSenatePresidentEmail":
        //            return "ACADEMIC_SENATE_PRESIDENT_EMAIL";
        //            break;
        //        case "rtbCEO":
        //            return "CEO";
        //            break;
        //        case "rtbCEOEmail":
        //            return "CEO_EMAIL";
        //            break;
        //        case "rtbITContact":
        //            return "IT_CONTACT";
        //            break;
        //        case "rtbITContactEmail":
        //            return "IT_CONTACT_EMAIL";
        //            break;
        //        case "rtbVPSS":
        //            return "VPSS";
        //            break;
        //        case "rtbVPSSEmail":
        //            return "VPSS_EMAIL";
        //            break;
        //        default:
        //            return "";
        //            break;
        //    }
        //}

        //public void UpdateAdditionalInformationByField(string tableField, string valueToChange)
        //{
        //    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
        //    conn.Open();
        //    SqlCommand cmd = new SqlCommand("UpdateMAPCohortByField", conn);
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("CollegeName", Session["College"].ToString());
        //    cmd.Parameters.AddWithValue("TableField", tableField);
        //    cmd.Parameters.AddWithValue("NewTexttoChange", valueToChange);
        //    cmd.ExecuteReader();
        //    conn.Close();
        //}

        //public void UpdateAdditionalInformation()
        //{
        //    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
        //    conn.Open();
        //    SqlCommand cmd = new SqlCommand("UpdateMAPCohort", conn);
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("CollegeName", Session["College"].ToString());
        //    cmd.Parameters.AddWithValue("PrimaryContact", rtbPrimaryContact.Text);
        //    cmd.Parameters.AddWithValue("PrimaryContactEmail", rtbPrimaryContactEmail.Text);
        //    cmd.Parameters.AddWithValue("CPLCounselorContact", rtbCPLCouncelorContact.Text);
        //    cmd.Parameters.AddWithValue("CPLCounselorContactEmail", rtbCPLCouncelorContactEmail.Text);
        //    cmd.Parameters.AddWithValue("CPLCoordinator", rtbCPLCoordinator.Text);
        //    cmd.Parameters.AddWithValue("CPLCoordinatorEmail", rtbCPLCoordinatorEmail.Text);
        //    cmd.Parameters.AddWithValue("LeadInitiator", rtbLeadInitiator.Text);
        //    cmd.Parameters.AddWithValue("LeadInitiatorEmail", rtbLeadInitiatorEmail.Text);
        //    cmd.Parameters.AddWithValue("ArticulationOfficer", rtbArticulationOfficer.Text);
        //    cmd.Parameters.AddWithValue("ArticulationOfficerEmail", rtbArticulationOfficerEmail.Text);
        //    cmd.Parameters.AddWithValue("AcademicSenatePresident", rtbAcademicSenatePresident.Text);
        //    cmd.Parameters.AddWithValue("AcademicSenatePresidentEmail", rtbAcademicSenatePresidentEmail.Text);
        //    cmd.Parameters.AddWithValue("FacultyLead", rtbFacultyLead.Text);
        //    cmd.Parameters.AddWithValue("FacultyLeadEmail", rtbFacultyLeadEmail.Text);
        //    cmd.Parameters.AddWithValue("SchoolCertifyingOfficial", rtbSchoolCertifyngOfficial.Text);
        //    cmd.Parameters.AddWithValue("VeteranSchoolCertifyingOfficialEmail", rtbVeteranSchgoolCertifying.Text);
        //    cmd.Parameters.AddWithValue("VRCOfficialFromMAPCohortApplication", rtbVRCOfficial.Text);
        //    cmd.Parameters.AddWithValue("VRCOfficialFromMAPCohortApplicationEmail", rtbVRCOfficialEmail.Text);
        //    cmd.Parameters.AddWithValue("VPAA", rtbVPAA.Text);
        //    cmd.Parameters.AddWithValue("VPAAEmail", rtbVPAAEmail.Text);
        //    cmd.Parameters.AddWithValue("LeadManager", rtbLeadManager.Text);
        //    cmd.Parameters.AddWithValue("LeadManagerEmail", rtbLeadManagerEmail.Text);
        //    cmd.Parameters.AddWithValue("CEO", rtbCEO.Text);
        //    cmd.Parameters.AddWithValue("CEOEmail", rtbCEOEmail.Text);
        //    cmd.Parameters.AddWithValue("ITContact", rtbITContact.Text);
        //    cmd.Parameters.AddWithValue("ITContactEmail", rtbITContactEmail.Text);
        //    cmd.Parameters.AddWithValue("Status", rtbStatus.Text);
        //    cmd.Parameters.AddWithValue("IEDRC", "");
        //    cmd.Parameters.AddWithValue("Veterans", rtbVeterans.Text);
        //    cmd.Parameters.AddWithValue("VPSS", rtbVPSS.Text);
        //    cmd.Parameters.AddWithValue("VPSSEmail", rtbVPSSEmail.Text);
        //    cmd.ExecuteReader();
        //    conn.Close();
        //}

        //protected void RadWizard1_ActiveStepChanged(object sender, EventArgs e)
        //{
        //    int activeStepIndex = (sender as RadWizard).ActiveStep.Index;

        //    Session["activeStepIndexValue"] = activeStepIndex;
        //    //if (!ValidateEmail())
        //    //{
        //    //    RadWizard1.ActiveStepIndex = 0;
        //    //    return;
        //    //}
        //    if (activeStepIndex == 0)
        //    {
        //        ViewState["ContactInfoSaved"] = false;
        //        GetContactLog();
        //    }
        //    else if (!(bool)ViewState["ContactInfoSaved"])
        //    {
        //        try
        //        {
        //            UpdateAdditionalInformation();
        //            ViewState["ContactInfoSaved"] = true;
        //        }
        //        catch (Exception ex)
        //        {
        //                HandleException(ex);
        //        }
        //    }
        //    if (activeStepIndex == 3)
        //    {
        //        CollegeCPLSettings.DataBind();
        //    }
        //    if (activeStepIndex == 4)
        //    {
        //        Response.Redirect(Request.RawUrl);
        //    }
        //    ConfigureSelfGuidedTrainingToolForStep(activeStepIndex);
        //}


        //protected void ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).NamingContainer as GridItem).Selected = (sender as CheckBox).Checked;
        //    bool checkHeader = true;
        //    foreach (GridDataItem dataItem in RadGrid2.MasterTableView.Items)
        //    {
        //        if (!(dataItem.FindControl("chkSelect") as CheckBox).Checked)
        //        {
        //            checkHeader = false;
        //            break;
        //        }
        //    }
        //    GridHeaderItem headerItem = RadGrid2.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
        //    (headerItem.FindControl("headerChkbox") as CheckBox).Checked = checkHeader;
        //}

        //protected void ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).NamingContainer as GridItem).Selected = (sender as CheckBox).Checked;
        //    bool checkHeader = true;
        //    foreach (GridDataItem dataItem in RadGrid2.MasterTableView.Items)
        //    {
        //        if (!(dataItem.FindControl("chkSelect") as CheckBox).Checked)
        //        {
        //            checkHeader = false;
        //            break;
        //        }
        //    }
        //    GridHeaderItem headerItem = RadGrid2.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
        //    (headerItem.FindControl("headerChkbox") as CheckBox).Checked = checkHeader;
        //}

        //protected void ToggleSelectedState(object sender, EventArgs e)
        //{
        //    CheckBox headerCheckBox = (sender as CheckBox);
        //    foreach (GridDataItem dataItem in RadGrid2.MasterTableView.Items)
        //    {
        //        (dataItem.FindControl("chkSelect") as CheckBox).Checked = headerCheckBox.Checked;
        //        dataItem.Selected = headerCheckBox.Checked;
        //    }
        //}
        protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkSelectAll = (CheckBox)sender;

            foreach (GridDataItem item in RadGrid2.Items)
            {
                CheckBox chkSelect = (CheckBox)item.FindControl("chkSelect");
                if (chkSelect != null)
                {
                    chkSelect.Checked = chkSelectAll.Checked;
                }
            }
        }

        protected void rbBack_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }

        public void ShowNotification(string _title, string _msg)
        {
            RadNotification1.Title = _title;
            RadNotification1.Text = _msg;
            RadNotification1.Show();
        }

        //Added by Pedro B. 04/13/2023
        //Modified by Pedro B. /20/2023
        protected async void rbSend_Noti_Click(object sender, EventArgs e)
        {
            try
            {
                List<int> selectedMessageIDs = new List<int>();

                foreach (GridDataItem dataItem in RadGrid2.MasterTableView.Items)
                {
                    CheckBox chkSelect = (CheckBox)dataItem.FindControl("chkSelect");
                    if (chkSelect != null && chkSelect.Checked)
                    {
                        //int messageID = System.Convert.ToInt32(dataItem["MessageID"].Text);
                        int messageID = Convert.ToInt32(dataItem.GetDataKeyValue("MessageID"));
                        selectedMessageIDs.Add(messageID);
                    }
                }
                await ProcessSelectedMessages(selectedMessageIDs);

                RadGrid2.Rebind();

                //int emails = EmailProgram.Send_Email_Notif((int)Session["CollegeId"]);

                //if (emails != -1)
                //{
                //    if (emails > 0)
                //    {
                //        ShowNotification("Success message!", "Your email message was sent successfully.");
                //    }
                //    else
                //    {
                //        ShowNotification("Info message!", "You don't have any pending messages to send.");
                //    }
                //}
                //else
                //{
                //    ShowNotification("Error message!", "It was not possible to send the email message. Please contact the system administrator.");
                //}
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Resend Email Notification Button", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private async Task ProcessSelectedMessages(List<int> messageIDs)
        {
            int emails = 0;
            int emailsSentCount = 0;
            foreach (int id in messageIDs)
            {
                emails = await EmailProgram.Resend_Email_Notif(true, (int)Session["CollegeId"], id);
                if (emails > 0)
                {
                    emailsSentCount++;
                }
            }

            string notificationType = emailsSentCount == messageIDs.Count ? "Success message!"
                    : emails == 0 ? "Info message!"
                    : "Error message!";

            string notificationMessage = emails > 0 ? "Your email messages were sent successfully."
                                    : emails == 0 ? "You don't have any pending messages to send."
                                    : "It was not possible to send the email message. Please contact the system administrator.";
            if (messageIDs.Count == 0)
            {
                notificationType = "Info message!";
                notificationMessage = "You have not selected any messages from the list";
            }
            ShowNotification(notificationType, notificationMessage);
        }
        protected void rgPrograms_BatchEditCommand(object sender, GridBatchEditingEventArgs e)
        {
            try
            {
                foreach (GridBatchEditingCommand command in e.Commands)
                {
                    if ((command.Type == GridBatchEditingCommandType.Update))
                    {
                        Hashtable newValues = command.NewValues;
                        Hashtable oldValues = command.OldValues;
                        int issuedFormId = (int)newValues["issuedformid"];
                        string programDescription = newValues["ProgramDescription"]?.ToString() ?? string.Empty;
                        string socCode = newValues["SocCode"]?.ToString() ?? string.Empty;

                        try
                        {
                            UpdateProgram(issuedFormId, programDescription, (int)Session["UserID"], socCode);
                        }
                        catch (Exception ex)
                        {
                            HandleException(ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Updating Program in Program Grid", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        public void UpdateCourse(int outlineID, string catalogDescription, int userID)
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("UpdateAmbassadorCourses", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("outline_id", outlineID);
            cmd.Parameters.AddWithValue("CatalogDescription", catalogDescription);
            cmd.Parameters.AddWithValue("UserID", userID);
            cmd.ExecuteReader();
            conn.Close();
        }

        public void UpdateProgram(int issuedFormId, string programDescription, int userID, string socCode)
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("UpdateAmbassadorProgram", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("issuedformid", issuedFormId);
            cmd.Parameters.AddWithValue("ProgramDescription", programDescription);
            cmd.Parameters.AddWithValue("UserID", userID);
            cmd.Parameters.AddWithValue("SocCode", socCode);
            cmd.ExecuteReader();
            conn.Close();
        }

        protected void ducCourses_FileUploaded(object sender, EventArgs e)
        {
            try
            {
                var file = ((FileUploadedEventArgs)e).File;
                string csvPath = Server.MapPath("~/UploadedFiles/") + file.GetNameWithoutExtension() + "_" + Guid.NewGuid().ToString("N") + file.GetExtension();
                file.SaveAs(csvPath);

                Dictionary<string, int> columns = new Dictionary<string, int>();
                columns.Add("Course", 0);
                columns.Add("Course Description", 1);

                var notMatched = new StringBuilder();

                using (TextFieldParser parser = new TextFieldParser(csvPath))
                {
                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    int i = 1;
                    while (!parser.EndOfData)
                    {
                        string[] cells = parser.ReadFields();
                        // validate header row
                        if (i == 1)
                        {
                            if (!ValidateHeaders(cells, columns.Keys.ToArray()))
                            {
                                ducCourses.ErrorMessage = "The file provided does not match the sample file format, please check the format and try again.";
                                return;
                            }
                            i++;
                            continue;
                        }
                        var course = cells[columns["Course"]];
                        var outlineId = GetCourseOutlineId(course);
                        if (outlineId == 0)
                        {
                            notMatched.AppendLine(course);
                        }
                        else
                        {
                            var description = cells[columns["Course Description"]];
                            UpdateCourse(outlineId, description, (int)Session["UserID"]);
                        }
                        i++;
                    }
                }

                if (notMatched.Length > 0)
                {
                    ducCourses.WarningMessage = "No updates were performed for the following courses because they were not found in MAP: " + notMatched.ToString();
                }

                ucCourseEdit.Rebind();
                ducCourses.SuccessMessage = "Your upload has completed.  You may view the updated data on the left.";
                File.Delete(csvPath);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Course File Upload in College Data", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                ducCourses.ErrorMessage = "The following error occurred: " + ex.Message;
            }
        }

        protected void ducSLOs_FileUploaded(object sender, EventArgs e)
        {
            try
            {
                var file = ((FileUploadedEventArgs)e).File;
                string csvPath = Server.MapPath("~/UploadedFiles/") + file.GetNameWithoutExtension() + "_" + Guid.NewGuid().ToString("N") + file.GetExtension();
                file.SaveAs(csvPath);

                Dictionary<string, int> columns = new Dictionary<string, int>();
                columns.Add("Course", 0);
                columns.Add("SLO Description", 1);
                columns.Add("Order", 2);

                var notMatched = new StringBuilder();

                using (TextFieldParser parser = new TextFieldParser(csvPath))
                {
                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    int i = 1;
                    var deleteAll = true;
                    while (!parser.EndOfData)
                    {
                        string[] cells = parser.ReadFields();
                        // validate header row
                        if (i == 1)
                        {
                            if (!ValidateHeaders(cells, columns.Keys.ToArray()))
                            {
                                ducSLOs.ErrorMessage = "The file provided does not match the sample file format, please check the format and try again.";
                                return;
                            }
                            i++;
                            continue;
                        }
                        var course = cells[columns["Course"]];
                        var outlineId = GetCourseOutlineId(course);
                        if (outlineId == 0)
                        {
                            notMatched.AppendLine(course);
                        }
                        else
                        {
                            var description = cells[columns["SLO Description"]];
                            var sorder = cells[columns["Order"]];
                            int order;
                            int.TryParse(sorder, out order);
                            var parameters = new SqlParameter[]
                            {
                            new SqlParameter("@OutlineId", outlineId),
                            new SqlParameter("@SLODescription", description),
                            new SqlParameter("@Order", order),
                            new SqlParameter("@UserId", (int)Session["UserID"]),
                            new SqlParameter("@CollegeId", (int)Session["CollegeId"]),
                            new SqlParameter("@DeleteAllForCollege", deleteAll)
                            };
                            GetDataTable("LoadAmbassadorStudentLearningOutcome", CommandType.StoredProcedure, parameters);
                            deleteAll = false;
                        }
                        i++;
                    }
                }

                if (notMatched.Length > 0)
                {
                    ducSLOs.WarningMessage = "No updates were performed for the following courses because they were not found in MAP: " + notMatched.ToString();
                }

                rgSLOs.Rebind();
                ducSLOs.SuccessMessage = "Your upload has completed.  You may view the updated data on the left.";
                File.Delete(csvPath);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "SLO File Upload in College Data", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                ducSLOs.ErrorMessage = "The following error occurred: " + ex.Message;
            }
        }

        protected void ducCrossListed_FileUploaded(object sender, EventArgs e)
        {
            try
            {
                var file = ((FileUploadedEventArgs)e).File;
                string csvPath = Server.MapPath("~/UploadedFiles/") + file.GetNameWithoutExtension() + "_" + Guid.NewGuid().ToString("N") + file.GetExtension();
                file.SaveAs(csvPath);

                Dictionary<string, int> columns = new Dictionary<string, int>();
                columns.Add("Parent Course", 0);
                columns.Add("Cross Listed Course", 1);
                columns.Add("Order", 2);

                var notMatched = new StringBuilder();

                using (TextFieldParser parser = new TextFieldParser(csvPath))
                {
                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    int i = 1;
                    var deleteAll = true;
                    while (!parser.EndOfData)
                    {
                        string[] cells = parser.ReadFields();
                        // validate header row
                        if (i == 1)
                        {
                            if (!ValidateHeaders(cells, columns.Keys.ToArray()))
                            {
                                ducCrossListed.ErrorMessage = "The file provided does not match the sample file format, please check the format and try again.";
                                return;
                            }
                            i++;
                            continue;
                        }
                        var parentCourse = cells[columns["Parent Course"]];
                        var parentOutlineId = GetCourseOutlineId(parentCourse);
                        var childCourse = cells[columns["Cross Listed Course"]];
                        var childOutlineId = GetCourseOutlineId(childCourse);
                        if (parentOutlineId == 0 || childOutlineId == 0)
                        {
                            if (parentOutlineId == 0)
                            {
                                notMatched.AppendLine(parentCourse);
                            }
                            if (childOutlineId == 0)
                            {
                                notMatched.AppendLine(childCourse);
                            }
                        }
                        else
                        {
                            var sorder = cells[columns["Order"]];
                            int order;
                            int.TryParse(sorder, out order);
                            var parameters = new SqlParameter[]
                            {
                            new SqlParameter("@ParentOutlineId", parentOutlineId),
                            new SqlParameter("@ChildOutlineId", childOutlineId),
                            new SqlParameter("@Order", order),
                            new SqlParameter("@CollegeId", (int)Session["CollegeId"]),
                            new SqlParameter("@DeleteAllForCollege", deleteAll)
                            };
                            GetDataTable("LoadAmbassadorCrossListing", CommandType.StoredProcedure, parameters);
                            deleteAll = false;
                        }
                        i++;
                    }
                }

                if (notMatched.Length > 0)
                {
                    ducCrossListed.WarningMessage = "No updates were performed for the following courses because they were not found in MAP: " + notMatched.ToString();
                }

                rgCrossListed.Rebind();
                ducCrossListed.SuccessMessage = "Your upload has completed.  You may view the updated data on the left.";
                File.Delete(csvPath);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Cross List File Upload in College Data", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                ducCrossListed.ErrorMessage = "The following error occurred: " + ex.Message;
            }
        }

        protected void ducExistingArticulations_FileUploaded(object sender, EventArgs e)
        {
            try
            {
                var file = ((FileUploadedEventArgs)e).File;
                string csvPath = Server.MapPath("~/UploadedFiles/") + file.GetNameWithoutExtension() + "_" + Guid.NewGuid().ToString("N") + file.GetExtension();
                file.SaveAs(csvPath);

                Dictionary<string, int> columns = new Dictionary<string, int>();
                columns.Add("Course", 0);
                columns.Add("ACE ID", 1);
                columns.Add("Team Reviewed Date", 2);
                columns.Add("Credit Recommendation(s)", 3);
                columns.Add("Notes", 4);

                var notMatchedCourses = new StringBuilder();
                var notMatchedAceIds = new StringBuilder();

                using (TextFieldParser parser = new TextFieldParser(csvPath))
                {
                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    int i = 1;
                    while (!parser.EndOfData)
                    {
                        string[] cells = parser.ReadFields();
                        // validate header row
                        if (i == 1)
                        {
                            if (!ValidateHeaders(cells, columns.Keys.ToArray()))
                            {
                                ducExistingArticulations.ErrorMessage = "The file provided does not match the sample file format, please check the format and try again.";
                                return;
                            }
                            i++;
                            continue;
                        }
                        var course = cells[columns["Course"]];
                        var outlineId = GetCourseOutlineId(course);
                        var aceId = cells[columns["ACE ID"]];
                        var sdate = cells[columns["Team Reviewed Date"]];
                        DateTime teamRevisionDate;
                        int aceExhibitId = 0;
                        if (DateTime.TryParse(sdate, out teamRevisionDate))
                        {
                            aceExhibitId = GetAceExhibitId(aceId, teamRevisionDate);
                        }

                        if (outlineId == 0 || aceExhibitId == 0)
                        {
                            if (outlineId == 0)
                            {
                                notMatchedCourses.AppendLine(course);
                            }
                            if (aceExhibitId == 0)
                            {
                                notMatchedAceIds.AppendLine(aceId + " (" + cells[columns["Team Reviewed Date"]] + ")");
                            }
                        }
                        else
                        {
                            string creditRecommendations = cells[columns["Credit Recommendation(s)"]];
                            string notes = cells[columns["Notes"]];
                            var parameters = new SqlParameter[]
                            {
                            new SqlParameter("@outline_id", outlineId),
                            new SqlParameter("@AceID", aceId),
                            new SqlParameter("@TeamRevd", teamRevisionDate),
                            new SqlParameter("@notes", notes),
                            new SqlParameter("@recommendation", creditRecommendations),
                            new SqlParameter("@UserId", (int)Session["UserID"]),
                            new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                            };
                            GetDataTable("AddArticulationFromCohort", CommandType.StoredProcedure, parameters);
                        }
                        i++;
                    }
                }

                if (notMatchedCourses.Length > 0)
                {
                    ducExistingArticulations.WarningMessage = "No updates were performed for the following courses because they were not found in MAP: " + notMatchedCourses.ToString();
                }
                if (notMatchedAceIds.Length > 0)
                {
                    ducExistingArticulations.WarningMessage += "\r\nNo updates were performed for the following ACE IDs because they were not found in MAP: " + notMatchedAceIds.ToString();
                }

                rgExistingArticulations.Rebind();
                ducExistingArticulations.SuccessMessage = "Your upload has completed.  You may view the updated data on the left.  The MAP team will review your submission and contact you if more information is required.";
                File.Delete(csvPath);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Existing Articulations File Upload in College Data", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                ducExistingArticulations.ErrorMessage = "The following error occurred: " + ex.Message;
            }
        }

        protected void ducPrograms_FileUploaded(object sender, EventArgs e)
        {
            try
            {
                var file = ((FileUploadedEventArgs)e).File;
                string csvPath = Server.MapPath("~/UploadedFiles/") + file.GetNameWithoutExtension() + "_" + Guid.NewGuid().ToString("N") + file.GetExtension();
                file.SaveAs(csvPath);

                Dictionary<string, int> columns = new Dictionary<string, int>();
                columns.Add("Program of Study", 0);
                columns.Add("Program Description", 1);

                var notMatched = new StringBuilder();

                using (TextFieldParser parser = new TextFieldParser(csvPath))
                {
                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    int i = 1;
                    while (!parser.EndOfData)
                    {
                        string[] cells = parser.ReadFields();
                        // validate header row
                        if (i == 1)
                        {
                            if (!ValidateHeaders(cells, columns.Keys.ToArray()))
                            {
                                ducPrograms.ErrorMessage = "The file provided does not match the sample file format, please check the format and try again.";
                                return;
                            }
                            i++;
                            continue;
                        }
                        var programOfStudy = cells[columns["Program of Study"]];
                        var issuedFormId = GetProgramIssuedFormId(programOfStudy);
                        if (issuedFormId == 0)
                        {
                            notMatched.AppendLine(programOfStudy);
                        }
                        else
                        {
                            var description = cells[columns["Program Description"]];
                            var socCode = cells[columns["Soc Code"]];
                            UpdateProgram(issuedFormId, description, (int)Session["UserID"], socCode);
                        }
                        i++;
                    }
                }

                if (notMatched.Length > 0)
                {
                    ducPrograms.WarningMessage = "No updates were performed for the following programs of study because they were not found in MAP: " + notMatched.ToString();
                }

                rgPrograms.Rebind();
                ducPrograms.SuccessMessage = "Your upload has completed.  You may view the updated data on the left.";
                File.Delete(csvPath);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Programs File Upload in College Data", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                ducPrograms.ErrorMessage = "The following error occurred: " + ex.Message;
            }
        }


        private DataTable GetDataTable(string commandText, CommandType commandType, SqlParameter[] parameters)
        {
            ConvertNullToDbNull(parameters);
            DataTable dataTable = new DataTable();
            string connectionString = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = cn;
                    cmd.CommandType = commandType;
                    cmd.CommandText = commandText;
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }

        private static void ConvertNullToDbNull(SqlParameter[] parameters)
        {
            if (parameters == null)
            {
                return;
            }
            foreach (SqlParameter p in parameters)
            {
                if (p.Value == null)
                {
                    p.Value = DBNull.Value;
                }
            }
        }

        protected void rsTooltips_CheckedChanged(object sender, EventArgs e)
        {
            var userId = (int)Session["UserID"];
            // this will toggle the welcome setting based on its current setting
            norco_db.UpdateUserWelcome(userId);
            // refresh the UI from the DB in case they get out of sync
            var userData = norco_db.GetUserDataByID(userId).FirstOrDefault();
            rsTooltips.Checked = userData.Welcome;
            Session["OnBoarding"] = userData.Welcome.ToString();
            if (rsTooltips.Checked ?? false)
            {
                ConfigureSelfGuidedTrainingToolForStep(RadWizard1.ActiveStep.Index);
            }
        }

        private bool ValidateHeaders(string[] headerCells, string[] headerColumnNames)
        {
            if (headerCells.GetUpperBound(0) < headerColumnNames.GetUpperBound(0))
            {
                return false;
            }
            for (int i = 0; i < headerColumnNames.Length; i++)
            {
                if (headerCells[i].ToLower() != headerColumnNames[i].ToLower())
                {
                    return false;
                }
            }
            return true;
        }

        private int GetCourseOutlineId(string course)
        {
            int outlineId = 0;
            var courseSplit = course.Split(' ');
            if (courseSplit.GetUpperBound(0) == 1)
            {
                var subject = courseSplit[0].Trim();
                var courseNumber = courseSplit[1].Trim();

                var parameters = new SqlParameter[]
                {
                            new SqlParameter("@Subject", subject),
                            new SqlParameter("@CourseNumber", courseNumber),
                            new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var dt = GetDataTable("GetCourseOutlineId", CommandType.StoredProcedure, parameters);
                if (dt.Rows.Count > 0)
                {
                    outlineId = (int)dt.Rows[0]["outline_id"];
                }
            }
            return outlineId;
        }

        private int GetAceExhibitId(string aceId, DateTime teamRevisionDate)
        {
            int aceExhibitId = 0;

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@AceID", aceId),
                new SqlParameter("@TeamRevd", teamRevisionDate),
            };
            var sql = "SELECT ID FROM ACEExhibit WHERE AceID = @AceID AND TeamRevd = @TeamRevd";
            var dt = GetDataTable(sql, CommandType.Text, parameters);
            if (dt.Rows.Count > 0)
            {
                aceExhibitId = (int)dt.Rows[0]["ID"];
            }

            return aceExhibitId;
        }

        private int GetProgramIssuedFormId(string programOfStudy)
        {
            int issuedFormId = 0;

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Program", programOfStudy),
                new SqlParameter("@CollegeId", (int)Session["CollegeId"])
            };
            var sql = "SELECT issuedformid FROM Program_IssuedForm WHERE program = @Program AND college_id = @CollegeId AND status = 0";
            var dt = GetDataTable(sql, CommandType.Text, parameters);
            if (dt.Rows.Count > 0)
            {
                issuedFormId = (int)dt.Rows[0]["issuedformid"];
            }
            return issuedFormId;
        }

        protected void chkAutoApproveByMajority_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@AutoApproveByMajority", chkAutoApproveByMajority.Checked),
                    new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var sql = "UPDATE C SET C.AutoApproveByMajority = @AutoApproveByMajority FROM LookupColleges C JOIN tblLookupDistrict D ON C.DistrictID = D.id WHERE C.DistrictID = (SELECT DistrictID FROM LookupColleges WHERE CollegeID = @CollegeId);";
                GetDataTable(sql, CommandType.Text, parameters);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Auto Approve by Majority check box", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                HandleException(ex);
            }

        }

        protected void chkAutoPublish_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@AutoPublish", chkAutoApproveByMajority.Checked),
                    new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var sql = "UPDATE LookupColleges SET AutoPublish = @AutoPublish WHERE CollegeID = @CollegeId";
                GetDataTable(sql, CommandType.Text, parameters);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Auto Publish check box", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                HandleException(ex);
            }

        }

        protected void chkSetAllowEmailNotiTrig_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@AutoPublish", chckAllowEmailNotifTriggered.Checked),
                    new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var sql = "UPDATE LookupColleges SET AllowEmailNotificationTrigger = @AutoPublish,AllowEmailFacultyNotification = @AutoPublish WHERE CollegeID = @CollegeId";
                GetDataTable(sql, CommandType.Text, parameters);

            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Allow Email Notification check box", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                HandleException(ex);
            }
        }


        protected void chkSharedCurriculum_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@SharedCurriculum", chkSharedCurriculum.Checked),
                    new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var sql = "";
                if (chkSharedCurriculum.Checked)
                {
                    sql = "UPDATE LookupColleges SET SharedCurriculum = @SharedCurriculum WHERE CollegeID = @CollegeId";
                }
                else
                {
                    sql = "UPDATE LookupColleges SET SharedCurriculum = 0, AllowFacultyNotifications = 0, AutoAdoptArticulations = 0, AutoApproveByMajority = 0 WHERE CollegeID = @CollegeId";
                }
                GetDataTable(sql, CommandType.Text, parameters);
                InitializeCollegeLevelCheckboxes();
                toggleSharedCurriculum(chkSharedCurriculum.Checked);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Shared Curriculum check box", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                HandleException(ex);
            }
        }

        private void toggleSharedCurriculum(bool toggle)
        {
            pnlSharedCurriculum.Visible = toggle;
        }

        private void InitializeCollegeLevelCheckboxes()
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var sql = "SELECT ISNULL(AutoApproveByMajority, 0) AS AutoApproveByMajority, ISNULL(AutoPublish, 0) AS AutoPublish, ISNULL(SharedCurriculum, 0) AS SharedCurriculum, ISNULL(AutoAdoptArticulations, 0) AS AutoAdoptArticulations, ISNULL(AllowFacultyNotifications, 0) AS AllowFacultyNotifications FROM LookupColleges WHERE CollegeID = @CollegeId";
                var dt = GetDataTable(sql, CommandType.Text, parameters);
                if (dt.Rows.Count > 0)
                {
                    chkAutoApproveByMajority.Checked = (bool)dt.Rows[0]["AutoApproveByMajority"];
                    chkAutoPublish.Checked = (bool)dt.Rows[0]["AutoPublish"];
                    chkSharedCurriculum.Checked = (bool)dt.Rows[0]["SharedCurriculum"];
                    chkAutoAdoptArticulations.Checked = (bool)dt.Rows[0]["AutoAdoptArticulations"];
                    chkAllowFacultyNotifications.Checked = (bool)dt.Rows[0]["AllowFacultyNotifications"];
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }



        private void InitializeChkEmailNotifTrigger()
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var sql = "SELECT ISNULL(AllowEmailNotificationTrigger, 0) AS AllowEmailNotificationTrigger from LookupColleges where CollegeID = @CollegeId";
                var dt = GetDataTable(sql, CommandType.Text, parameters);
                if (dt.Rows.Count > 0)
                {
                    chckAllowEmailNotifTriggered.Checked = (bool)dt.Rows[0]["AllowEmailNotificationTrigger"];
                }

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }


        private void HandleException(Exception ex)
        {
            lblMessage.Text = ex.ToString();
            pnlMessage.Visible = true;
        }

        private void ConfigureSelfGuidedTrainingToolForStep(int activeStepIndex)
        {
            if (rsTooltips.Checked == true)
            {
                switch (activeStepIndex)
                {
                    case 0:
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "AdditionalInformation", "AdditionalInformation();", true);
                        break;
                    case 1:
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "WorkflowConfiguration", "Workflow();", true);
                        break;
                    case 2:
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "DataUpload", "DataUpload();", true);
                        break;
                    case 3:
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "Resources", "Resources();", true);
                        break;
                    default:
                        break;
                }
            }
        }

        private void MakeFormReadOnly()
        {
            // SuperUser should never have read-only restrictions applied
            bool isSuperUser = GetSessionValueAsBool("SuperUser") || GetSessionValueAsBool("DistrictAdministrator");

            if (!isSuperUser)
            {
                //pnlAdditionalContacts.Enabled = false;
                chkAutoApproveByMajority.Enabled = false;
                chkAutoPublish.Enabled = false;
                chkSharedCurriculum.Enabled = false;
                rgWorkflow.MasterTableView.CommandItemSettings.ShowSaveChangesButton = false;
                rgWorkflow.MasterTableView.CommandItemSettings.ShowCancelChangesButton = false;
                ucCourseEdit.ReadOnly = true;
                ducCourses.Visible = false;
                ducSLOs.Visible = false;
                ducCrossListed.Visible = false;
                ducExistingArticulations.Visible = false;
                rgPrograms.MasterTableView.CommandItemSettings.ShowSaveChangesButton = false;
                rgPrograms.MasterTableView.CommandItemSettings.ShowCancelChangesButton = false;
                ducPrograms.Visible = false;
            }
        }

        /// <summary>
        /// Safely gets a session value as boolean with null checking
        /// </summary>
        /// <param name="sessionKey">The session key to retrieve</param>
        /// <param name="defaultValue">Default value if session is null</param>
        /// <returns>Session value as boolean or default value</returns>
        private bool GetSessionValueAsBool(string sessionKey, bool defaultValue = false)
        {
            var sessionValue = Session[sessionKey]?.ToString();
            if (string.IsNullOrEmpty(sessionValue))
                return defaultValue;

            if (bool.TryParse(sessionValue, out bool result))
                return result;

            return defaultValue;
        }

        protected void chkAutoAdoptArticulations_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@AutoAdoptArticulations", chkAutoAdoptArticulations.Checked),
                    new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var sql = "UPDATE LookupColleges SET AutoAdoptArticulations = @AutoAdoptArticulations WHERE CollegeID = @CollegeId";
                GetDataTable(sql, CommandType.Text, parameters);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Auto Adopt Articulations check box", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                HandleException(ex);
            }
        }

        protected void chkAllowFacultyNotifications_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@AllowFacultyNotifications", chkAllowFacultyNotifications.Checked),
                    new SqlParameter("@CollegeId", (int)Session["CollegeId"])
                };
                var sql = "UPDATE LookupColleges SET AllowFacultyNotifications = @AllowFacultyNotifications WHERE CollegeID = @CollegeId";
                GetDataTable(sql, CommandType.Text, parameters);
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Allow Faculty Notification check", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                HandleException(ex);
            }
        }
        protected void rcbAreaCreditType_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            GridEditableItem editedItem = (o as RadComboBox).NamingContainer as GridEditableItem;

            RadComboBox Combo = o as RadComboBox;
            RadComboBox coursesCombo = editedItem["CourseName"].FindControl("rcbCourses") as RadComboBox;

            coursesCombo.Items.Clear();
            RadComboBoxItem itemDefault = new RadComboBoxItem();
            itemDefault.Text = "Select College Course";
            itemDefault.Value = "0";
            coursesCombo.Items.Add(itemDefault);

            coursesCombo.DataSource = LoadCourses(Session["CollegeID"].ToString(), e.Value);
            coursesCombo.DataBind();
        }
        protected DataTable LoadCourses(string CollegeID, string AreaCreditTypeID)
        {
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand("GetAreaCreditCourses", conn);
                cmd.Parameters.AddWithValue("@CollegeID", CollegeID);
                cmd.Parameters.AddWithValue("@AreaCreditTypeID", AreaCreditTypeID);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }
            return myDataTable;
        }

        protected void rcbCourses_ItemDataBound(object sender, Telerik.Web.UI.RadComboBoxItemEventArgs e)
        {
            if (e.Item != null && e.Item.DataItem is DataRowView drv)
            {
                e.Item.Attributes["unit"] = drv["unit"].ToString();
            }
        }

        protected void RadGrid1_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem editedItem = e.Item as GridEditableItem;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        RadComboBox areaCombo = editedItem.FindControl("rcbAreaCreditType") as RadComboBox;
                        RadComboBox coursesCombo = editedItem.FindControl("rcbCourses") as RadComboBox;
                        coursesCombo.DataSource = LoadCourses(Session["CollegeID"].ToString(), areaCombo.SelectedValue);
                        coursesCombo.DataBind();
                    }
                    else
                    {
                        DataRowView dataSourceRow = (DataRowView)e.Item.DataItem;
                        RadComboBox areaCombo = editedItem.FindControl("rcbAreaCreditType") as RadComboBox;
                        RadComboBox coursesCombo = editedItem.FindControl("rcbCourses") as RadComboBox;
                        RadComboBox unitsCombo = editedItem.FindControl("rcbMaxUnit") as RadComboBox;
                        coursesCombo.DataSource = LoadCourses(Session["CollegeID"].ToString(), areaCombo.SelectedValue);
                        coursesCombo.DataBind();
                        coursesCombo.SelectedValue = dataSourceRow["Outline_id"].ToString();

                        if (coursesCombo.SelectedValue != "0")
                        {
                            unitsCombo.Enabled=false;
                        }
                        else
                        {
                            unitsCombo.Enabled = true;
                        }

                        //EDITING CATALOGYEAR
                        int ID = Convert.ToInt32(editedItem.GetDataKeyValue("ID"));
                        using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                        {
                            connection.Open();
                            using (SqlCommand command = new SqlCommand("SELECT CatalogYearID FROM DefaultAreaEGCreditCatalogYear WHERE DefaultAreaCreditID = @DefaultAreaCreditID", connection))
                            {
                                command.Parameters.AddWithValue("@DefaultAreaCreditID", ID);
                                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                                {
                                    DataTable dt = new DataTable();
                                    adapter.Fill(dt);
                                    RadComboBox ddCPLPlanYear = editedItem.FindControl("rcbCPLPlanYear") as RadComboBox;
                                    if (ddCPLPlanYear != null)
                                    {
                                        int itemCount = 0;

                                        List<PreviousCatalogYear> previousCatalogYear = new List<PreviousCatalogYear>();
                                        foreach (RadComboBoxItem item in ddCPLPlanYear.Items)
                                        {
                                            if (dt.AsEnumerable().Any(x => x.Field<Int32>("CatalogYearID").ToString() == item.Value))
                                            {
                                                item.Checked = true;
                                                itemCount++;
                                                previousCatalogYear.Add(new PreviousCatalogYear { ID = Int32.Parse(item.Value), selected = true });
                                            }
                                            else
                                            {
                                                previousCatalogYear.Add(new PreviousCatalogYear { ID = Int32.Parse(item.Value), selected = false });
                                            }
                                        }
                                        Session["PreviousCatalogYear"] = previousCatalogYear;

                                        if (itemCount == ddCPLPlanYear.Items.Count - 1)
                                        {
                                            ddCPLPlanYear.Items[0].Checked = true;
                                        }

                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Loading Dropdowns in College Data Grids", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }

        }

        protected void RadGrid1_UpdateCommand(object source, GridCommandEventArgs e)
        {
            try
            {
                GridEditableItem editedItem = e.Item as GridEditableItem;
                string area = ((RadTextBox)(editedItem["Area"].FindControl("txtArea"))).Text;
                string title = ((RadTextBox)(editedItem["Title"].FindControl("txtTitle"))).Text;
                RequiredFieldValidator rfvTxtArea = (RequiredFieldValidator)editedItem.FindControl("rfvTxtArea");
                RequiredFieldValidator rfvTxtAreaTitle = (RequiredFieldValidator)editedItem.FindControl("rfvTxtAreaTitle");

                rfvTxtArea.Enabled = true;
                rfvTxtAreaTitle.Enabled = true;

                rfvTxtArea.Validate();
                rfvTxtAreaTitle.Validate();
                if (!Page.IsValid)
                {
                    e.Canceled = true;
                    return;
                }
                CompareValidator rcbCPLPlanYearValidator = (CompareValidator)editedItem.FindControl("rcbCPLPlanYearValidator");

                if (((RadComboBox)editedItem["CPLPlanYear"].FindControl("rcbCPLPlanYear")).CheckedItems.Count == 0)
                {
                    rcbCPLPlanYearValidator.IsValid = false;
                    e.Canceled = true;
                    return;
                };


                string ID = editedItem.OwnerTableView.DataKeyValues[editedItem.ItemIndex]["ID"].ToString();



                //VALIDATE IF THERE ARE STUDENT WITH TRANSCRIPT ON BEFAURE UPDATING
                //=========================================================================================
                int transcriptVeterans = getVeteransInDefaultAreaCreditTranscript(Int32.Parse(ID));

                if (transcriptVeterans > 0)
                {
                    string script = "function f(){$find(\"" + modalTranscriptVeterans.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    e.Canceled = true;
                    return;
                }
                //=========================================================================================

                string area_credit = ((RadComboBox)(editedItem["AreaCreditType"].FindControl("rcbAreaCreditType"))).SelectedValue;
                string outline_id = ((RadComboBox)(editedItem["CourseName"].FindControl("rcbCourses"))).SelectedValue;
                string min_unit = "0";
                string max_unit = ((RadComboBox)(editedItem["Max_Unit_id"].FindControl("rcbMaxUnit"))).SelectedValue;
                string transcript_code = " ";
                string link = " ";
                string notes = (editedItem["Notes"].Controls[0] as TextBox).Text;
                string cpl_units = "0";
                bool waive_area = (bool)(editedItem["WaiveAreaERequirement"].Controls[0] as System.Web.UI.WebControls.CheckBox).Checked;
                string query = $"Update DefaultAreaEGlobalCredit SET Area='{area}', Title='{title}', AreaCreditTypeID={area_credit}, Outline_id={outline_id}, Min_Unit_id = {min_unit}, Max_Unit_id = {max_unit}, TranscriptCode = '{transcript_code}', Link = '{link}', Notes = '{notes}', CPLUnitLimit = {cpl_units}, WaiveAreaERequirement = '{waive_area}' Where ID={ID}";

                sqlDefaultAreaEGlobalCredit.UpdateCommand = query;
                sqlDefaultAreaEGlobalCredit.Update();


                //Validating Veterans in CatalogYears unchecked
                //=============================================================================================================
                bool validatingCatalogyearVeterans = false;
                List<PreviousCatalogYear> previousCatalogYear = new List<PreviousCatalogYear>();
                List<int> listCatalogYearID = new List<int>();

                previousCatalogYear = (List<PreviousCatalogYear>)Session["PreviousCatalogYear"];

                foreach (RadComboBoxItem item in ((RadComboBox)(editedItem["CPLPlanYear"].FindControl("rcbCPLPlanYear"))).Items)
                {
                    PreviousCatalogYear compareCatalogYear = previousCatalogYear.FirstOrDefault(x => x.ID == Int32.Parse(item.Value));

                    if (item.Checked == false && compareCatalogYear.selected == true) //uncheck catalog year item previous checked
                    {
                        if (getVeteransInDefaultAreaCreditCatalogYear(Int32.Parse(ID), Int32.Parse(item.Value)) > 0)
                        {
                            listCatalogYearID.Add(Int32.Parse(item.Value));
                            item.Checked = true;
                            validatingCatalogyearVeterans = true;
                        }
                    }
                    if (item.Checked == true && compareCatalogYear.selected == false)//check catalog year item previous unchecked
                    {
                        //Adding EliglibleCredits for new CatalogYears seleted
                        //==========================================================
                        using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                        {
                            const string spStatement = "ApplyDefaultAreaECreditToCPLTypeMilCatalogYear";

                            using (var cmd = new SqlCommand() { Connection = connection, CommandType = CommandType.StoredProcedure, CommandText = spStatement })
                            {
                                cmd.Parameters.AddWithValue("@UserID", System.Convert.ToInt32(Session["UserID"].ToString()));
                                cmd.Parameters.AddWithValue("@CollegeID", System.Convert.ToInt32(Session["CollegeID"].ToString()));
                                cmd.Parameters.AddWithValue("@DefaultAreaEGlobalCreditID", Int32.Parse(ID));
                                cmd.Parameters.AddWithValue("@CatalogYearID", Int32.Parse(item.Value));

                                try
                                {
                                    connection.Open();
                                    cmd.ExecuteNonQuery();
                                }
                                catch (Exception ex)
                                {
                                    throw;
                                }
                            }
                        }
                        //===========================================================
                    }
                }
                if (validatingCatalogyearVeterans)
                {
                    string script = "function f(){$find(\"" + modalVeteranExists.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    e.Canceled = true;
                    return;
                }
                else
                {
                    if (listCatalogYearID.Count() > 0)
                    {
                        deleteDefaultAreaCreditsInEligibleCredits(Int32.Parse(ID), listCatalogYearID);
                    }
                }
                //===========================================================================================================


                //updating catalog year list
                //====================================================
                deleteDefaultAreaCreditCatalogYear(Int32.Parse(ID));
                foreach (RadComboBoxItem item in ((RadComboBox)(editedItem["CPLPlanYear"].FindControl("rcbCPLPlanYear"))).CheckedItems)
                {
                    if (Int32.Parse(item.Value) != 0)
                    {
                        addCatalogYearListToDefaultAreaCredit(Int32.Parse(ID), Int32.Parse(item.Value));
                    }
                }
                //======================================================
            }

            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Updating Default Arrea EG Global Credits in College Data Grids", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }

        }
        protected void RadGrid1_InsertCommand(object source, GridCommandEventArgs e)
        {
            try
            {
                GridEditableItem editedItem = e.Item as GridEditableItem;

                CompareValidator rcbCPLPlanYearValidator = (CompareValidator)editedItem.FindControl("rcbCPLPlanYearValidator");

                if (((RadComboBox)editedItem["CPLPlanYear"].FindControl("rcbCPLPlanYear")).CheckedItems.Count == 0)
                {
                    rcbCPLPlanYearValidator.IsValid = false;
                    e.Canceled = true;
                    return;
                };



                string area = ((RadTextBox)(editedItem["Area"].FindControl("txtArea"))).Text;
                string title = ((RadTextBox)(editedItem["Title"].FindControl("txtTitle"))).Text;

                RequiredFieldValidator rfvTxtArea = (RequiredFieldValidator)editedItem.FindControl("rfvTxtArea");
                RequiredFieldValidator rfvTxtAreaTitle = (RequiredFieldValidator)editedItem.FindControl("rfvTxtAreaTitle");

                rfvTxtArea.Enabled = true;
                rfvTxtAreaTitle.Enabled = true;

                rfvTxtArea.Validate();
                rfvTxtAreaTitle.Validate();
                if (!Page.IsValid)
                {
                    e.Canceled = true;
                    return;
                }
                string area_credit = ((RadComboBox)(editedItem["AreaCreditType"].FindControl("rcbAreaCreditType"))).SelectedValue;
                string outline_id = ((RadComboBox)(editedItem["CourseName"].FindControl("rcbCourses"))).SelectedValue;
                string min_unit = "0";
                string max_unit = ((RadComboBox)(editedItem["Max_Unit_id"].FindControl("rcbMaxUnit"))).SelectedValue;
                string transcript_code = " ";
                string link = " ";
                string notes = (editedItem["Notes"].Controls[0] as TextBox).Text;
                string cpl_units = "0";
                bool waive_area = (bool)(editedItem["WaiveAreaERequirement"].Controls[0] as System.Web.UI.WebControls.CheckBox).Checked;
                string query = $"INSERT INTO DefaultAreaEGlobalCredit (Area, Title, AreaCreditTypeID, Outline_id, Min_Unit_id, Max_Unit_id, TranscriptCode, Link, Notes, CPLUnitLimit, WaiveAreaERequirement, CollegeID) VALUES ('{area}', '{title}', {area_credit}, {outline_id}, {min_unit},{max_unit}, '{transcript_code}', '{link}', '{notes}', {cpl_units}, '{waive_area}',{System.Convert.ToInt32(Session["CollegeID"])})";

                int DefaultAreaEGlobalCreditID = 0;

                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    const string statement = "INSERT INTO DefaultAreaEGlobalCredit (Area, Title, AreaCreditTypeID, Outline_id, Min_Unit_id, Max_Unit_id, TranscriptCode, Link, Notes, CPLUnitLimit, WaiveAreaERequirement, CollegeID) VALUES (@Area, @Title, @AreaCredit, @OutlineID, @MinUnit, @MaxUnit, @TranscriptCode, @Link, @Notes, @CPLUnits, @WaiveArea,@CollegeID)";

                    using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
                    {
                        cmd.Parameters.AddWithValue("@Area", area);
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@AreaCredit", area_credit);
                        cmd.Parameters.AddWithValue("@OutlineID", outline_id);
                        cmd.Parameters.AddWithValue("@MinUnit", min_unit);
                        cmd.Parameters.AddWithValue("@MaxUnit", max_unit);
                        cmd.Parameters.AddWithValue("@TranscriptCode", transcript_code);
                        cmd.Parameters.AddWithValue("@Link", link);
                        cmd.Parameters.AddWithValue("@Notes", notes);
                        cmd.Parameters.AddWithValue("@CPLUnits", cpl_units);
                        cmd.Parameters.AddWithValue("@WaiveArea", waive_area);
                        cmd.Parameters.AddWithValue("@CollegeID", System.Convert.ToInt32(Session["CollegeID"].ToString()));
                        try
                        {
                            connection.Open();
                            cmd.ExecuteScalar();
                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                    }

                    //Getting DefaultAreaEGlobalCreditID created
                    using (SqlCommand command = new SqlCommand("select max(id) from DefaultAreaEGlobalCredit where CollegeID=@CollegeID", connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter();
                        adapter.SelectCommand = command;
                        command.Parameters.AddWithValue("@CollegeID", System.Convert.ToInt32(Session["CollegeID"].ToString()));
                        try
                        {
                            System.Data.DataTable dt = new System.Data.DataTable();
                            adapter.Fill(dt);
                            if (dt.Rows.Count > 0)
                            {
                                DefaultAreaEGlobalCreditID = Int32.Parse(dt.Rows[0].ItemArray[0].ToString());
                            }
                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                    }
                }

                //Adding CatalogYears
                foreach (RadComboBoxItem item in ((RadComboBox)(editedItem["CPLPlanYear"].FindControl("rcbCPLPlanYear"))).CheckedItems)
                {
                    addCatalogYearListToDefaultAreaCredit(DefaultAreaEGlobalCreditID, Int32.Parse(item.Value));
                }

                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    const string spStatement = "ApplyDefaultAreaECreditToCPLTypeMil";

                    using (var cmd = new SqlCommand() { Connection = connection, CommandType = CommandType.StoredProcedure, CommandText = spStatement })
                    {
                        cmd.Parameters.AddWithValue("@UserID", System.Convert.ToInt32(Session["UserID"].ToString()));
                        cmd.Parameters.AddWithValue("@CollegeID", System.Convert.ToInt32(Session["CollegeID"].ToString()));
                        cmd.Parameters.AddWithValue("@outline_id", outline_id);
                        cmd.Parameters.AddWithValue("@AreaCreditTypeID", area_credit);

                        try
                        {
                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Inserting Default Arrea EG Global Credits in College Data Grids", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void addCatalogYearListToDefaultAreaCredit(int DefaultAreaEGlobalCreditID, int CatalogyearID)
        {

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                using (var cmd = new SqlCommand() { Connection = connection, CommandText = "insert into DefaultAreaEGCreditCatalogYear (DefaultAreaCreditID,CatalogyearID) values (@DefaultAreaCreditID,@CatalogyearID)" })
                {
                    cmd.Parameters.AddWithValue("@DefaultAreaCreditID", DefaultAreaEGlobalCreditID);
                    cmd.Parameters.AddWithValue("@CatalogyearID", CatalogyearID);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteScalar();
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
        }


        protected void rgWorkflow_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (e.CommandName == "Clear")
            {
                ClearAllFilters();
            }
        }
        protected void rgWorkflow_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                System.Web.UI.WebControls.CheckBox checkbox = (System.Web.UI.WebControls.CheckBox)item.FindControl("CheckBox1");
                string columnValue = item["Stage"].Text;
                checkbox.Text = columnValue;
            }
        }

        private void ClearAllFilters()
        {
            rgWorkflow.MasterTableView.SortExpressions.Clear();
            rgWorkflow.DataBind();
            rgWorkflow.MasterTableView.ClearSelectedItems();
        }

        class CreditRecommendation
        {

            public static string GetNumberLink(string cadena, string urlhr)
            {
                string[] partes = cadena.Split(new string[] { "<b><u>", "</u></b>" }, StringSplitOptions.None);
                string parte1 = partes[0];
                string parte2 = partes[1];
                string parte3 = partes[2];
                return parte1 + "<b><a href='" + urlhr + "'>" + parte2 + "</a></b>" + parte3;
            }

            public static string GetArticulations(int collegeid, int message_id, string action_taken, string articulations, string username, string password, string subject, string db_connection, bool tookaction)
            {
                string ArticulationList = "";
                string style_button = "text-align:center; display:flex;justify-content:center;color:#000;font-size:13px !important;margin:3px;padding:8px;text-decoration:none;font-weight:700;border-radius:5px;cursor:pointer;";
                string style_button_grey = "text-align:center;display:flex;color:#f8f8f8;font-size:13px !important;margin:3px;padding:8px;text-decoration:none;font-weight:700;border-radius:5px;cursor:pointer;";
                string style_cell = "padding:5px; color:#000;";
                string host = "http://localhost:49573";
                //string host = "https://maptrainingplatformv2.azurewebsites.net/";

                //string host = GlobalUtil.GetDatabaseSetting("SiteName");
                //string host = "https://militaryarticulationplatformweb.azurewebsites.net/";
                //string url = $"{host}modules/Notifications/Confirm_o.aspx";
                string url = $"{host}/modules/Notifications/EmailAccess_o.aspx";
                //string url = $"{host}/modules/security/Login.aspx";

                string url_parameters = $"&MessageID={Security.Encrypt(message_id.ToString())}&AceID={Security.Encrypt(username)}&TeamRevd={Security.Encrypt(password)}&ActionTaken={Security.Encrypt(action_taken)}";

                int messageID = 0;
                int cpID = 0;
                string criteria_text = "";
                string sql_2 = "";


                using (SqlConnection connection = new SqlConnection(db_connection))
                {
                    connection.Open();

                    sql_2 = $"SELECT m.MessageID, m.CriteriaPackageID, cp.Criteria FROM [Messages] m JOIN TBLUSERS u1 ON m.FromUserID = u1.UserID JOIN TBLUSERS u2 ON M.ToUserID = u2.UserID JOIN ROLES S ON u1.RoleID = S.RoleID LEFT OUTER JOIN CriteriaPackage CP ON m.CriteriaPackageID = CP.Id JOIN Stages S2 ON U2.RoleID = S2.RoleId WHERE u2.CollegeID = {collegeid} and m.Articulations = '{articulations}' And m.tookaction = 1 AND (Criteria is not null) AND  (m.CriteriaPackageId <>0 OR m.CriteriaPackageId is not null) AND cast(M.Received as date) >= cast(dbo.ReturnPSTDate(GETDATE() - 0) as date)";

                    using (SqlCommand command_2 = new SqlCommand(sql_2, connection))
                    {
                        SqlDataReader reader_2 = command_2.ExecuteReader();
                        if (reader_2.HasRows)
                        {
                            while (reader_2.Read())
                            {
                                messageID = (int)reader_2["MessageID"];
                                cpID = (int)reader_2["CriteriaPackageID"];
                                criteria_text = (string)reader_2["Criteria"];
                            }

                        }
                        reader_2.Close();
                    }

                    //    sql_2 = $"select distinct aa.id, concat(s.subject, '-', c.course_number, ' ', course_title, ' ', u.unit, ' Unit(s)') 'Course', ISNULL(STUFF((SELECT ',' + Criteria FROM ACEExhibitCriteria a join Articulation b on a.CriteriaID = b.CriteriaID where b.id = aa.id FOR XML PATH('')), 1, 1, ''),'') CreditRecommendations, concat(aa.AceID, ' ', FORMAT(aa.TeamRevd, 'MM/dd/yyyy '), ' ', aa.Title) Exhibit from articulation aa join Course_IssuedForm c on aa.outline_id = c.outline_id join tblSubjects s on c.subject_id = s.subject_id join tblLookupUnits u on c.unit_id = u.unit_id where aa.id in ( select value from dbo.fn_Split('{articulations}',',') )";
                    string sql = $"select count(aa.id) as total, concat(s.subject, '-', c.course_number, ' ', course_title, ' ', u.unit, ' Unit(s)') 'Course', isnull((SELECT distinct Criteria FROM ACEExhibitCriteria a join Articulation b on a.CriteriaID = b.CriteriaID where b.id in (select value from dbo.fn_Split('{articulations}', ',') )), '') CreditRecommendations, concat('This credit recommendation occurs in <b><u>', count(aa.id), '</u></b> Exhibit(s) course(s)') Exhibit from articulation aa join Course_IssuedForm c on aa.outline_id = c.outline_id join tblSubjects s on c.subject_id = s.subject_id join tblLookupUnits u on c.unit_id = u.unit_id where aa.id in (select value from dbo.fn_Split('{articulations}', ',') ) group by s.subject, c.course_number, course_title, u.unit";


                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        SqlDataReader reader = command.ExecuteReader();
                        ArticulationList += $"<h3><b style='color:#000;'>{subject}</b></h3>";
                        while (reader.Read())
                        {

                            //ArticulationList += $"<label><b>{(string)reader["Course"]}</b></label>";
                            ArticulationList += "<table class='styled-table' width='90%'><tbody>";
                            //ArticulationList += $"<tr style='background-color:#F7F7F7;'><td width='20%' style='{style_cell}'><div style='display:flex;'><a class='btn' style='background-color:#76D7C4;{style_button}' href='{url}?Action=" + Security.Encrypt("Approve") + $"{url_parameters}'>Approve</a><a style='background-color:#F7DC6F;{style_button}' href='{url}?Action=" + Security.Encrypt("Return") + $"{url_parameters}'>Return</a><a style='background-color:#F5B7B1;{style_button}' href='{url}?Action=" + Security.Encrypt("Deny") + $"{url_parameters}'>Deny</a></div></td>";

                            if (tookaction)
                            {
                                string style_gray = "#B2B2B2";
                                ArticulationList += $"<tr style='background-color:#F7F7F7;'><td width='20%' style='{style_cell}'><div style='display:flex;'><a class='btn' style='background-color:#76D7C4;{style_button}' href='javascript:;'>Approve</a><a style='background-color:#F5B7B1;{style_button_grey}' href='javascript:;'>Deny</a></div></td>";
                            }
                            else
                            {
                                string style_gray = "#76D7C4";
                                ArticulationList += $"<tr style='background-color:#F7F7F7;'><td width='20%' style='{style_cell}'><div style='display:flex;'><a class='btn' style='background-color:{style_gray};{style_button}' href='{url}?Action=" + Security.Encrypt("Approve") + $"{url_parameters}'>Approve</a><a style='background-color:#F5B7B1;{style_button}' href='{url}?Action=" + Security.Encrypt("Deny") + $"{url_parameters}'>Deny</a></div></td>";
                            }

                            string urlhref = $"{host}/modules/Notifications/EmailAccess_o.aspx?Action=" + Security.Encrypt("ViewExhi") + $"&Criteria={criteria_text}&CriteriaPackageID={cpID}" + $"{url_parameters}";

                            string occur = (string)reader["Exhibit"];
                            string numLink = GetNumberLink(occur, urlhref);

                            ArticulationList += $"<td width='30%' style='color:#000;text-align:center;{style_cell}'>{(string)reader["CreditRecommendations"]}</td>";
                            ArticulationList += $"<td width='30%' style='color:#000;text-align:center;{style_cell}'>{numLink}</td>";
                            ArticulationList += $"<td width='10%' style='{style_cell}'><a href='{urlhref}' style='{style_button}'>View Exhibits</a></td>";
                            ArticulationList += $"<td width='10%' style='{style_cell}'><a href='{url}?Action=" + Security.Encrypt("View") + $"{url_parameters}' style='width:80px;{style_button}'>View Details</a></td>";
                            ArticulationList += $"<td width='10%' style='{style_cell}'><input type='text' name='txtMsgRecipient' style='font-size:12px;'></td></tr>";
                            ArticulationList += "</tbody></table>";


                        }
                    }
                }
                return ArticulationList;
            }
            public static string GetPackage(int criteria_package_id, int message_id, string action_taken, string username, string password, string subject, string db_connection, bool tookaction)
            {
                string CriteriaPackage = "";
                string style_button = "text-align:center;display:flex;color:#000;font-size:13px !important;margin:3px;padding:8px;text-decoration:none;font-weight:700;border-radius:5px;cursor:pointer;";
                string style_link = "text-align:center;display:flex;color:#203864;font-size:13px !important;margin:3px;padding:8px;text-decoration:underline;font-weight:700;border-radius:5px;cursor:pointer;";
                string style_button_grey = "text-align:center;display:flex;color:#f8f8f8;font-size:13px !important;margin:3px;padding:8px;text-decoration:none;font-weight:700;border-radius:5px;cursor:pointer;";
                string style_cell = "padding:5px; color:#000;";
                string host = "http://localhost:49573";
                //string host = "https://maptrainingplatformv2.azurewebsites.net/";
                //string host = "https://militaryarticulationplatformweb.azurewebsites.net/";
                //string host = GlobalUtil.GetDatabaseSetting("SiteName");

                //string url = $"{host}modules/Notifications/Confirm_o.aspx";
                string url = $"{host}/modules/Notifications/EmailAccess_o.aspx";
                //string url = $"{host}/modules/security/Login.aspx";

                //string url = $"{host}modules/popups/AssignOccupationArticulation.aspx";
                string url_parameters = $"&MessageID={Security.Encrypt(message_id.ToString())}&AceID={Security.Encrypt(username)}&TeamRevd={Security.Encrypt(password)}&ActionTaken={Security.Encrypt(action_taken)}";


                using (SqlConnection connection = new SqlConnection(db_connection))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("GetCriteriaPackage", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("CriteriaPackageID", criteria_package_id);
                    SqlDataReader reader = command.ExecuteReader();
                    //CriteriaPackage += $"<h3><b style='color:#000;'>{subject}</b></h3>";

                    while (reader.Read())
                    {
                        string encryptedCriteria = Security.Encrypt(reader.GetString(0));
                        //CriteriaPackage += $"<label><b>{(string)reader["Course"]}</b></label>";
                        CriteriaPackage += "<table class='styled-table' width='90%'><tbody>";
                        //CriteriaPackage += $"<tr style='background-color:#F7F7F7;'><td width='20%' style='{style_cell}'><div style='display:flex;'><a style='background-color:#76D7C4;{style_button}' href='{url}?Action=" + Security.Encrypt("Approve") + $"{url_parameters}'>Approve</a><a style='background-color:#F7DC6F;{style_button}' href='{url}?Action=" + Security.Encrypt("Return") + $"{url_parameters}'>Return</a><a style='background-color:#F5B7B1;{style_button}' href='{url}?Action=" + Security.Encrypt("Deny") + $"{url_parameters}'>Deny</a></div></td>";

                        if (tookaction)
                        {
                            string style_gray = "#B2B2B2";
                            CriteriaPackage += $"<tr style='background-color:#F7F7F7;'><td width='20%' style='{style_cell}'><div style='display:flex;'><a style='background-color:{style_gray};{style_button}' href='javascript:;'>Approve</a><a style='background-color:{style_gray};{style_button}' href='javascript:;'>Deny</a></div></td>";
                        }
                        else
                        {
                            string style_gray = "#76D7C4";

                            CriteriaPackage += $"<tr style='background-color:#F7F7F7;'><td width='20%' style='{style_cell}'><div style='display:flex;'><a style='background-color:{style_gray};{style_button}' href='{url}?Action=" + Security.Encrypt("Approve") + $"&Criteria={encryptedCriteria}" + $"{url_parameters}'>Approve</a><a style='background-color:#F5B7B1;{style_button}' href='{url}?Action=" + Security.Encrypt("Deny") + $"&Criteria={encryptedCriteria}" + $"{url_parameters}'>Deny</a></div></td>";
                        }

                        CriteriaPackage += $"<td width='20%' style='{style_cell}'>{(string)reader["Course2"]}</td>";

                        string occur = (string)reader["Ocurrences"];
                        //string urlhref = $"{host}/modules/Notifications/Exhibits.aspx?Criteria={reader.GetString(0)}&CriteriaPackageID={criteria_package_id}";
                        string urlhref = $"{host}/modules/Notifications/EmailAccess_o.aspx?Action=" + Security.Encrypt("ViewExhi") + $"&Criteria={reader.GetString(0)}&CriteriaPackageID={criteria_package_id}" + $"{url_parameters}";

                        //string numLink = GetNumberLink(occur, urlhref);
                        //CriteriaPackage += $"<td width='30%' style='{style_cell}'>{numLink}</td>";

                        //CriteriaPackage += $"<td width='10%' style='{style_cell}'><a href='{host}modules/Notifications/Exhibits.aspx?Criteria={reader.GetString(0)}&CriteriaPackageID={criteria_package_id}' style='{style_link}'>View Exhibit</a></td>";

                        //CriteriaPackage += $"<td width='10%' style='{style_cell}'><a href='{urlhref}' style='{style_link}'>View Exhibit</a></td>";

                        //CriteriaPackage += $"<td width='10%' style='{style_cell}'><a href='{url}?Action=" + Security.Encrypt("View") + $"{url_parameters}' style='{style_link}'>View Details</a></td></tr>";

                        CriteriaPackage += $"<td width='10%' style='{style_cell}'><a href='{url}?Action=" + Security.Encrypt("View") + $"&Criteria={encryptedCriteria}" + $"{url_parameters}' style='{style_link}'>View Details</a></td>";
                        CriteriaPackage += $"<td width='10%' style='{style_cell}'><input type='text' name='txtMsgRecipient' style='font-size:12px;'></td></tr>";

                        CriteriaPackage += "</tbody></table>";

                    }
                    reader.Close();

                }
                return CriteriaPackage;
            }
        }
        class Exhibit
        {
            public static string GetTopExhibits(string criteria, string db_connection)
            {
                string sb = "";
                sb += $"<h1>{criteria}</h1>";
                string sql = $"select top(3) ae.ExhibitDisplay from (select distinct AceID, TeamRevd, StartDate, EndDate, Criteria from ACEExhibitCriteria) aec join ACEExhibit ae on aec.AceID = ae.AceID and aec.TeamRevd = ae.TeamRevd and aec.StartDate = ae.StartDate and aec.EndDate = ae.EndDate where trim(aec.Criteria) = trim('{criteria}') order by aec.EndDate desc";
                using (SqlConnection connection = new SqlConnection(db_connection))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(sql, connection);
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        sb += $"{(string)reader["ExhibitDisplay"]}";
                    }
                    reader.Close();
                }
                return sb;
            }
        }
        //class Report
        //{
        //    public static byte[] ToPDF(StringBuilder sb)
        //    {
        //        var style = new StyleSheet();
        //        style.LoadTagStyle("h1", "size", "13px");
        //        style.LoadTagStyle("h2", "size", "13px");
        //        style.LoadTagStyle("body", "size", "11px");
        //        style.LoadTagStyle("span", "size", "11px");
        //        style.LoadTagStyle("p", "size", "11px");
        //        StringReader sr = new StringReader(sb.ToString());
        //        Document pdfDoc = new Document(PageSize.A4, 30f, 30f, 30f, 30f);
        //        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        //        htmlparser.SetStyleSheet(style);
        //        using (MemoryStream memoryStream = new MemoryStream())
        //        {
        //            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);
        //            pdfDoc.Open();

        //            htmlparser.Parse(sr);
        //            pdfDoc.Close();

        //            byte[] bytes = memoryStream.ToArray();
        //            memoryStream.Close();

        //            return bytes;
        //        }
        //    }
        //}

        class Security
        {
            public static string Encrypt(string clearText)
            {
                string EncryptionKey = "MAKV2SPBNI99212";
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6E, 0x20, 0x4D, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        clearText = System.Convert.ToBase64String(ms.ToArray());
                    }
                }
                return clearText;
            }
        }
        protected void rgProgramLearningOutcomes_PreRender(object sender, EventArgs e)
        {
            //remove the refresh event
            if (rgProgramLearningOutcomes.IsExporting)
            {
                foreach (GridFilteringItem item in rgProgramLearningOutcomes.MasterTableView.GetItems(GridItemType.FilteringItem))
                {
                    item.Visible = false;
                }

            }

            //increase with in excel format
            foreach (GridColumn col in rgProgramLearningOutcomes.MasterTableView.RenderColumns)
            {
                if (col.UniqueName == "program_of_study" || col.UniqueName == "degree")
                {
                    col.HeaderStyle.Width = 130;
                }

                if (col.UniqueName == "slo_description")
                {
                    col.HeaderStyle.Width = 200;
                }

                if (col.UniqueName == "slos_order")
                {
                    col.HeaderStyle.Width = 70;
                }
            }

        }

        protected async void rbProcessMajorityRulesAndNotify_Click(object sender, EventArgs e)
        {
            int emails = await EmailProgram.ProcessMajorityRulesAndNotify();
            if (emails != -1)
            {
                if (emails > 0)
                {
                    ShowNotification("Success message!", "Email messages were sent successfully.");
                    RadGrid2.DataBind();
                }
                else
                {
                    ShowNotification("Info message!", "You don't have any pending messages to send.");
                }
            }
            else
            {
                ShowNotification("Error message!", "It was not possible to send the email message. Please contact the system administrator.");
            }
        }

        protected void rgStudentCount_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                RadNumericTextBox rntStudentCount = (RadNumericTextBox)item["StudentHeadCount"].Controls[0];
                rntStudentCount.Style.Add("text-align", "center");
            }
            // Remove the restriction that hides the edit button for previous years
        }
        protected void rgStudentCount_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                var editableItem = ((GridEditableItem)e.Item);
                var studentHeadCountId = editableItem.GetDataKeyValue("StudentHeadCountID");
                var studentHeadCount = (editableItem["StudentHeadCount"].Controls[0] as RadNumericTextBox).Text;
                var currentYear = editableItem.GetDataKeyValue("LookupCatalogYearID");

                if (studentHeadCountId != System.DBNull.Value)
                {
                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        SqlCommand cmd = new SqlCommand("spStudentHeadCount_Update", conn);

                        cmd.CommandType = CommandType.StoredProcedure;

                        conn.Open();

                        cmd.Parameters.AddWithValue("@StudentHeadCountID", (int)studentHeadCountId);
                        cmd.Parameters.AddWithValue("@StudentHeadCount", Int32.Parse(studentHeadCount));
                        int count = cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        SqlCommand cmd = new SqlCommand("spStudentHeadCount_Insert", conn);

                        cmd.CommandType = CommandType.StoredProcedure;

                        conn.Open();

                        cmd.Parameters.AddWithValue("@StudentHeadCount", Int32.Parse(studentHeadCount));
                        cmd.Parameters.AddWithValue("@CatalogYear", (int)currentYear);
                        cmd.Parameters.AddWithValue("@CollegeID", (int)Session["CollegeID"]);
                        int count = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Updating Student count in Grid", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void rgSubjects_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                string subject = (item["subject"].Controls[0] as TextBox)?.Text.Trim();
                string subjectName = (item["subjectname"].Controls[0] as TextBox)?.Text.Trim();
                RadioButtonList rblType = item.FindControl("rblType") as RadioButtonList;

                int isAreaCredit = rblType.SelectedValue == "Area" ? 1 : 0;
                int isElective = rblType.SelectedValue == "Elective" ? 1 : 0;

                if (rblType != null)
                {
                    if (rblType.SelectedValue == "Area")
                    {
                        isAreaCredit = 1;
                        isElective = 0;
                    }
                    else if (rblType.SelectedValue == "Elective")
                    {
                        isAreaCredit = 0;
                        isElective = 1;
                    }
                }



                // Validations

                if (string.IsNullOrWhiteSpace(subject))
                {
                    ShowNotification("Validation Error", "Subject is required.");
                    e.Canceled = true;
                    return;
                }

                if (subject.Length > 10)
                {
                    ShowNotification("Validation Error", "Subject must be 10 characters or less.");
                    e.Canceled = true;
                    return;
                }

                if (!Regex.IsMatch(subject, @"^[A-Za-z0-9]+$"))
                {
                    ShowNotification("Validation Error", "Subject must be alphanumeric with no spaces.");
                    e.Canceled = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(subjectName))
                {
                    ShowNotification("Validation Error", "Subject name is required.");
                    e.Canceled = true;
                    return;
                }

                if (subjectName.Length > 100)
                {
                    ShowNotification("Validation Error", "Subject name must be 100 characters or less.");
                    e.Canceled = true;
                    return;
                }

                // Set insert parameters
                SqlDataSource sql = (SqlDataSource)Page.FindControl("sqlSubjects");
                sql.InsertParameters["isareacredit"].DefaultValue = isAreaCredit.ToString();
                sql.InsertParameters["iselective"].DefaultValue = isElective.ToString();

                sql.UpdateParameters["isareacredit"].DefaultValue = isAreaCredit.ToString();
                sql.UpdateParameters["iselective"].DefaultValue = isElective.ToString();
            }
        }



        public static Control FindControlRecursive(Control root, string id)
        {
            if (root.ID == id) return root;

            foreach (Control c in root.Controls)
            {
                Control t = FindControlRecursive(c, id);
                if (t != null) return t;
            }
            return null;
        }

        public Control FindControlRecursive(string id)
        {
            return FindControlRecursive(this.Page, id);
        }



        protected void RadGrid1_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                GridEditableItem editedItem = e.Item as GridEditableItem;

                int ID = Int32.Parse(editedItem.OwnerTableView.DataKeyValues[editedItem.ItemIndex]["ID"].ToString());

                //VALIDATE IF THERE ARE STUDENT WITH TRANSCRIPT ON BEFAURE UPDATING
                //=========================================================================================
                int transcriptVeterans = getVeteransInDefaultAreaCreditTranscript(ID);

                if (transcriptVeterans > 0)
                {
                    string script = "function f(){$find(\"" + modalTranscriptVeterans.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    e.Canceled = true;
                    return;
                }
                else
                {
                    hfDefaultAreaCreditID.Value = ID.ToString();

                    string script = "function f(){$find(\"" + modalDeleteConfirm.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    e.Canceled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "Deleting Default Arrea EG Global Credits in College Data Grids", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }

        }

        protected void btnDeleteDefaultAreaCreditConfirm_Click(object sender, EventArgs e)
        {
           deleteDefaultAreaCreditCatalogYear(Int32.Parse(hfDefaultAreaCreditID.Value));
        }

        protected void RadGrid1_EditCommand(object sender, GridCommandEventArgs e)
        {
            GridEditableItem editedItem = e.Item as GridEditableItem;
            int ID = Int32.Parse(editedItem.OwnerTableView.DataKeyValues[editedItem.ItemIndex]["ID"].ToString());
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("select  CatalogYearID from DefaultAreaEGCreditCatalogYear where DefaultAreaCreditID=@DefaultAreaCreditID", connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    command.Parameters.AddWithValue("@DefaultAreaCreditID", ID);
                    adapter.SelectCommand = command;
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (RadComboBoxItem item in ((RadComboBox)editedItem["CPLPlanYear"].FindControl("rcbCPLPlanYear")).Items)
                        {
                            if (dt.AsEnumerable().Any(x => x.Field<Int32>("CatalogYearID").ToString() == item.Value))
                            {
                                item.Checked = true;
                            }
                        }
                    }
                }
            }
        }

        private bool deleteDefaultAreaCreditCatalogYear(int ID)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                const string statement = "delete from DefaultAreaEGCreditCatalogYear where DefaultAreaCreditID=@DefaultAreaCreditID";

                using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
                {
                    cmd.Parameters.AddWithValue("@DefaultAreaCreditID", ID);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteScalar();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
        }

        protected void rgCourses_ItemDataBound(object sender, GridItemEventArgs e)
        {
            // INSERT row
            if (e.Item is GridDataInsertItem insertItem)
            {
                var ddlType = (RadComboBox)insertItem.FindControl("rcbType");
                ddlType.SelectedValue = "Area"; // default
                BindSubjectCombo(insertItem, "Area");
                return;
            }

            // EDIT row
            if (e.Item is GridEditableItem editItem && editItem.IsInEditMode)
            {
                var ddlType = (RadComboBox)editItem.FindControl("rcbType");
                if (ddlType != null)
                {
                    ddlType.CausesValidation = false;   // ensure no validation on change
                }
                var data = e.Item.DataItem as DataRowView;
                var rcbType = editItem.FindControl("rcbType") as RadComboBox;
                if (rcbType != null && rcbType.SelectedIndex < 0) // ← only set when not already selected
                {
                    var isArea = (data != null && data["isareacredit"] != DBNull.Value) ? Convert.ToInt32(data["isareacredit"]) : 0;
                    ddlType.SelectedValue = (isArea == 1) ? "Area" : "Elective";
                }
                var subjId = Convert.ToString(data?["subject_id"]);
                var subjText = Convert.ToString(data?["subject"]);

                BindSubjectCombo(editItem, ddlType.SelectedValue, subjId, subjText);
            }
        }



        protected void rcbType_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            var typeCombo = (Telerik.Web.UI.RadComboBox)sender;            // Area/Elective
            var editItem = (Telerik.Web.UI.GridEditableItem)typeCombo.NamingContainer;

            var rcbSubject = (Telerik.Web.UI.RadComboBox)editItem.FindControl("rcbSubject");
            var txtNo = (TextBox)editItem.FindControl("txtCourseNumber");
            var txtTitle = (TextBox)editItem.FindControl("txtCourseTitle");

            // Bound column editor (description)
            TextBox txtDesc = null;
            if (editItem["catalogdescription"].Controls.Count > 0)
                txtDesc = editItem["catalogdescription"].Controls[0] as TextBox;


            // Rebind subjects for the selected type
            BindSubjects(rcbSubject, e.Value);
            rcbSubject.ClearSelection();
            rcbSubject.Text = string.Empty;

            // Make sure fields are “refreshed” after the ajax update
            txtTitle.Text = string.Empty;
            if (txtDesc != null) txtDesc.Text = string.Empty;
            txtNo.Text = string.Equals(e.Value, "Elective", StringComparison.OrdinalIgnoreCase) ? "00" : string.Empty;

            // keep the insert row open
            rgCourses.MasterTableView.IsItemInserted = true;
        }



        private void BindSubjects(Telerik.Web.UI.RadComboBox rcbSubject, string type)
        {
            if (rcbSubject == null) return;

            rcbSubject.Items.Clear();
            rcbSubject.Items.Add(new Telerik.Web.UI.RadComboBoxItem("+ Add New Subject", "NEW"));

            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"
            SELECT subject_id, subject
            FROM dbo.tblSubjects
            WHERE college_id = @CollegeID and subject not in ('GE','MIL','MIL-HES','MIL-PE','MIL-SD','MILSC')
              AND (
                   (@Type = 'Area'     AND ISNULL(isareacredit,0)=1) OR
                   (@Type = 'Elective' AND ISNULL(iselective,0)=1)
                  )
            ORDER BY subject";
                cmd.Parameters.AddWithValue("@CollegeID", Convert.ToInt32(Session["CollegeID"]));
                cmd.Parameters.AddWithValue("@Type", type);

                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        rcbSubject.Items.Add(new Telerik.Web.UI.RadComboBoxItem(
                            r["subject"].ToString(), r["subject_id"].ToString()));
            }
        }




        protected void rgCourses_InsertCommand(object sender, GridCommandEventArgs e)
        {
            Page.Validate("CourseSave");
            if (!Page.IsValid)
            {
                e.Canceled = true;
                rgCourses.MasterTableView.IsItemInserted = true; // keep form open
                rgCourses.Rebind();
                return;
            }

            if (e.Item is Telerik.Web.UI.GridEditFormItem editItem && e.Item.IsInEditMode)
            {
                var btnUpdate = editItem.FindControl("UpdateButton") as Button;
                var btnInsert = editItem.FindControl("PerformInsertButton") as Button;
                var btnCancel = editItem.FindControl("CancelButton") as Button;

                if (btnUpdate != null) btnUpdate.ValidationGroup = "CourseSave";
                if (btnInsert != null) btnInsert.ValidationGroup = "CourseSave";
                if (btnCancel != null) btnCancel.CausesValidation = false;
            }

            var edit = (GridEditableItem)e.Item;

            int collegeId = Convert.ToInt32(Session["CollegeID"] ?? 0);
            int userId = Convert.ToInt32(Session["UserID"] ?? 0);

            // Editors
            var rcbType = (Telerik.Web.UI.RadComboBox)edit.FindControl("rcbType");
            var rcbSubject = (Telerik.Web.UI.RadComboBox)edit.FindControl("rcbSubject");
            var txtSubjectName = rcbSubject;


            string type = rcbType?.SelectedValue ?? "Area";   // "Area" or "Elective"
            int courseType = (type == "Area") ? 2 : 3;        // Area=2, Elective=3

            string subjectIdSelected = rcbSubject?.SelectedValue;
            string subjectCodeTyped = rcbSubject?.Text?.Trim();
            string subjectNameNew = txtSubjectName?.Text?.Trim();

            // if user picked the sentinel, act as if no subject_id is selected
            if (string.Equals(subjectIdSelected, AddNewSubjectValue, StringComparison.Ordinal))
            {
                subjectIdSelected = null;
            }

            // Values from bound columns
            var values = new Hashtable();
            edit.ExtractValues(values);
            string title = (values["course_title"] as string)?.Trim();
            string catalogdescription = (values["catalogdescription"] as string)?.Trim();
            string courseNumber = (values["course_number"] as string)?.Trim();

            // ---- Validations (UI) ----
            if (string.IsNullOrWhiteSpace(title))
            {
                ShowNotification("Validation Error", "Course Title is required.");
                e.Canceled = true;
                return;
            }

            bool noSubjectPickedOrTyped = string.IsNullOrWhiteSpace(subjectIdSelected) && string.IsNullOrWhiteSpace(subjectCodeTyped);
            if (noSubjectPickedOrTyped)
            {
                ShowNotification("Validation Error", "Subject is required.");
                e.Canceled = true;
                return;
            }


            if (string.IsNullOrWhiteSpace(courseNumber))
            {
                ShowNotification("Validation Error", "Subject Number is required for Area courses.");
                e.Canceled = true;
                return;
            }


            // limit Course Number to 10 chars 
            if (!string.IsNullOrEmpty(courseNumber) && courseNumber.Length > 10)
            {
                ShowNotification("Validation Error", "Subject Number must be at most 10 characters.");
                e.Canceled = true;
                return;
            }

            var cs = System.Configuration.ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

            using (var cn = new SqlConnection(cs))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.Transaction = tx;

                    try
                    {
                        // 1) Resolve subject_id (create if typed)
                        int subjectId;

                        bool isNewSubject = string.IsNullOrEmpty(subjectIdSelected) && !string.IsNullOrWhiteSpace(subjectCodeTyped);
                        if (isNewSubject)
                        {
                            if (string.IsNullOrWhiteSpace(subjectNameNew))
                            {
                                ShowNotification("Validation Error", "Subject Name is required when adding a new Subject.");
                                e.Canceled = true;
                                tx.Rollback();
                                return;
                            }

                            cmd.CommandType = CommandType.Text;
                            cmd.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM dbo.tblSubjects WHERE subject=@subject AND college_id=@college_id)
BEGIN
  INSERT INTO dbo.tblSubjects (subject, subjectname, college_id, iselective, isareacredit, default_value, user_id)
  VALUES (@subject, @subjectname, @college_id, @iselective, @isareacredit, 0, @user_id);
END
SELECT subject_id FROM dbo.tblSubjects WHERE subject=@subject AND college_id=@college_id;";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@subject", subjectCodeTyped);
                            cmd.Parameters.AddWithValue("@subjectname", subjectNameNew);
                            cmd.Parameters.AddWithValue("@college_id", collegeId);
                            cmd.Parameters.AddWithValue("@iselective", courseType == 3 ? 1 : 0);
                            cmd.Parameters.AddWithValue("@isareacredit", courseType == 2 ? 1 : 0);
                            cmd.Parameters.AddWithValue("@user_id", userId);

                            subjectId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        else
                        {
                            subjectId = Convert.ToInt32(subjectIdSelected);

                            // If user changed the subject name textbox, update it
                            if (!string.IsNullOrWhiteSpace(subjectNameNew))
                            {
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandText = @"
UPDATE dbo.tblSubjects
SET subjectname = @subjectname
WHERE subject_id = @subject_id AND college_id = @college_id;";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@subjectname", subjectNameNew);
                                cmd.Parameters.AddWithValue("@subject_id", subjectId);
                                cmd.Parameters.AddWithValue("@college_id", collegeId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 2) Pre-check duplicates for the group (unit_id = 4 anchor row)
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = @"
SELECT CASE WHEN EXISTS (
    SELECT 1
    FROM dbo.Course_IssuedForm
    WHERE college_id = @college_id
      AND subject_id  = @subject_id
      AND unit_id     = 4
      AND ( (course_number = @course_number)
            OR (course_number IS NULL AND @course_number IS NULL) )
) THEN 1 ELSE 0 END;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@college_id", collegeId);
                        cmd.Parameters.AddWithValue("@subject_id", subjectId);
                        cmd.Parameters.AddWithValue("@course_number", (object)courseNumber ?? DBNull.Value);

                        bool duplicate = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                        if (duplicate)
                        {
                            // Get printable subject code for the message
                            cmd.CommandText = "SELECT subject FROM dbo.tblSubjects WHERE subject_id=@sid AND college_id=@cid";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@sid", subjectId);
                            cmd.Parameters.AddWithValue("@cid", collegeId);
                            string subjectCode = Convert.ToString(cmd.ExecuteScalar()) ?? "(unknown)";

                            ShowNotification("Validation Error",
                                $"Subject \"{subjectCode}\" with Subject Number \"{(string.IsNullOrEmpty(courseNumber) ? "(blank)" : courseNumber)}\" already exists for this college.");
                            e.Canceled = true;
                            tx.Rollback();
                            return;
                        }

                        // 3) Insert the whole group (57 rows)
                        cmd.Parameters.Clear();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "InsertCourseUnitGroup";

                        cmd.Parameters.Add(new SqlParameter("subject_id", subjectId));
                        cmd.Parameters.Add(new SqlParameter("course_number", (object)courseNumber ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("course_title", title));
                        cmd.Parameters.Add(new SqlParameter("comments", DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("college_id", collegeId));
                        cmd.Parameters.Add(new SqlParameter("author_user_id", userId));
                        cmd.Parameters.Add(new SqlParameter("CatalogDescription", catalogdescription));
                        cmd.Parameters.Add(new SqlParameter("topscode_id", DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("course_type", courseType));

                        try
                        {
                            cmd.ExecuteNonQuery();
                            tx.Commit();
                        }
                        catch (SqlException ex)
                        {
                            tx.Rollback();

                            // Friendly handling for DB-side duplicate guard (THROW 50001) or unique index (2601/2627)
                            if (ex.Number == 50001 || ex.Number == 2601 || ex.Number == 2627)
                            {
                                ShowNotification("Validation Error", ex.Message);
                                e.Canceled = true;
                                edit.Edit = true;   // keep the insert form open
                                return;
                            }

                            throw;
                        }
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }



        protected void rgCourses_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            Page.Validate("CourseSave");
            if (!Page.IsValid)
            {
                e.Canceled = true;
                ((GridEditableItem)e.Item).Edit = true; // keep edit row open
                rgCourses.Rebind();
                return;
            }
            var edit = (GridEditableItem)e.Item;

            

            int outlineId = Convert.ToInt32(edit.GetDataKeyValue("outline_id"));
            int collegeId = Convert.ToInt32(Session["CollegeID"] ?? 0);
            int userId = Convert.ToInt32(Session["UserID"] ?? 0);

            // Editors
            var rcbType = (RadComboBox)edit.FindControl("rcbType");
            var rcbSubject = (RadComboBox)edit.FindControl("rcbSubject");
            var txtSubjectName = rcbSubject;

            string type = rcbType?.SelectedValue ?? "Area";      // "Area" or "Elective"
            int courseType = (type == "Area") ? 2 : 3;           // Area=2, Elective=1

            string subjectIdSelected = rcbSubject?.SelectedValue;
            string subjectCodeTyped = rcbSubject?.Text?.Trim();
            string subjectNameNew = txtSubjectName?.Text?.Trim();

            // Values from bound columns
            var values = new Hashtable();
            edit.ExtractValues(values);
            string title = (values["course_title"] as string)?.Trim();
            string catalogdescription = (values["catalogdescription"] as string)?.Trim();
            string courseNumber = (values["course_number"] as string)?.Trim();

            
            // Area/Elective rule
            //if (courseType == 3) courseNumber = "00";                         // Elective
            //else
            //{
            //    if (courseNumber == "00") courseNumber = null;             // Area
            //    
            //}

            // Limit Course Number
            if (!string.IsNullOrEmpty(courseNumber) && courseNumber.Length > 10)
            { ShowNotification("Validation Error", "Subject Number must be at most 10 characters."); e.Canceled = true; return; }

            var cs = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

            using (var cn = new SqlConnection(cs))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.Transaction = tx;

                    try
                    {
                        // 1) Resolve subject_id (create subject if typed)
                        int subjectId;
                        bool isNewSubject = string.IsNullOrEmpty(subjectIdSelected) && !string.IsNullOrWhiteSpace(subjectCodeTyped);

                        if (isNewSubject)
                        {
                            if (string.IsNullOrWhiteSpace(subjectNameNew))
                            { ShowNotification("Validation Error", "Subject Name is required when adding a new Subject."); e.Canceled = true; tx.Rollback(); return; }

                            cmd.CommandType = CommandType.Text;
                            cmd.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM dbo.tblSubjects WHERE subject=@subject AND college_id=@college_id)
BEGIN
  INSERT INTO dbo.tblSubjects (subject, subjectname, college_id, iselective, isareacredit, default_value, user_id)
  VALUES (@subject, @subjectname, @college_id, @iselective, @isareacredit, 0, @user_id);
END
SELECT subject_id FROM dbo.tblSubjects WHERE subject=@subject AND college_id=@college_id;";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@subject", subjectCodeTyped);
                            cmd.Parameters.AddWithValue("@subjectname", subjectNameNew);
                            cmd.Parameters.AddWithValue("@college_id", collegeId);
                            cmd.Parameters.AddWithValue("@iselective", courseType == 3 ? 1 : 0);
                            cmd.Parameters.AddWithValue("@isareacredit", courseType == 2 ? 1 : 0);
                            cmd.Parameters.AddWithValue("@user_id", userId);

                            subjectId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        else
                        {
                            subjectId = Convert.ToInt32(subjectIdSelected);

                            if (!string.IsNullOrWhiteSpace(subjectNameNew))
                            {
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandText = @"
                                    UPDATE dbo.tblSubjects
                                    SET subjectname = @subjectname
                                    WHERE subject_id = @subject_id AND college_id = @college_id;";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@subjectname", subjectNameNew);
                                cmd.Parameters.AddWithValue("@subject_id", subjectId);
                                cmd.Parameters.AddWithValue("@college_id", collegeId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 2) Find the *anchor* row for this group: outline_id of unit_id = 4
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = @"
                            SELECT ci2.outline_id
                            FROM   dbo.Course_IssuedForm ci
                            JOIN   dbo.Course_IssuedForm ci2
                                   ON ci2.college_id = ci.college_id
                                  AND ci2.subject_id = ci.subject_id
                                  AND ( (ci2.course_number = ci.course_number)
                                        OR (ci2.course_number IS NULL AND ci.course_number IS NULL) )
                            WHERE  ci.outline_id = @outline_id
                              AND  ci2.unit_id    = 4;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@outline_id", outlineId);

                        object outlineIdUnit4Obj = cmd.ExecuteScalar();
                        if (outlineIdUnit4Obj == null)
                        { tx.Rollback(); ShowNotification("Error", "Could not find the unit_id = 4 row for this course group."); e.Canceled = true; return; }
                        int outlineIdUnit4 = Convert.ToInt32(outlineIdUnit4Obj);

                        // 2b) Get this group's IssuedFormID (use it as the real group key)
                        cmd.CommandText = "SELECT IssuedFormID FROM dbo.Course_IssuedForm WHERE outline_id=@oid AND unit_id=4;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@oid", outlineIdUnit4);
                        object ifidObj = cmd.ExecuteScalar();
                        if (ifidObj == null)
                        { tx.Rollback(); ShowNotification("Error", "Anchor IssuedFormID not found."); e.Canceled = true; return; }
                        int anchorIFID = Convert.ToInt32(ifidObj);

                        // 3) Pre-check duplicate against *other* groups (exclude this IssuedFormID)
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = @"
                        SELECT CASE WHEN EXISTS (
                          SELECT 1
                          FROM dbo.Course_IssuedForm
                          WHERE college_id = @college_id
                            AND unit_id    = 4
                            AND subject_id = @subject_id
                            AND ( (course_number = @course_number)
                                  OR (course_number IS NULL AND @course_number IS NULL) )
                            AND IssuedFormID <> @anchor_ifid
                        ) THEN 1 ELSE 0 END;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@college_id", collegeId);
                        cmd.Parameters.AddWithValue("@subject_id", subjectId);
                        cmd.Parameters.AddWithValue("@course_number", (object)courseNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@anchor_ifid", anchorIFID);

                        bool duplicate = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                        if (duplicate)
                        {
                            cmd.CommandText = "SELECT subject FROM dbo.tblSubjects WHERE subject_id=@sid AND college_id=@cid;";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@sid", subjectId);
                            cmd.Parameters.AddWithValue("@cid", collegeId);
                            string subjectCode = Convert.ToString(cmd.ExecuteScalar()) ?? "(unknown)";

                            ShowNotification("Validation Error",
                                $"Subject \"{subjectCode}\" with Subject Number \"{(string.IsNullOrEmpty(courseNumber) ? "(blank)" : courseNumber)}\" already exists for this college.");
                            e.Canceled = true;
                            tx.Rollback();
                            edit.Edit = true;
                            return;
                        }

                        // 4) Update the whole group (SP anchored on unit_id=4; SP updates by IssuedFormID internally)
                        try
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "dbo.UpdateCourseUnitGroup";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@outline_id_unit4", outlineIdUnit4);
                            cmd.Parameters.AddWithValue("@subject_id", subjectId);
                            cmd.Parameters.AddWithValue("@course_number", (object)courseNumber ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@course_title", title);
                            cmd.Parameters.AddWithValue("@comments", DBNull.Value);
                            cmd.Parameters.AddWithValue("@CatalogDescription", catalogdescription);
                            cmd.Parameters.AddWithValue("@topscode_id", DBNull.Value);
                            cmd.Parameters.AddWithValue("@course_type", courseType);

                            cmd.ExecuteNonQuery();
                            tx.Commit();
                        }
                        catch (SqlException ex)
                        {
                            tx.Rollback();
                            if (ex.Number == 50001 || ex.Number == 2601 || ex.Number == 2627)
                            { ShowNotification("Validation Error", ex.Message); e.Canceled = true; edit.Edit = true; return; }
                            throw;
                        }
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }



        protected void rgCourses_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            var item = (GridDataItem)e.Item;

            int outlineId = Convert.ToInt32(item.GetDataKeyValue("outline_id"));
            int collegeId = Convert.ToInt32(Session["CollegeID"] ?? 0);

            var cs = ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString;

            try
            {
                using (var cn = new SqlConnection(cs))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    using (var cmd = cn.CreateCommand())
                    {
                        cmd.Transaction = tx;

                        // 1) Find outline_id of the unit_id = 4 row in the same group as the clicked row
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = @"
SELECT ci2.outline_id
FROM   dbo.Course_IssuedForm ci
JOIN   dbo.Course_IssuedForm ci2
       ON ci2.college_id = ci.college_id
      AND ci2.subject_id = ci.subject_id
      AND ((ci2.course_number = ci.course_number)
           OR (ci2.course_number IS NULL AND ci.course_number IS NULL))
WHERE  ci.outline_id = @outline_id
  AND  ci2.unit_id = 4;";

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@outline_id", outlineId);

                        var outlineIdUnit4Obj = cmd.ExecuteScalar();
                        if (outlineIdUnit4Obj == null)
                        {
                            tx.Rollback();
                            throw new ApplicationException("Could not find the unit_id = 4 row for this course group.");
                        }
                        int outlineIdUnit4 = Convert.ToInt32(outlineIdUnit4Obj);

                        // 2) Delete the entire group (properties, courses, maybe subject)
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.DeleteCourseUnitGroup";
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add(new SqlParameter("@outline_id_unit4", outlineIdUnit4));

                        cmd.ExecuteNonQuery();

                        tx.Commit();
                    }
                }
            }
            catch (SqlException)
            {
                e.Canceled = true;
            }

            rgCourses.Rebind();
        }


        protected void rcbCPLPlanYear_DataBound(object sender, EventArgs e)
        {
            var combo = (Telerik.Web.UI.RadComboBox)sender;

            // Evitar que se duplique al hacer postback
            if (combo.FindItemByValue("0") == null)
            {
                var selectAllItem = new Telerik.Web.UI.RadComboBoxItem("Select All Years", "0");
                combo.Items.Insert(0, selectAllItem);
            }
        }

        private int getVeteransInDefaultAreaCreditCatalogYear(int DefaultAreaCreditID, int CatalogYearID)
        {
            int result = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                const string statement = "select COUNT(*) from Veteran A INNER JOIN ElegibleCredits B ON B.VeteranID=A.id where  A.serviceid=1 and B.DefaultAreaEGlobalCreditID=@DefaultAreaCreditID and A.CATALOGYEAR=@CatalogYearID";


                using (SqlCommand command = new SqlCommand(statement, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    command.Parameters.AddWithValue("@DefaultAreaCreditID", DefaultAreaCreditID);
                    command.Parameters.AddWithValue("@CatalogYearID", CatalogYearID);
                    try
                    {
                        System.Data.DataTable dt = new System.Data.DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            result = Int32.Parse(dt.Rows[0].ItemArray[0].ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
            return result;
        }

        private bool deleteDefaultAreaCreditsInEligibleCredits(int defaultAreaEGlobalCreditID, List<int> listCatalogYearID)
        {
            string listCatalogYearIDToDelete = "";
            foreach (var item in listCatalogYearID)
            {
                listCatalogYearIDToDelete += item.ToString() + ",";
            }

            listCatalogYearIDToDelete = listCatalogYearIDToDelete.TrimEnd(',');

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                const string statement = "DELETE a FROM ElegibleCredits a INNER JOIN Veteran b ON b.id = a.VeteranID WHERE a.DefaultAreaEGlobalCreditID = @defaultAreaEGlobalCreditID AND a.CatalogYearID IN (@listCatalogYearID) AND b.ServiceID = 1 and isnull(transcr_credit,0)=0;";

                using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
                {
                    cmd.Parameters.AddWithValue("@DefaultAreaCreditID", defaultAreaEGlobalCreditID);
                    cmd.Parameters.AddWithValue("@listCatalogYearID", listCatalogYearIDToDelete);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteScalar();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
        }

        private int getVeteransInDefaultAreaCreditTranscript(int DefaultAreaCreditID)
        {
            int result = 0;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                const string statement = "select COUNT(*) from Veteran A INNER JOIN ElegibleCredits B ON B.VeteranID=A.id where  A.serviceid=1 and B.DefaultAreaEGlobalCreditID=@DefaultAreaCreditID and transcr_credit=1";


                using (SqlCommand command = new SqlCommand(statement, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    command.Parameters.AddWithValue("@DefaultAreaCreditID", DefaultAreaCreditID);
                    try
                    {
                        System.Data.DataTable dt = new System.Data.DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            result = Int32.Parse(dt.Rows[0].ItemArray[0].ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
            return result;
        }

        private class PreviousCatalogYear
        {
            public int ID { get; set; }
            public bool selected { get; set; }
        };

        private DataTable GetSubjectsByType(string type)
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            using (var cmd = new SqlCommand(@"
        SELECT subject_id, subject, subjectname
        FROM dbo.tblSubjects
        WHERE college_id = @CollegeID AND subject not in ('GE','MIL','MIL-HES','MIL-PE','MIL-SD','MILSC')
          AND (
                (@Type = 'Area'     AND ISNULL(IsAreaCredit,0) = 1)
             OR (@Type = 'Elective' AND ISNULL(IsElective,0)  = 1)
          )
        ORDER BY subject;", cn))
            {
                cmd.Parameters.AddWithValue("@CollegeID", (int)Session["CollegeID"]);
                cmd.Parameters.AddWithValue("@Type", type ?? "Area");
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }


        private void BindSubjectCombo(GridEditableItem editItem, string type, string selectedSubjectId = null, string selectedSubjectText = null)
        {
            var rcbSub = (RadComboBox)editItem.FindControl("rcbSubject");
            rcbSub.DataSource = GetSubjectsByType(type);
            rcbSub.DataBind();


            if (!string.IsNullOrEmpty(selectedSubjectId))
            {
                rcbSub.SelectedValue = selectedSubjectId;
                if (!string.IsNullOrEmpty(selectedSubjectText))
                    rcbSub.Text = selectedSubjectText;
            }
            else
            {
                // clear any previous selection if type changed
                rcbSub.ClearSelection();
                rcbSub.Text = string.Empty;
            }
        }

        protected void rcbSubject_ItemDataBound(object sender, Telerik.Web.UI.RadComboBoxItemEventArgs e)
        {
            var row = e.Item.DataItem as DataRowView;
            if (row == null) return;

            object nameObj = null;
            if (row.Row.Table.Columns.Contains("subjectname"))
                nameObj = row["subjectname"];

            e.Item.Attributes["subjectname"] = Convert.ToString(nameObj ?? "");
        }

        protected void rcbCPLPlanYearValidator_ServerValidate(object source, ServerValidateEventArgs args)
        {
            // Verifica que el validador esté dentro de un GridEditableItem
            CustomValidator validator = (CustomValidator)source;
            GridEditableItem editedItem = (GridEditableItem)validator.NamingContainer;

            // Encuentra el RadComboBox dentro del item
            RadComboBox ddCPLPlanYear = editedItem.FindControl("rcbCPLPlanYear") as RadComboBox;

            if (ddCPLPlanYear != null)
            {
                // Aquí validas según SelectedValue o Text, dependiendo de cómo esté configurado
                string selectedText = ddCPLPlanYear.Text.Trim();

                args.IsValid = selectedText != "Select CPL Plan Year(s)";
            }
            else
            {
                // Si no se encuentra el combo, lo consideramos inválido
                args.IsValid = false;
            }
        }

        protected void rcbCourses_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RadComboBox rcbCourses = (RadComboBox)sender;
            GridEditableItem editedItem = (GridEditableItem)rcbCourses.NamingContainer;

            RadComboBoxItem selectedItem = rcbCourses.SelectedItem;

            if (selectedItem != null)
            {

                string unitText = selectedItem.Attributes["unit"];

                RadComboBox rcbMaxUnit = (RadComboBox)editedItem.FindControl("rcbMaxUnit");


                if (!string.IsNullOrEmpty(unitText))
                {
                    if (rcbMaxUnit != null)
                    {
                        if (rcbMaxUnit.Items.Count == 0)
                        {
                            rcbMaxUnit.DataBind(); 
                        }

                        if (unitText.Trim() != "0")
                        {
                            setValuesToUnitCombobox(rcbMaxUnit, unitText, false);
                        }
                        else
                        {
                            setValuesToUnitCombobox(rcbMaxUnit, "Select Unit", true);
                        }
                    }
                }
                else
                {
                    setValuesToUnitCombobox(rcbMaxUnit, "Select Unit", true);
                }
            }
        }


        private void setValuesToUnitCombobox(RadComboBox rcbMaxUnit, string unitText, bool status)
        {
            RadComboBoxItem itemToSelect = rcbMaxUnit.Items
            .OfType<RadComboBoxItem>()
                         .FirstOrDefault(i => i.Text == unitText);

            if (itemToSelect != null)
            {
                rcbMaxUnit.ClearSelection();
                itemToSelect.Selected = true;
            }

            rcbMaxUnit.Enabled = status;
        }

        protected void rgCourses_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            var editItem = e.Item as Telerik.Web.UI.GridEditableItem;
            if (editItem == null || !editItem.IsInEditMode) return;

            // keep your existing Insert/Update validation wiring...

            // ensure Type change updates the edit controls
            var typeCombo = editItem.FindControl("rcbType") as Telerik.Web.UI.RadComboBox;
            var subject = editItem.FindControl("rcbSubject") as Telerik.Web.UI.RadComboBox;
            var no = editItem.FindControl("txtCourseNumber") as TextBox;
            var title = editItem.FindControl("txtCourseTitle") as TextBox;

            var ram = Telerik.Web.UI.RadAjaxManager.GetCurrent(Page);
            if (ram != null && typeCombo != null)
            {
                if (subject != null) ram.AjaxSettings.AddAjaxSetting(typeCombo, subject);
                if (no != null) ram.AjaxSettings.AddAjaxSetting(typeCombo, no);
                if (title != null) ram.AjaxSettings.AddAjaxSetting(typeCombo, title);
                ram.AjaxSettings.AddAjaxSetting(typeCombo, rgCourses); // safety: keeps row in insert mode
            }

            // belt & suspenders: make sure Type never triggers validation
            if (typeCombo != null) typeCombo.CausesValidation = false;

            // 🔹 NEW: disable Insert button until Title is filled
            // keep the button enabled so it's rendered as a clickable element
            var insertBtn = editItem.FindControl("PerformInsertButton") as Button;
            

            if (insertBtn != null)
            {
                insertBtn.Enabled = true; // IMPORTANT: let Telerik render it as a real clickable control
                title.Attributes["onkeyup"] = "toggleInsertButton(this, '" + insertBtn.ClientID + "');";
                no.Attributes["onkeyup"] = "toggleInsertButton(this, '" + insertBtn.ClientID + "');";

                // set initial state on load (in case Title starts empty)
                ScriptManager.RegisterStartupScript(
                    Page, Page.GetType(), "initToggleInsert_" + insertBtn.ClientID,
                    "toggleInsertButton(document.getElementById('" + title.ClientID + "'), '" + insertBtn.ClientID + "');",
                    true
                );

                ScriptManager.RegisterStartupScript(
                    Page, Page.GetType(), "initToggleInsert_" + insertBtn.ClientID,
                    "toggleInsertButton(document.getElementById('" + no.ClientID + "'), '" + insertBtn.ClientID + "');",
                    true
                );
            }
        }








    }
}
