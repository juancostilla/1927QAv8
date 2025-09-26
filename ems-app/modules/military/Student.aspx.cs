using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using ITPI.JSTranscriptPDFReader.AzureComputerVision;
using Color = System.Drawing.Color;
using RadGrid = Telerik.Web.UI.RadGrid;
using RadLabel = Telerik.Web.UI.RadLabel;
using System.Web.UI.HtmlControls;
using ems_app.Common.infrastructure;
using System.Diagnostics;
using System.Text;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using System.Web;
using System.Globalization;
using DocumentFormat.OpenXml.Bibliography;
using ems_app.Controllers;

namespace ems_app.modules.military
{
    public partial class Student : System.Web.UI.Page
    {
        NORCODataContext norco_db = new NORCODataContext();
        public bool exists { get; set; } = false;
        protected const string ValidationErrorMessageForErrorsDisplayedOnScreen = "Unable to save student information. Please correct errors and click SAVE.";
        protected const string ValidationErrorMessageClickSaveToView = "Unable to save student information. Please click SAVE to view errors.";
        static int _MenuID = 64;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    var ActionTaken = Session["ActionTakenCplProcess"] == null ? "" : Session["ActionTakenCplProcess"].ToString();

                    string veteranID = ActionTaken == "StudentProfile" ? Session["VeteranID"].ToString() : DecryptVetID_SI(Request["VeteranID"].ToString());

                    bool hasEnhancedAccess = HasEnhancedAccess();

                    bool isReadOnly = Session["RoleName"] != null &&
                                 (Session["RoleName"].ToString() == "Faculty" ||
                                  Session["RoleName"].ToString() == "Articulation Officer") &&
                                 !hasEnhancedAccess;

                    if (isReadOnly)
                    {
                        Response.Redirect("~/modules/dashboard/default.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }

                    if (IsVeteranCollegeIDMatchingCurrentCollegeID(veteranID, Session["CollegeID"].ToString()) || veteranID == "0")
                    {
                        togglePanels(false);
                        hfCollegeID.Value = Session["CollegeID"].ToString();
                        hfUserID.Value = Session["UserID"].ToString();
                        // Initialize the state of the upload button based on the checkbox state
                        confirmCheckbox.Checked = false;
                        rauDocuments.Enabled = false;
                        //radTextBoxNotes.Text = "";
                        if (veteranID == null || veteranID == "0")
                        {
                            hfVeteranID.Value = "";
                            btnNewStudent.Text = "Save to Proceed";
                            btnNewStudent.ToolTip = "Must fill required student information to move forward.";

                            int result = 0;
                            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                SqlCommand cmd = connection.CreateCommand();
                                connection.Open();
                                try
                                {
                                    cmd.CommandText = "SELECT ID FROM LookupCatalogYear WHERE GETDATE() > StartDate AND GETDATE() < EndDate";
                                    result = ((int)cmd.ExecuteScalar());
                                }
                                finally
                                {
                                    connection.Close();
                                }
                            }

                            ddlCatalogYear.SelectedValue = result.ToString();
                            student_status_section.Visible = false;
                        }
                        else
                        {
                            togglePanels(true);
                            hfVeteranID.Value = veteranID;
                            GetStudent(hfVeteranID.Value);
                            student_status_section.Visible = true;
                            GetStatusStudent();
                        }
                        //hfRowColor.Value = Color.LightYellow.Name;                    
                    }
                    else
                    {
                        //Response.Redirect("~/modules/dashboard/Default.aspx", false);
                        Response.Redirect("~/modules/military/StudentList.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();

                    }

                    if (IsPotentialDuplicate())
                    {
                        showDuplicateStudentPopup();
                    }


                    Logger.LogException(null,
                             "Access detected",
                             "Student ID:" + hfVeteranID.Value,
                             4,
                             _MenuID,
                             Int32.Parse(Session["UserID"].ToString()),
                             null,
                             null);
                }

                // default custom validator for student information to visible; it will be hidden if page is manually being saved
                cvStudentInformation.Visible = true;
                // set default error message for student information custom validator
                cvStudentInformation.ErrorMessage = ValidationErrorMessageForErrorsDisplayedOnScreen;
                hfSaveClicked.Value = "0";

            }
            catch (Exception ex)
            {
                Logger.LogException_Page(ex, "loading Student Page", Logger.GetStandardErrorMessageEnding().ToString(), Response, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
            finally
            {
                Session.Remove("VeteranID");
                HttpCookie cookie = new HttpCookie("VeteranID");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);

                Session.Remove("ActionTaken");
                HttpCookie cookieActionTaken = new HttpCookie("ActionTaken");
                cookieActionTaken.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookieActionTaken);
            }
        }

        protected void modalNotesPreRender(object sender, EventArgs e)
        {
            int remainingCharacters = txtNotes2.MaxLength - txtNotes2.Text.Length;
            lblModalNotesCharCount.Text = remainingCharacters + "/" + txtNotes2.MaxLength + " Characters Remain";
        }

        private static bool IsVeteranCollegeIDMatchingCurrentCollegeID(string veteranID, string collegeID)
        {

            int result = 0;
            bool res = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = "SELECT ISNULL((SELECT CollegeID FROM Veteran WHERE id = @VeteranID), 0) AS CollegeID";
                    cmd.Parameters.AddWithValue("@VeteranID", Convert.ToInt32(veteranID));
                    result = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }
            }
            if (result == Convert.ToInt32(collegeID))
            {
                res = true;
            }
            return res;

        }
        private static string EncryptVetID_SI(string veteranID)
        {
            string cipherVetID = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("Encrypt_VeteranID_Student_Intake", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("inputText", veteranID);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    cipherVetID = (string)reader["Encrypted"];
                }
                finally
                {
                    connection.Close();
                }
            }
            return cipherVetID;
        }
        private static string DecryptVetID_SI(string encVetID)
        {
            string cipherVetID = "";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("Decryt_VeteranID_Student_Intake", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("inputText", encVetID);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    cipherVetID = (string)reader["Decrypted"];
                }
                finally
                {
                    connection.Close();
                }
            }
            return cipherVetID;
        }
        // this event will fire after the events for controls on the page have fired. 
        protected void Page_PreRender(object sender, EventArgs e)
        {
            // #1253 - if the form has changes, and is not being manually saved (cvStudentInformation will be hidden in that case), auto-save the student
            if (hfHasChanges.Value == "1" && hfSaveClicked.Value == "0" && hfDisplayingValidationPopup.Value == "0")
            {
                AutoSaveStudent();
            }
            if (hfSaveClicked.Value == "0" && hfDisplayingValidationPopup.Value == "1")
            {
                hfDisplayingValidationPopup.Value = "0";
            }
            // Ensures that the notifications are updated when the page is loaded
            rlvNotifications.Rebind();
            rgMilitaryCredits.Rebind();

            if (Session["Saved"] != null)
            {
                if ((bool)Session["Saved"] == true)
                {
                    rnSaveToast.Text = "Saved successfully";
                    rnSaveToast.Visible = true;
                }
                Session.Remove("Saved");
            }
            else
            {
                rnSaveToast.Visible = false;
                Session.Remove("Saved");
            }
        }

        public void togglePanels(bool enable)
        {
            pnlStudentDocuments.Enabled = enable;
            pnlStudentSummary.Enabled = enable;
            pnlMilitaryCredits.Enabled = enable;
        }

        private void RemoveCssClass(HtmlGenericControl control, string classToRemove)
        {
            string currentClasses = control.Attributes["class"];

            if (!String.IsNullOrEmpty(currentClasses))
            {
                List<string> classList = currentClasses.Split(' ').ToList();
                classList.Remove(classToRemove);
                control.Attributes["class"] = String.Join(" ", classList);
            }
        }

        #region STUDENT STATUS INFORMATION
        private void IsInvalidPDF()
        {
            divCPLDoc.Style.Add("color", "orange");
            divCPLDoc.Style.Add("padding-top", "10px");
            RemoveCssClass(divCPLDoc, "fa-check-circle");
            RemoveCssClass(CPLIcon, "fa-check-circle");
            CPLIcon.Attributes.Add("class", "fa-solid fa-triangle-exclamation fa-2xl");
            CPLIcon.Attributes.Add("title", "This JST is not the original version from jst.doded.mil. Please review the eligible credits and add any missing credit recommendations manually, or upload an original JST");
        }
        private void GetStatusStudent()
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand command = new SqlCommand("GetStudentStatus", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@collegeid", hfCollegeID.Value);
                    command.Parameters.AddWithValue("@id", hfVeteranID.Value);
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;

                    connection.Open();

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];
                        if (dt.Rows[0].ItemArray[0].ToString().Trim() == "1")
                        {
                            hfCPLDoc.Value = "1";
                            divCPLDoc.Style.Add("color", "green");
                            divCPLDoc.Attributes.Add("title", "CPL documents successfully verified");
                        }
                        else
                        {
                            // Needs further review
                            hfCPLDoc.Value = "0";
                            if (dt.Rows[0].ItemArray[17].ToString() == "True")
                            {
                                divCPLDoc.Style.Add("color", "orange");
                                divCPLDoc.Attributes.Add("title", "This JST from the Marine Corps includes multiple ranks. Please verify your student's rank on their JST and review the credit recommendations in the student profile to ensure CPL is properly awarded based on rank");
                            }
                            else
                            {
                                //Is Invalid PDF
                                if (dt.Rows[0].ItemArray[16].ToString() == "False")
                                {
                                    IsInvalidPDF();
                                    divCPLDoc.Attributes.Add("title", "This JST is not the original version from jst.doded.mil. Please review the eligible credits and add any missing credit recommendations manually, or upload an original JST");
                                }
                                else
                                {
                                    divCPLDoc.Style.Remove("color");
                                    divCPLDoc.Attributes.Add("title", "CPL documents not verified");
                                }
                            }
                        }

                        rlDocUpload.Text = dt.Rows[0].ItemArray[1].ToString();

                        if (dt.Rows[0].ItemArray[2].ToString().Trim() == "1")
                        {
                            hEdPlan.Value = "1";
                            divEdPlan.Style.Add("color", "green");
                        }
                        else
                        {
                            hEdPlan.Value = "0";
                            divEdPlan.Style.Remove("color");
                        }
                        rlEdPlan.Text = dt.Rows[0].ItemArray[3].ToString();

                        if (dt.Rows[0].ItemArray[4].ToString().Trim() == "1")
                        {
                            hGlobalCR.Value = "1";
                            divGlobalCR.Style.Add("color", "green");
                        }
                        else
                        {
                            hGlobalCR.Value = "0";
                            divGlobalCR.Style.Remove("color");
                        }
                        rlGlobalCR.Text = dt.Rows[0].ItemArray[5].ToString();

                        if (dt.Rows[0].ItemArray[6].ToString().Trim() == "1")
                        {
                            hAnalysis.Value = "1";
                            divAnalysis.Style.Add("color", "green");
                        }
                        else
                        {
                            hAnalysis.Value = "0";
                            divAnalysis.Style.Remove("color");
                        }
                        rlAnalysis.Text = dt.Rows[0].ItemArray[7].ToString();

                        if (dt.Rows[0].ItemArray[8].ToString().Trim() == "1")
                        {
                            hApplied.Value = "1";
                            divApplied.Style.Add("color", "green");
                        }
                        else
                        {
                            hApplied.Value = "0";
                            divApplied.Style.Remove("color");
                        }
                        rlApplied.Text = dt.Rows[0].ItemArray[9].ToString();

                        if (dt.Rows[0].ItemArray[10].ToString().Trim() == "1")
                        {
                            hCounselor.Value = "1";
                            divCounselor.Style.Add("color", "green");
                        }
                        else
                        {
                            hCounselor.Value = "0";
                            divCounselor.Style.Remove("color");
                        }
                        rlCounselor.Text = dt.Rows[0].ItemArray[11].ToString();

                        if (dt.Rows[0].ItemArray[12].ToString().Trim() == "1")
                        {
                            hStudent.Value = "1";
                            divStudent.Style.Add("color", "green");
                        }
                        else
                        {
                            hStudent.Value = "0";
                            divStudent.Style.Remove("color");
                        }
                        rlStudent.Text = dt.Rows[0].ItemArray[13].ToString();

                        if (dt.Rows[0].ItemArray[14].ToString().Trim() == "1")
                        {
                            hTranscribed.Value = "1";
                            divTranscribed.Style.Add("color", "green");
                        }
                        else
                        {
                            hTranscribed.Value = "0";
                            divTranscribed.Style.Remove("color");
                        }
                        rlTranscribed.Text = dt.Rows[0].ItemArray[15].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "getting Student Status", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }


        protected void btnEdPlan_Click(object sender, EventArgs e)
        {
            if (hEdPlan.Value == "0")
            {
                UpdateStudentStatus(2, 1);
                hEdPlan.Value = "1";
                divEdPlan.Style.Add("color", "green");
            }
            else
            {
                UpdateStudentStatus(2, 0);
                hEdPlan.Value = "0";
                divEdPlan.Style.Remove("color");
            }
        }
        protected void btnGlobalCR_Click(object sender, EventArgs e)
        {
            if (hGlobalCR.Value == "0")
            {
                UpdateStudentStatus(3, 1);
                hGlobalCR.Value = "1";
                divGlobalCR.Style.Add("color", "green");
            }
            else
            {
                UpdateStudentStatus(3, 0);
                hGlobalCR.Value = "0";
                divGlobalCR.Style.Remove("color");
            }
        }
        protected void btnAnalysis_Click(object sender, EventArgs e)
        {
            if (hAnalysis.Value == "0")

            {
                UpdateStudentStatus(4, 1);
                hAnalysis.Value = "1";
                divAnalysis.Style.Add("color", "green");
            }
            else
            {
                UpdateStudentStatus(4, 0);
                hAnalysis.Value = "0";
                divAnalysis.Style.Remove("color");
            }
        }
        protected void btnApplied_Click(object sender, EventArgs e)
        {
            if (hApplied.Value == "0")
            {
                UpdateStudentStatus(5, 1);
                hApplied.Value = "1";
                divApplied.Style.Add("color", "green");
            }
            else
            {
                UpdateStudentStatus(5, 0);
                hApplied.Value = "0";
                divApplied.Style.Remove("color");
            }
        }
        protected void btnCounselor_Click(object sender, EventArgs e)
        {
            if (hCounselor.Value == "0")
            {
                UpdateStudentStatus(6, 1);
                hCounselor.Value = "1";
                divCounselor.Style.Add("color", "green");
            }
            else
            {
                UpdateStudentStatus(6, 0);
                hCounselor.Value = "0";
                divCounselor.Style.Remove("color");
            }
        }
        protected void btnStudent_Click(object sender, EventArgs e)
        {
            if (hStudent.Value == "0")
            {
                UpdateStudentStatus(7, 1);
                hStudent.Value = "1";
                divStudent.Style.Add("color", "green");
            }
            else
            {
                UpdateStudentStatus(7, 0);
                hStudent.Value = "0";
                divStudent.Style.Remove("color");
            }
        }
        protected void btnTranscribed_Click(object sender, EventArgs e)
        {
            string toastStatus = "";
            if (hTranscribed.Value == "0")
            {
                UpdateStudentStatus(8, 1);
                hTranscribed.Value = "1";
                divTranscribed.Style.Add("color", "green");
                toastStatus = "showSuccessToast_Process()";
            }
            else
            {
                UpdateStudentStatus(8, 0);
                hTranscribed.Value = "0";
                divTranscribed.Style.Remove("color");
                toastStatus = "showCancelToast_Process()";
            }
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "OpenToast", toastStatus, true);

            rgMilitaryCredits.DataBind();
        }
        private void UpdateStudentStatus(int nroStatus, int swStatus)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UpdateStudentStatus", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@collegeid", hfCollegeID.Value);
                        cmd.Parameters.AddWithValue("@nroStatus", nroStatus);
                        cmd.Parameters.AddWithValue("@swStatus", swStatus);
                        cmd.Parameters.AddWithValue("@upd_user", hfUserID.Value);
                        cmd.Parameters.AddWithValue("@ID", hfVeteranID.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                GetStatusStudent();
                rgMilitaryCredits.DataBind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating Student Status", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        #endregion

        #region STUDENT INFORMATION
        private void GetStudent(string id)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    //Information veteran
                    using (SqlCommand command = new SqlCommand("SELECT V.[FirstName],V.[MiddleName],V.[LastName],V.[StudentID],V.[MobilePhone],V.[Email],V.[ServiceID],V.[OriginID],V.[CPLStatusID],V.[TransferDestination],V.[StudentPlanNotes], V.[OptOut], CAST(CASE WHEN EXISTS(SELECT 1 FROM VeteranCreditRecommendations vcr WHERE vcr.VeteranId = v.id AND (vcr.CreditRecommendation LIKE '%SSGT%' OR vcr.CreditRecommendation LIKE '%GYSGT%' OR vcr.CreditRecommendation LIKE '%MSGT%' OR vcr.CreditRecommendation LIKE '%MGYSGT%')) THEN 1 ELSE 0 END AS BIT) AS NeedsFurtherReview, V.IsValidPdfFormat, V.CatalogYear, V.PotentialStudent, isnull(V.IsTestStudent, 0) as IsTestStudent FROM [dbo].[Veteran] V WHERE [id] = '" + id + "'", connection))
                    {
                        command.Parameters.AddWithValue("@VeteranID", id);
                        SqlDataAdapter adapter = new SqlDataAdapter();
                        adapter.SelectCommand = command;
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            txtFirstName.Text = dt.Rows[0].ItemArray[0].ToString().Trim();
                            hfFirstName.Value = txtFirstName.Text;
                            //txtMiddleName.Text = dt.Rows[0].ItemArray[1].ToString().Trim();
                            //hfMiddleName.Value = txtMiddleName.Text;
                            txtLastName.Text = dt.Rows[0].ItemArray[2].ToString().Trim();
                            hfLastName.Value = txtLastName.Text;
                            txtID.Text = dt.Rows[0].ItemArray[3].ToString().Trim();
                            hfidn.Value = txtID.Text;
                            txtPhone.Text = dt.Rows[0].ItemArray[4].ToString().Trim();
                            txtEmail.Text = dt.Rows[0].ItemArray[5].ToString().Trim();
                            hfEmail.Value = txtEmail.Text;
                            if (dt.Rows[0].ItemArray[6].ToString() != "")
                            {
                                ddlBranch.SelectedValue = dt.Rows[0].ItemArray[6].ToString().Trim();
                            }
                            if (dt.Rows[0].ItemArray[14].ToString() != "")
                            {
                                ddlCatalogYear.SelectedValue = dt.Rows[0].ItemArray[14].ToString().Trim();
                            }
                            rtbTransferDestination.Text = dt.Rows[0].ItemArray[9].ToString().Trim();
                            txtNotes.Text = dt.Rows[0].ItemArray[10].ToString().Trim();
                            rsbOptOut.Checked = Convert.ToBoolean(dt.Rows[0].ItemArray[11].ToString());
                            if (IsVRCStaff(Session["RoleID"].ToString()))
                            {
                                pnlMilitaryCredits.Visible = false;
                            }
                            else
                            {
                                pnlMilitaryCredits.Visible = true;
                            }

                            if (rsbOptOut.Checked == true)
                            {
                                pnlMilitaryCredits.Visible = false;
                            }
                            hfNeedsFurtherReview.Value = dt.Rows[0].ItemArray[12].ToString();
                            hfIsValidPDFFormat.Value = dt.Rows[0].ItemArray[13].ToString();
                            hfPotentialStudent.Value = dt.Rows[0].ItemArray[15].ToString();
                            rsToggleTestStudent.Checked = bool.Parse(dt.Rows[0].ItemArray[16].ToString());

                        }
                    }
                    //Program Goals
                    using (SqlCommand command = new SqlCommand("SELECT * FROM [dbo].[VeteranProgramGoals] WHERE [VeteranID] = '" + id + "'", connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter();
                        adapter.SelectCommand = command;
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0].ItemArray[1].ToString() == "True")
                            {
                                ddlGoals.Items[0].Checked = true;
                            }
                            if (dt.Rows[0].ItemArray[2].ToString() == "True")
                            {
                                ddlGoals.Items[1].Checked = true;
                            }
                            if (dt.Rows[0].ItemArray[3].ToString() == "True")
                            {
                                ddlGoals.Items[2].Checked = true;
                            }
                            if (dt.Rows[0].ItemArray[4].ToString() == "True")
                            {
                                ddlGoals.Items[3].Checked = true;
                            }
                            if (dt.Rows[0].ItemArray[5].ToString() == "True")
                            {
                                ddlGoals.Items[4].Checked = true;
                            }
                            if (dt.Rows[0].ItemArray[6].ToString() == "True")
                            {
                                ddlGoals.Items[5].Checked = true;
                            }
                            if (dt.Rows[0].ItemArray[7].ToString() == "True")
                            {
                                ddlGoals.Items[6].Checked = true;
                            }
                            if (dt.Rows[0].ItemArray[8].ToString() == "True")
                            {
                                ddlGoals.Items[7].Checked = true;
                            }
                        }
                    }
                    //CPL Type
                    List<int> veteranCplTypes = new List<int>();
                    using (SqlCommand command = new SqlCommand("SELECT [CPLType], [Value] FROM VeteranCPLType WHERE VeteranID = '" + id + "'", connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter();
                        adapter.SelectCommand = command;
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            ddlCPLType.DataBind();
                            foreach (RadComboBoxItem item in ddlCPLType.Items)
                            {
                                if (dt.AsEnumerable().Any(x => x.Field<Int32>("CPLType").ToString() == item.Value && x.Field<bool>("Value") == true))
                                {
                                    item.Checked = true;
                                    veteranCplTypes.Add(Convert.ToInt32(item.Value));
                                }
                            }
                        }
                    }
                    ViewState["VeteranCplTypes"] = veteranCplTypes;

                    //Learning Mode
                    List<int> veteranLearningMode = new List<int>();
                    using (SqlCommand command = new SqlCommand("SELECT [LearningMode], [Value] FROM VeteranLearningMode WHERE VeteranID = '" + id + "'", connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter();
                        adapter.SelectCommand = command;
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            rcbModelLearning.DataBind();
                            foreach (RadComboBoxItem item in rcbModelLearning.Items)
                            {
                                if (dt.AsEnumerable().Any(x => x.Field<Int32>("LearningMode").ToString() == item.Value && x.Field<bool>("Value") == true))
                                {
                                    item.Checked = true;
                                    veteranLearningMode.Add(Convert.ToInt32(item.Value));
                                }
                            }
                        }
                    }
                    ViewState["VeteranLearningMode"] = veteranLearningMode;

                    //Program Study
                    using (SqlCommand command = new SqlCommand("SELECT [VeteranID],[ProgramStudy],[Value] FROM [dbo].[VeteranProgramStudy] WHERE VeteranID = '" + id + "'", connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter();
                        adapter.SelectCommand = command;

                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            ddlProgram.DataBind();
                            foreach (RadComboBoxItem item in ddlProgram.Items)
                            {
                                if (dt.AsEnumerable().Any(x => x.Field<Int32>("ProgramStudy").ToString() == item.Value && x.Field<bool>("Value") == true))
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
                Logger.LogException_Popup(ex, "getting Student information", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnNewStudent_Click(object sender, EventArgs e)
        {
            try
            {
                // student information will be manually validated; hide custom validator error message (applies to auto-save)
                cvStudentInformation.Visible = false;
                hfSaveClicked.Value = "1";

                //Validate if it's update or new veteran
                bool updated = !IsNewStudent();
                bool validated = ValidateStudentInformation();

                if (validated == false && updated) {

                    Update();

                    if (IsPotentialDuplicate())
                    {
                        showDuplicateStudentPopup();
                    }
                    return;
                 }
                if (validated)
                {
                    if (updated)
                    {
                        Update();
                    }
                    else
                    {
                        Save();
                        Session["Saved"] = true;
                        //SaveNotification("Student updated successfully<br><br>", false, true, false);
                        ScriptManager.RegisterStartupScript(this, GetType(), "refresh", "refreshPageManuallyAdded();", true);
                        Logger.LogException(null,
                             "Manually add Student",
                             "VeteranID= " + hfVeteranID.Value.Trim() + ", Full Name= " + txtName.Text + " " + txtLastName.Text,
                             Logger.ApplicationLogType.InsertManuallyStudent,
                             _MenuID,
                             Int32.Parse(Session["UserID"].ToString()),
                             null);
                        
                    }
                    hfHasChanges.Value = "0";
                }
                else if (ExistName(txtFirstName.Text.Trim(), txtLastName.Text.Trim(), updated))
                {
                    if (!updated)
                    {
                        // New Student that is a potential duplicate
                        Save();
                        ScriptManager.RegisterStartupScript(this, GetType(), "refresh", "refreshPageManuallyAdded();", true);

                        Logger.LogException(null,
                             "Manually add Student",
                             "VeteranID= " + hfVeteranID.Value.Trim() + ", Full Name= " + txtName.Text + " " + txtLastName.Text,
                             Logger.ApplicationLogType.InsertManuallyStudent,
                             _MenuID,
                             Int32.Parse(Session["UserID"].ToString()),
                             null);
                    }
                }
                GetStudent(hfVeteranID.Value);
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "adding new Student", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
        }

        protected void cvStudentInformation_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = ValidateStudentInformation(false);
        }

        protected void btnConfirmStudentUpdate_Click(object sender, EventArgs e)
        {
            Update();
        }

        private void showDuplicateStudentPopup()
        {
            modalDuplicateStudents.NavigateUrl += string.Format("?VeteranID={0}", Request["VeteranID"]);
            var script = @"function f(){$find('" + modalDuplicateStudents.ClientID + @"').show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }

        private bool IsNewStudent()
        {
            if (hfVeteranID.Value == "")
            {
                return true;
            }
            return false;
        }

        // validate student information - for auto-saving, don't show the pop-ups. For normal saving, the pop-ups will display.
        private bool ValidateStudentInformation(bool allowPopups = true)
        {
            try
            {
                lblErrorID.Visible = false;     // 05/29/2024 - ls - this label with message 'Registered ID' is never displayed because the student id is not being validated. Not sure if it should be validated, or if it can be removed.
                lblerrorEmail.Visible = false;
                lblAutoSaveInfo.Text = "";
                lblAutoSaveInfo.Visible = false;

                bool validated = false;
                string errorMessage = "";

                //Validate if it's update or new veteran
                bool updated = !IsNewStudent();

                if (ExistName(txtFirstName.Text.Trim(), txtLastName.Text.Trim(), updated))
                {
                    if (updated)
                    {
                        IsPotentialDuplicateUpdate();
                        return false;
                    }

                    if (hfExistVeteran.Value == "")
                    {
                        if (allowPopups)
                        {
                            //showDuplicateStudentPopup();
                            //RadWindowManager1.RadConfirm("There is an existing student with the same first name and last name! Do you want to proceed?", "confirmCallbackFn", 400, 200, null, "Confirm");
                            //hfExistVeteran.Value = "1";
                            hfDisplayingValidationPopup.Value = "1";
                        }
                        errorMessage = ValidationErrorMessageClickSaveToView;
                    }
                    else
                    {
                        validated = true;

                    }
                }
                else
                {
                    validated = true;
                }

                if (!validated)
                {
                    cvStudentInformation.ErrorMessage = errorMessage;
                    if (errorMessage == ValidationErrorMessageForErrorsDisplayedOnScreen)
                    {
                        cvStudentInformation.Visible = true;
                    }
                }

                return validated;
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "validating Student information", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                return false;
            }
        }

        private void IsPotentialDuplicateUpdate()
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("update veteran set IsPotentialDuplicate=@IsPotentialDuplicate where FirstName=@FirstName and Lastname=@Lastname and CollegeID=@CollegeID", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@IsPotentialDuplicate", 1));
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Lastname", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                        cmd.ExecuteNonQuery();

                    }

                    using (SqlCommand cmd = new SqlCommand("update veteran set IsPotentialDuplicate=@IsPotentialDuplicate where id=@id", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new SqlParameter("@IsPotentialDuplicate", 1));
                        cmd.Parameters.AddWithValue("@id", hfVeteranID.Value);
                        cmd.ExecuteNonQuery();

                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "Updating Student", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        // #1253 - auto-save the student on each postback if the form has changes, unless there are validation errors
        private void AutoSaveStudent()
        {
            // cannot auto-save new students
            if (IsNewStudent())
            {
                return;
            }

            try
            {
                Page.Validate("StudentInformation");
                if (!Page.IsValid)
                {
                    return;
                }

                Update(false);
                lblAutoSaveInfo.Text = "Student information saved.";
                lblAutoSaveInfo.Visible = true;
                hfHasChanges.Value = "0";
            }
            catch (Exception ex)
            {
                lblError.Text = "An error occurred saving the student information: " + ex.Message;
                lblError.Visible = true;
            }
        }

        private void Save()
        {
            try
            {
                int id = 0;

                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    //Information veteran
                    using (SqlCommand cmd = new SqlCommand("AddVeteran", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@FirstName", txtFirstName.Text == "" ? null : txtFirstName.Text.Trim()));

                        cmd.Parameters.Add(new SqlParameter("@LastName", txtLastName.Text == "" ? null : txtLastName.Text.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@StudentID", txtID.Text == "" ? null : txtID.Text.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@MobilePhone", txtPhone.Text == "" ? null : txtPhone.Text.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@Email", txtEmail.Text == "" ? null : txtEmail.Text.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@ServiceID", ddlBranch.SelectedValue == "" ? null : ddlBranch.SelectedValue));
                        cmd.Parameters.Add(new SqlParameter("@CatalogYear", ddlCatalogYear.SelectedValue == "" ? null : ddlCatalogYear.SelectedValue));
                        cmd.Parameters.Add(new SqlParameter("@TransferDestination", rtbTransferDestination.Text == "" ? null : rtbTransferDestination.Text.Trim()));
                        cmd.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                        cmd.Parameters.AddWithValue("@CreatedBy", hfUserID.Value);
                        cmd.Parameters.AddWithValue("@Notes", txtNotes.Text.Trim());
                        cmd.Parameters.AddWithValue("@ManuallyAdded", true);
                        var outParm = new SqlParameter("@ID", SqlDbType.Int);
                        outParm.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(outParm);
                        cmd.Parameters.AddWithValue("@IsTestStudent", rsToggleTestStudent.Checked);
                        cmd.ExecuteNonQuery();

                        id = Convert.ToInt32(outParm.Value);
                        hfVeteranID.Value = id.ToString();
                        encrypVeteranID.Value = EncryptVetID_SI(id.ToString());

                        btnNewStudent.Text = "Save";
                        btnNewStudent.ToolTip = "";
                        hfFirstName.Value = txtFirstName.Text.Trim();
                        hfLastName.Value = txtLastName.Text.Trim();
                        hfEmail.Value = txtEmail.Text.Trim();
                    }

                    //Program goals
                    using (SqlCommand cmd = new SqlCommand("AddVeteranProgramGoal", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        var collection = ddlGoals.CheckedItems;
                        cmd.Parameters.AddWithValue("@VeteranID", id);
                        cmd.Parameters.AddWithValue("@LocalAAAS", collection.Any(x => x.Value == "0"));
                        cmd.Parameters.AddWithValue("@ADT", collection.Any(x => x.Value == "1"));
                        cmd.Parameters.AddWithValue("@CSU", collection.Any(x => x.Value == "2"));
                        cmd.Parameters.AddWithValue("@UC", collection.Any(x => x.Value == "3"));
                        cmd.Parameters.AddWithValue("@Certificate", collection.Any(x => x.Value == "4"));
                        cmd.Parameters.AddWithValue("@Private", collection.Any(x => x.Value == "5"));
                        cmd.Parameters.AddWithValue("@CareerAdvancement", collection.Any(x => x.Value == "6"));
                        cmd.Parameters.AddWithValue("@Other", collection.Any(x => x.Value == "7"));
                        cmd.ExecuteNonQuery();
                    }

                    //CPL Type
                    string ids = string.Empty;
                    foreach (RadComboBoxItem item in ddlCPLType.CheckedItems)
                    {
                        ids = ids + item.Value + ",";
                    }
                    if (ids.Length > 0)
                    {
                        ids = ids.Substring(0, ids.Length - 1);
                    }
                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranCPLType", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@CPLType", ids);
                        cmd.ExecuteNonQuery();
                    }

                    //Learning Mode
                    ids = string.Empty;
                    foreach (RadComboBoxItem item in rcbModelLearning.CheckedItems)
                    {
                        ids = ids + item.Value + ",";
                    }
                    if (ids.Length > 0)
                    {
                        ids = ids.Substring(0, ids.Length - 1);
                    }
                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranLearningMode", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@LearningMode", ids);
                        cmd.ExecuteNonQuery();
                    }

                    //Program study
                    ids = string.Empty;
                    foreach (RadComboBoxItem item in ddlProgram.CheckedItems)
                    {
                        ids = ids + item.Value + ",";
                    }
                    if (ids.Length > 0)
                    {
                        ids = ids.Substring(0, ids.Length - 1);
                    }

                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranProgramStudy", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@ProgramStudy", ids);
                        cmd.ExecuteNonQuery();
                    }

                    togglePanels(true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "Saving Student", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        private void Update(bool allowPopups = true)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("UpdateVeteran", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@FirstName", txtFirstName.Text == "" ? null : txtFirstName.Text.Trim()));

                        cmd.Parameters.Add(new SqlParameter("@LastName", txtLastName.Text == "" ? null : txtLastName.Text.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@StudentID", txtID.Text == "" ? null : txtID.Text.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@MobilePhone", txtPhone.Text == "" ? null : txtPhone.Text.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@Email", txtEmail.Text == "" ? null : txtEmail.Text.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@ServiceID", ddlBranch.SelectedValue == "" ? null : ddlBranch.SelectedValue));
                        cmd.Parameters.Add(new SqlParameter("@CatalogYear", ddlCatalogYear.SelectedValue == "" ? null : ddlCatalogYear.SelectedValue));


                        cmd.Parameters.Add(new SqlParameter("@TransferDestination", rtbTransferDestination.Text == "" ? null : rtbTransferDestination.Text.Trim()));
                        cmd.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                        cmd.Parameters.AddWithValue("@UpdatedBy", hfUserID.Value);
                        cmd.Parameters.AddWithValue("@Notes", txtNotes.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@IsTestStudent", rsToggleTestStudent.Checked);
                        cmd.ExecuteNonQuery();
                        hfFirstName.Value = txtFirstName.Text.Trim();
                        hfLastName.Value = txtLastName.Text.Trim();
                        hfEmail.Value = txtEmail.Text.Trim();
                    }

                    using (SqlCommand cmd = new SqlCommand("UpdateveteranProgramGoal", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        var collection = ddlGoals.CheckedItems;
                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@LocalAAAS", collection.Any(x => x.Value == "0"));
                        cmd.Parameters.AddWithValue("@ADT", collection.Any(x => x.Value == "1"));
                        cmd.Parameters.AddWithValue("@CSU", collection.Any(x => x.Value == "2"));
                        cmd.Parameters.AddWithValue("@UC", collection.Any(x => x.Value == "3"));
                        cmd.Parameters.AddWithValue("@Certificate", collection.Any(x => x.Value == "4"));
                        cmd.Parameters.AddWithValue("@Private", collection.Any(x => x.Value == "5"));
                        cmd.Parameters.AddWithValue("@CareerAdvancement", collection.Any(x => x.Value == "6"));
                        cmd.Parameters.AddWithValue("@Other", collection.Any(x => x.Value == "7"));
                        cmd.ExecuteNonQuery();
                    }

                    string ids = string.Empty;

                    foreach (RadComboBoxItem item in ddlCPLType.CheckedItems)
                    {
                        ids = ids + item.Value + ",";
                    }
                    if (ids.Length > 0)
                    {
                        ids = ids.Substring(0, ids.Length - 1);
                    }
                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranCPLType", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@CPLType", ids);
                        cmd.ExecuteNonQuery();
                    }

                    ids = string.Empty;
                    foreach (RadComboBoxItem item in rcbModelLearning.CheckedItems)
                    {
                        ids = ids + item.Value + ",";
                    }
                    if (ids.Length > 0)
                    {
                        ids = ids.Substring(0, ids.Length - 1);
                    }
                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranLearningMode", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@LearningMode", ids);
                        cmd.ExecuteNonQuery();
                    }

                    ids = string.Empty;
                    foreach (RadComboBoxItem item in ddlProgram.CheckedItems)
                    {
                        ids = ids + item.Value + ",";
                    }
                    if (ids.Length > 0)
                    {
                        ids = ids.Substring(0, ids.Length - 1);
                    }
                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranProgramStudy", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@ProgramStudy", ids);
                        cmd.ExecuteNonQuery();
                    }
                }

                Session["Saved"] = true;
                Logger.LogException(null,
                "Student Updated",
                "VeteranID= " + hfVeteranID.Value,
                6,
                _MenuID,
                Int32.Parse(Session["UserID"].ToString()),
                null);
                //if (allowPopups)
                //{
                //    SaveNotification("Student updated successfully<br><br>", exists, false, true);
                //}

            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "Updating Student", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private void SaveNotification(string message, bool exists, bool manually_added, bool updated = true)
        {
            RadButton btnOk = new RadButton();
            btnOk.Text = "OK";
            if (manually_added)
            {
                btnOk.OnClientClicking = "refreshPageManuallyAdded";
            }
            else
            {
                if (updated)
                {
                    btnOk.OnClientClicking = "closeModalSaveNotification";
                }
                else
                {
                    btnOk.OnClientClicking = "refreshPage";
                }
            }
            Panel divPanel = new Panel();
            divPanel.Style.Add("width", "100%");
            divPanel.Style.Add("height", "100%");
            divPanel.CssClass = "flex-container";
            LiteralControl msg = new LiteralControl();
            msg.Text = message;
            if (exists)
            {
                msg.Text += "<br>NOTICE : It looks like you are attempting to create a duplicate student record.<br>";
            }
            divPanel.Controls.Add(msg);
            divPanel.Controls.Add(btnOk);
            PlaceHolder1.Controls.Add(divPanel);
            rnNotifications.Show();
        }
        private bool ExistEmail(string email, bool update)
        {
            bool result;
            string query;

            if (update)
            {
                if (email == hfEmail.Value)
                {
                    return false;
                }
                query = "SELECT TOP (1) * FROM [dbo].[Veteran] WHERE id <> " + hfVeteranID.Value + " AND  [Email] = '" + email + "' AND [CollegeID] = " + hfCollegeID.Value;
            }
            else
            {
                if (string.IsNullOrEmpty(txtEmail.Text))
                {
                    return false;
                }
                query = "SELECT TOP (1) * FROM [dbo].[Veteran] WHERE [Email] = '" + email + "' AND [CollegeID] = " + hfCollegeID.Value;
            }

            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
                reader.Close();
            }
            return result;
        }
        private bool ExistName(string firstName, string lastName, bool update)
        {
            try
            {
                bool result = false;
                string query;
                SqlCommand command;

                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();

                    if (update)
                    {
                        if (firstName == hfFirstName.Value && lastName == hfLastName.Value)
                        {
                            return false;
                        }
                        query = "SELECT TOP (1) * FROM [dbo].[Veteran] WHERE id <> @VeteranID AND TRIM([FirstName]) = @FirstName AND TRIM([LastName]) = @LastName AND [CollegeID] = @CollegeID";
                        command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        command.Parameters.AddWithValue("@FirstName", firstName);
                        command.Parameters.AddWithValue("@LastName", lastName);
                        command.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                    }
                    else
                    {
                        query = "SELECT TOP (1) * FROM [dbo].[Veteran] WHERE TRIM([FirstName]) = @FirstName AND TRIM([LastName]) = @LastName AND [CollegeID] = @CollegeID";
                        command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@FirstName", firstName);
                        command.Parameters.AddWithValue("@LastName", lastName);
                        command.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                    }

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        result = true;
                    }
                    else
                    {
                        result = false;
                    }
                    reader.Close();
                }
                return result;
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "validating name", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                return false;
            }
        }
        #endregion

        #region UPLOAD DOCUMENTS
        protected void btnUploadFire_Click(object sender, EventArgs e)
        {
            // Only event clic is for upload file
        }

        protected void rauDocuments_FileUploaded(object sender, FileUploadedEventArgs e)
        {
            if (htypeDocto.Value == "" || htypeDocto.Value == "0")
            {

                rnStudent.Text = "Select document type";
                rnStudent.Show();
            }
            else
            {
                try
                {
                    // File reading
                    using (Stream stream = e.File.InputStream)
                    {
                        List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs = new List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse>();
                        bool validPdfFormat = false;
                        bool readablePDF = false;
                        bool redactedSSN = false;
                        bool jstLooksGood = false;

                        // Identify if it is JST("1") or another type of file

                        if (htypeDocto.Value == "1")
                        {
                            TelerikPDF.Redaction pdf = new TelerikPDF.Redaction();

                            var valid = pdf.IsValidPDFFormatForScan(stream);
                            switch (valid)
                            {
                                case -1:
                                case 0:
                                    jstLooksGood = false;
                                    validPdfFormat = false;
                                    readablePDF = false;
                                    redactedSSN = false;
                                    break;
                                case 1:
                                    jstLooksGood = false;
                                    validPdfFormat = true;
                                    readablePDF = false;
                                    redactedSSN = false;
                                    break;
                                case 2:
                                    jstLooksGood = true;
                                    validPdfFormat = true;
                                    readablePDF = true;
                                    redactedSSN = false;
                                    break;
                                case 3:
                                    jstLooksGood = true;
                                    validPdfFormat = true;
                                    readablePDF = true;
                                    redactedSSN = true;
                                    break;
                            }

                            if (string.IsNullOrEmpty(pdf.ErrorMessage))
                            {
                                int vetIndex = 0;
                                bool vetFound = false;
                                bool crSetToNA = false;

                                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                {
                                    ImportProcess pdfreader = new ImportProcess(GlobalUtil.ReadSetting("AzureCVEndpoint"), GlobalUtil.ReadSetting("AzureCVSubscriptionKey"));
                                    ems_app.Utility.AsyncHelper.RunSync(() => pdfreader.Import(stream));
                                    //List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs = pdfreader.SummaryCourseList;

                                    string link = "<a style='color:blue' href='" + GlobalUtil.ReadSetting("JSTLink") + "' target='_blank'>here</a>";
                                    rnStudent.Text = "";


                                    foreach (ITPI.JSTranscriptPDFReader.Entities.Veteran veteran in pdfreader.CurrentVeterans)
                                    {
                                        if (veteran.FirstName != null && veteran.LastName != null)
                                        {
                                            if (veteran.FirstName.Trim().ToLower() == txtFirstName.Text.Trim().ToLower() && veteran.LastName.Trim().ToLower() == txtLastName.Text.Trim().ToLower())
                                            {
                                                vetFound = true;

                                                if (pdfreader.ErrorMessage.Count > vetIndex)
                                                {
                                                    // save records
                                                    if (string.IsNullOrEmpty(pdfreader.ErrorMessage[vetIndex]))
                                                    {
                                                        if (pdfreader.SummaryCourseLists.Count > vetIndex)
                                                        {
                                                            crs = pdfreader.SummaryCourseLists[vetIndex];
                                                            LoadACECourses(crs);
                                                            LoadCreditRecommendations(crs, ref crSetToNA);

                                                            //update Veteran table IsValidPDF
                                                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                                            {
                                                                SqlCommand cmd = new SqlCommand("UPDATE Veteran SET IsValidPdfFormat = @IsValidPdfFormat, CPLDoc = @CPLDoc, ServiceID=@Branch WHERE id = @VeteranID", conn);
                                                                conn.Open();

                                                                cmd.Parameters.Add("@VeteranID", SqlDbType.Int).Value = hfVeteranID.Value;
                                                                cmd.Parameters.AddWithValue("@IsValidPdfFormat", jstLooksGood);
                                                                cmd.Parameters.AddWithValue("@CPLDoc", jstLooksGood);
                                                                cmd.Parameters.AddWithValue("@Branch", getServiceNameByID(veteran.Branch));
                                                                cmd.ExecuteNonQuery();
                                                            }

                                                            //update CPL Type and Learning Mode
                                                     
                                                            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                                            {
                                                                conn.Open();
                                                                using (SqlCommand cmd = new SqlCommand("ManuallyJSTUpdateVeteran", conn))
                                                                {
                                                                    cmd.CommandType = CommandType.StoredProcedure;
                                                                    cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                                                    cmd.ExecuteNonQuery();
                                                                }
                                                            }


                                                            string fileUploaded = "";
                                                            string collegeIDfromJST = "";
                                                            fileUploaded = e.File.FileName.Replace(",", "_").Replace(";", "_");

                                                            //if (jstLooksGood)   // save JST
                                                            //{
                                                            string TranscriptCollegeName = veteran.TranscriptCollegeName;
                                                            collegeIDfromJST = Controllers.College.GetCollegeIDByName(TranscriptCollegeName).ToString();


                                                            using (Stream streamJST = e.File.InputStream)
                                                            {
                                                                byte[] fileByes;
                                                                Stream outStream;

                                                                // Load the credit recs into a string List<> once for faster lookups
                                                                // and to pass into TelerikPDF without needing a reference to our entities
                                                                List<string> creditRecommendations = new List<string>();

                                                                foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse cr in crs)
                                                                {
                                                                    foreach (ITPI.JSTranscriptPDFReader.Entities.CourseCreditRecommendation rec in cr.CreditRecommendations)
                                                                    {
                                                                        creditRecommendations.Add(rec.Criteria);
                                                                    }
                                                                }
                                                                if (pdf.ProcessStreamAndSave(streamJST, creditRecommendations, veteran.JSTFirstPage, veteran.JSTLastPage))
                                                                {
                                                                    outStream = pdf.OutputStream;
                                                                    fileByes = new byte[outStream.Length];
                                                                }
                                                                else
                                                                {
                                                                    outStream = streamJST;
                                                                    fileByes = new byte[stream.Length];
                                                                }

                                                                string fileName;
                                                                string fileExtension = ".pdf";
                                                                if (rauDocuments.UploadedFiles.Count > 0)
                                                                    fileExtension = rauDocuments.UploadedFiles[0].GetExtension();

                                                                if (pdfreader.TranscriptCount > 1)
                                                                {
                                                                    fileName = $"{veteran.FirstName} {veteran.MiddleName} {veteran.LastName}{fileExtension}";
                                                                }
                                                                else
                                                                {
                                                                    fileName = e.File.FileName.Replace(",", "_").Replace(";", "_");
                                                                }

                                                                //check JST again if redacted
                                                                if (valid < 3)
                                                                {
                                                                    valid = pdf.IsValidPDFFormatForScan(outStream);
                                                                    if (valid < 3)
                                                                    {
                                                                        readablePDF = false;
                                                                    }
                                                                }

                                                                outStream.Position = 0;
                                                                outStream.Read(fileByes, 0, fileByes.Length);
                                                                //streamJST.Position = 0;
                                                                //streamJST.Read(fileByes, 0, fileByes.Length);
                                                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                                                {
                                                                    SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field],[DocumentTypeID], NewDate, IsRedacted)" +
                                                                                            " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @documenttypeid, @NewDate, @IsRedacted)", conn);

                                                                    conn.Open();
                                                                    cmd.Parameters.AddWithValue("@FileName", fileName);
                                                                    cmd.Parameters.AddWithValue("@FileDescription", fileName);
                                                                    cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                                                                    cmd.Parameters.AddWithValue("@user_id", hfUserID.Value);
                                                                    cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                                                    cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                                                                    cmd.Parameters.AddWithValue("@documenttypeid", htypeDocto.Value);
                                                                    cmd.Parameters.AddWithValue("@NewDate", DateTime.Now);
                                                                    cmd.Parameters.AddWithValue("@IsRedacted", readablePDF);

                                                                    if (conn.State == ConnectionState.Open)
                                                                    {
                                                                        conn.Close();
                                                                    }
                                                                    conn.Open();

                                                                    if (Controllers.Veteran.CheckVeteranDocumentExists(Convert.ToInt32(hfVeteranID.Value), fileName, fileName) == 0)
                                                                    {
                                                                        int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());
                                                                        //UpdateStudentStatus(1, 1);
                                                                        rlvDocuments.DataBind();
                                                                    }

                                                                    conn.Close();
                                                                }

                                                            }
                                                            //save Education pages
                                                            if (veteran.EducationFirstPage > 0 && veteran.EducationLastPage > 0)
                                                            {
                                                                using (Stream streamEDU = e.File.InputStream)
                                                                {
                                                                    byte[] fileByes;
                                                                    Stream outStream;

                                                                    pdf.ProcessAndSaveNoRedaction(streamEDU, veteran.EducationFirstPage, veteran.EducationLastPage);
                                                                    outStream = pdf.OutputStream;
                                                                    fileByes = new byte[outStream.Length];

                                                                    string fileName;
                                                                    fileName = $"{veteran.FirstName} {veteran.MiddleName} {veteran.LastName}_EducationInformation{e.File.GetExtension()}";

                                                                    outStream.Position = 0;
                                                                    outStream.Read(fileByes, 0, fileByes.Length);
                                                                    // NEXT 2 LINES COMMENTED OUT TO MATCH DAVE'S VERSION 10/21/22
                                                                    //stream.Position = 0;
                                                                    //stream.Read(fileByes, 0, fileByes.Length);
                                                                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                                                    {
                                                                        SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[VeteranDocuments] ([Filename],[FileDescription],[BinaryData],[user_id],[VeteranID],[Field], DocumentTypeID, NewDate, IsBlank, IsRedacted)" +
                                                                                                " VALUES(@Filename, @FileDescription, @BinaryData, @user_id, @VeteranID, @Field, @DocumentTypeID, @NewDate, @IsBlank, @IsRedacted)", conn);
                                                                        cmd.Parameters.AddWithValue("@FileName", fileName);
                                                                        cmd.Parameters.AddWithValue("@FileDescription", fileName);
                                                                        cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                                                                        cmd.Parameters.AddWithValue("@user_id", Session["UserID"].ToString());
                                                                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                                                        cmd.Parameters.AddWithValue("@Field", "student_joint_services");
                                                                        cmd.Parameters.AddWithValue("@DocumentTypeID", 9);
                                                                        cmd.Parameters.AddWithValue("@NewDate", DateTime.Now);
                                                                        cmd.Parameters.AddWithValue("@IsBlank", veteran.EducationIsBlank.ToString());
                                                                        cmd.Parameters.AddWithValue("@IsRedacted", readablePDF);

                                                                        try
                                                                        {
                                                                            if (conn.State == ConnectionState.Open)
                                                                            {
                                                                                conn.Close();
                                                                            }
                                                                            conn.Open();
                                                                            if (Controllers.Veteran.CheckVeteranDocumentExists(Convert.ToInt32(hfVeteranID.Value), fileName, fileName) == 0)
                                                                            {
                                                                                cmd.ExecuteScalar();
                                                                                rlvDocuments.DataBind();
                                                                            }

                                                                        }
                                                                        catch (Exception ex)
                                                                        {

                                                                        }
                                                                        conn.Close();

                                                                    }
                                                                }
                                                            }
                                                            Logger.LogException(null,
                                                                                $"The file {fileUploaded} has been uploaded into the System successfully with TranscriptCollegeName: {veteran.TranscriptCollegeName}.",
                                                                                collegeIDfromJST,
                                                                                3,
                                                                                _MenuID,
                                                                                Int32.Parse(Session["UserID"].ToString()),
                                                                                "Upload into document section of student profile",
                                                                                null);
                                                        }
                                                        //else
                                                        //{
                                                        //    Logger.LogException(null,
                                                        //                      $"The file {fileUploaded} has been uploaded into the System but it was unsuccessfully saved. TranscriptCollegeName: {veteran.TranscriptCollegeName}",
                                                        //                      collegeIDfromJST,
                                                        //                      3,
                                                        //                      _MenuID,
                                                        //                     Int32.Parse(Session["UserID"].ToString()),
                                                        //                     "Upload into document section of student profile",
                                                        //                      null);
                                                        //}

                                                        rnStudent.Text = $"<strong>JST file information was loaded successfully.</strong>";

                                                        if (!string.IsNullOrEmpty(pdfreader.NoticeMessage[vetIndex]))
                                                        {
                                                            rnStudent.Text += $"<br/><br/><strong>The JST file had an alert.</strong><br/>";
                                                            rnStudent.Text += $"ALERT: " + pdfreader.NoticeMessage[vetIndex] + $"<br/>";
                                                        }

                                                        if (crSetToNA)
                                                        {
                                                            rnStudent.Text += $"<br/><br/><strong>The JST file had duplicate credit recommendations.</strong>";
                                                            rnStudent.Text += $"<br/>One or more credit recommendations were set to NA (not applicable) to prevent duplicates for the veteran.";
                                                            rnStudent.Text += $"<br/>Please manually adjust credit recommendations if needed.";
                                                        }

                                                        if (pdfreader.TranscriptCount > 1)
                                                        {
                                                            rnStudent.Text += $" <br/><br/><span style='font-weight:bold; color:red;'>Warning: </span>Multiple JST files were identified in PDF.<br/>";
                                                            rnStudent.Text += $" <br/><ul><li><span style='font-weight:bold; color:red;'>IMPORTANT: </span>Only the JST for this veteran was stored.</li></ul>";
                                                            rnStudent.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                                                        }

                                                        if (!validPdfFormat)
                                                        {
                                                            rnStudent.Text += $"<br/><br/><strong>JST file was an image file rather than an original PDF.</strong><br/>";
                                                            rnStudent.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The credit recommendations were uploaded and the JST was uploaded..</span></li>";
                                                            rnStudent.Text += $" <li><span style='font-weight:bold; font-style:italic;'>MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files, but does not do so for imaged files. Please note this for student privacy purposes.</span></li>";
                                                            //rnStudent.Text += $" <li>Image files cannot be reliably parsed and may result in incomplete or incorrect results.</li>";
                                                            //rnStudent.Text += $" <li>The file was uploaded and a caution icon " + $"<i class='fa-solid fa-triangle-exclamation' style='color:yellow'></i>" + " was added to Step 1 for the student.</li>";
                                                            rnStudent.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                                                            rnStudent.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";

                                                        }
                                                        else if (!readablePDF)
                                                        {
                                                            rnStudent.Text += $" <br/><br/><strong>JST file could not be redacted because of formatting irregularities.</strong><br/>";
                                                            rnStudent.Text += $" <br/><ul><li><span style='font-weight:bold; font-style:italic;'>IMPORTANT: The credit recommendations were uploaded and the JST was uploaded.</span></li>";
                                                            rnStudent.Text += $" <li><span style='font-weight:bold; font-style:italic;'>MAP redacts student’s Social Security Number and Date of Birth for original JST.pdf files. Please note this for student privacy purposes.</span></li>";
                                                            rnStudent.Text += $" <li>Please review JST and Student Information page and manually add missing credit recommendations if needed.</li></ul>";
                                                            rnStudent.Text += $" <br/><strong>To ensure accuracy, we recommend that you obtain an original PDF version of the JST (" + link + ") and reupload the JST. </strong>";
                                                        }
                                                        rnStudent.Text += $" <br/><br/> Please review the successfully uploaded JST file and manually add missing Ace Exhibits to the Eligible Credits table using the <strong>Manually Add Exhibit</strong> button.";
                                                    }
                                                }
                                                else
                                                {
                                                    rnStudent.Text = $"<strong>JST file had an error and was not uploaded and a student profile was not created.</strong> - ERROR MESSAGE: " + pdfreader.ErrorMessage[vetIndex] + $"<br/>";
                                                    rnStudent.Text += $" Filename: " + e.File.FileName + "<br/>";
                                                    rnStudent.Text += $" <br/>There are two options for this student:";
                                                    rnStudent.Text += $" <br/> 1.	Upload an another PDF version of the JST (see " + link + " to obtain a JST).";
                                                    rnStudent.Text += $" <br/> 2.	Use the <strong>Manually Add Student</strong> button on the Student Log to manually create the student; Click on the pencil icon to edit the student record; Click <strong>Manually Add Exhibit</strong> to add the credit recommendations listed on the JST summary page.";
                                                }
                                            }
                                        }
                                        vetIndex++;
                                    }
                                    
                                }

                                if (!vetFound)
                                {
                                    rnStudent.Text += $" <br/><br/><strong>" + txtLastName.Text + ", " + txtFirstName.Text + " was not found on the JST file and not uploaded.</strong><br/>";
                                    rnStudent.Text += $" Filename: " + e.File.FileName + "<br/>";
                                    rnStudent.Text += $" <br/>There are two possibilities:";
                                    rnStudent.Text += $" <br/> 1.	This file is a modified version of the JST.";
                                    rnStudent.Text += $" <br/> 2.	The selected document type does not match the document. Please choose a different document type.";
                                    GetStatusStudent();
                                    rnStudent.Show();
                                }
                                GetStudent(hfVeteranID.Value);
                                GetStatusStudent();
                                rnStudent.Show();
                            }

                            else
                            {
                                Logger.LogException(null,
                                                        $"The file {e.File.FileName} caused the following error {pdf.ErrorMessage}.",
                                                        null,
                                                        3,
                                                        _MenuID,
                                                        Int32.Parse(Session["UserID"].ToString()),
                                                        "Upload into document section of student profile",
                                                        null);
                                string link = "<a style='color:blue' href='" + GlobalUtil.ReadSetting("JSTLink") + "' target='_blank'>here</a>";
                                rnStudent.Text = $"<br/><br/><strong>The JST file had an error and was not uploaded.</strong> <br/>";
                                rnStudent.Text += $" Filename: " + e.File.FileName + "<br/>";
                                rnStudent.Text += $" <br/>There are two possibilities:";
                                rnStudent.Text += $" <br/> 1.	This file is a modified version of the JST.";
                                rnStudent.Text += $" <br/> 2.	The selected document type does not match the document. Please choose a different document type.";
                                GetStatusStudent();
                                rnStudent.Show();
                            }

                        }
                        else
                        {
                            // Check if the checkbox is checked when htypeDocto.Value is not "1"
                            if (!confirmCheckbox.Checked)
                            {
                                rnStudent.Text = "You must confirm the upload.";
                                rnStudent.Show();
                                return;
                            }

                            byte[] fileByes = new byte[stream.Length];
                            stream.Read(fileByes, 0, fileByes.Length);



                            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                            {
                                const string statement = "INSERT INTO [dbo].[VeteranDocuments] ([Filename],[BinaryData],[user_id],[VeteranID],[Field],[DocumentTypeID])" +
                                                         " VALUES(@Filename, @BinaryData, @user_id, @VeteranID, @Field, @documenttypeid)";

                                using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
                                {
                                    cmd.Parameters.AddWithValue("@FileName", e.File.FileName.Replace(",", "_").Replace(";", "_"));
                                    cmd.Parameters.Add("@BinaryData", SqlDbType.VarBinary, fileByes.Length).Value = fileByes;
                                    cmd.Parameters.AddWithValue("@user_id", hfUserID.Value);
                                    cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                                    cmd.Parameters.AddWithValue("@Field", "student_dd214");
                                    cmd.Parameters.AddWithValue("@documenttypeid", htypeDocto.Value);

                                    connection.Open();
                                    int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());
                                    UpdateStudentStatus(1, 1);
                                    rlvDocuments.DataBind();
                                }
                            }

                            string fileUploaded = e.File.FileName.Replace(",", "_").Replace(";", "_");

                            Logger.LogException(null,
                                                $"The file {fileUploaded} has been uploaded into the System successfully.",
                                                "0",
                                                3,
                                                _MenuID,
                                                Int32.Parse(Session["UserID"].ToString()),
                                                "Upload into document section of student profile",
                                                null);
                        }
                    }
                    htypeDocto.Value = "";
                    rgMilitaryCredits.DataBind();
                }
                catch (Exception ex)
                {
                    Logger.LogException_Popup(ex, "Upload into document section of student profile", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                    rnStudent.Text = ex.ToString();
                    rnStudent.Show();
                }
            }
        }

        private void LoadACECourses(List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> crs)
        {
            foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c in crs)
            {
                if (c.CourseDate != null || Convert.ToString(c.CourseDate) != "")
                {
                    UpdateAceIDbyCourseDate(c);
                    UpdateVeteranAceCourse(c.AceID, c.CourseDate, c.CourseNumber, c.CourseVersion, Convert.ToInt32(hfVeteranID.Value), Convert.ToInt32(Session["CollegeID"].ToString()));
                }
            }
        }

        public static void UpdateAceIDbyCourseDate(ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c)
        {
            DataSet ds = new DataSet();
            string sql = $"select * from fn_GetAceIDbyCourseDate('{c.AceID}','{c.CourseDate}','{c.CourseVersion}');";

            using (var adapter = new SqlDataAdapter(sql, ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                adapter.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    c.CourseDate = Convert.ToDateTime(dr["TeamRevd"].ToString());
                    c.CourseVersion = dr["VersionNumber"].ToString();
                }
            }
        }

        //public static string GetAceIDbyCourseDate(string _AceID, string _TeamRevDate)
        //{
        //    string result = "";
        //    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //    {
        //        SqlCommand cmd = connection.CreateCommand();
        //        connection.Open();
        //        try
        //        {
        //            cmd.CommandText = $"select TeamRevd from (select TeamRevd from fn_GetAceIDbyCourseDate('{_AceID}','{_TeamRevDate}')) A;";
        //            //result = ((string)cmd.ExecuteScalar());
        //            result = cmd.ExecuteScalar().ToString();
        //        }
        //        finally
        //        {
        //            connection.Close();
        //        }
        //    }
        //    return result;
        //}

        private void UpdateVeteranAceCourse(string AceID, DateTime? TeamRevd, string CourseNumber, string CourseVersion, int VeteranID, int CollegeID)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("AddVeteranACECourse", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@AceID", AceID);
                        cmd.Parameters.AddWithValue("@TeamRevd", TeamRevd);
                        cmd.Parameters.AddWithValue("@CourseNumber", CourseNumber);
                        cmd.Parameters.AddWithValue("@CourseVersion", CourseVersion);
                        cmd.Parameters.AddWithValue("@VeteranID", VeteranID);
                        cmd.Parameters.AddWithValue("@CollegeID", CollegeID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating Veteran Ace Course", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private void LoadCreditRecommendations(List<ITPI.JSTranscriptPDFReader.Entities.SummaryCourse> cred, ref bool crSetToNA)
        {
            int id = 0;
            try
            {
                var credit_recommendation = "";
                foreach (ITPI.JSTranscriptPDFReader.Entities.SummaryCourse c in cred)
                {
                    if (c.CreditRecommendations != null)
                    {
                        foreach (var item in c.CreditRecommendations)
                        {
                            //if (item.Credit == 0)
                            //{
                            //    credit_recommendation = "";
                            //}
                            //else 
                            if (item.Credit == 1)
                            {
                                credit_recommendation = string.Format("{0} hour in {1}", item.Credit, item.Subject);
                            }
                            else
                            {
                                credit_recommendation = string.Format("{0} hours in {1}", item.Credit, item.Subject);
                            }
                            //check if credit recommendation exists
                            var veteran_cr_exists = CheckVeteranCreditRecommendationsExists(Convert.ToInt32(hfVeteranID.Value), c.AceID, credit_recommendation, c.CourseNumber, item.Level);
                            if (veteran_cr_exists == 0)
                            {

                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                                {
                                    SqlCommand cmd = new SqlCommand("spVeteranCreditRecommendations_Insert", conn);

                                    cmd.CommandType = CommandType.StoredProcedure;

                                    conn.Open();

                                    cmd.Parameters.AddWithValue("@VeteranId", hfVeteranID.Value);
                                    cmd.Parameters.AddWithValue("@AceID", c.AceID.Trim(new Char[] { ' ', '.' }));
                                    cmd.Parameters.AddWithValue("@TeamRevd", GetTeamRevd(Convert.ToInt32(hfVeteranID.Value), c.AceID));
                                    cmd.Parameters.AddWithValue("@CreditRecommendation", credit_recommendation.Trim(new Char[] { ' ', '.' }));
                                    cmd.Parameters.AddWithValue("@MilitaryCourseNumber", c.CourseNumber.Trim(new Char[] { ' ', '.' }));
                                    cmd.Parameters.AddWithValue("@CourseVersion", c.CourseVersion.Trim(new Char[] { ' ', '.' }));
                                    cmd.Parameters.AddWithValue("@Level", item.Level.Trim(new Char[] { ' ', '.' }));
                                    //int count = cmd.ExecuteNonQuery();
                                    var outParm = new SqlParameter("@Id", SqlDbType.Int);
                                    outParm.Direction = ParameterDirection.Output;
                                    cmd.Parameters.Add(outParm);
                                    cmd.ExecuteNonQuery();
                                    id = Convert.ToInt32(outParm.Value);
                                }
                            }
                            //check if set to NA
                            if (crSetToNA == false)
                            {
                                if (id > 0)
                                {
                                    crSetToNA = CheckVeteranCreditRecommendationsSetToNA(id);
                                }
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "loading Credit Recommendations", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        public static int CheckVeteranCreditRecommendationsExists(int veteranID, string aceID, string creditRecommendation, string courseNumber, string level)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CASE WHEN EXISTS (SELECT * FROM VeteranCreditRecommendations WHERE VeteranId = @VeteranID AND AceID = @AceID AND CreditRecommendation = @CreditRecommendation  AND MilitaryCourseNumber = @CourseNumber  AND Level = @Level) THEN 1 ELSE 0 END AS Result;";
                    cmd.Parameters.AddWithValue("@VeteranID", veteranID);
                    cmd.Parameters.AddWithValue("@AceID", aceID);
                    cmd.Parameters.AddWithValue("@CreditRecommendation", creditRecommendation);
                    cmd.Parameters.AddWithValue("@CourseNumber", courseNumber);
                    cmd.Parameters.AddWithValue("@Level", level);
                    result = (int)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        //checks if CR was set to NA which means it was a duplicate that was already articulated
        public static bool CheckVeteranCreditRecommendationsSetToNA(int ID)
        {
            bool result = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"SELECT CAST(CASE WHEN EXISTS (SELECT * FROM VeteranCreditRecommendations WHERE Id = @ID AND DNA = 1) THEN 1 ELSE 0 END as bit) AS Result;";
                    cmd.Parameters.AddWithValue("@ID", ID);
                    result = (bool)cmd.ExecuteScalar();
                }
                finally
                {
                    connection.Close();
                }


            }
            return result;
        }
        private DateTime GetTeamRevd(int VeteranID, string AceID)
        {
            DateTime TeamRevd = System.DateTime.Now;
            try
            {
                string queryString = $"SELECT distinct TeamRevd FROM VeteranACECourse WHERE VeteranID = {@VeteranID} AND AceID = '{@AceID}' ";

                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand(queryString, conn);
                    conn.Open();
                    cmd.Parameters.Add(new SqlParameter("@VeteranID", VeteranID));
                    cmd.Parameters.Add(new SqlParameter("@AceID", AceID));
                    var i = cmd.ExecuteScalar();
                    if (i != null)
                        TeamRevd = (DateTime)i;
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "getting Team Revd.", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
            return TeamRevd;
        }
        private bool IsVRCStaff(string role_id)
        {
            bool result = false;
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand command = new SqlCommand($"SELECT TOP (1) * FROM [dbo].[ROLES] WHERE [RoleID] = {role_id} and VRCStaff = 1", connection);
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        result = true;
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "validating VR Staff", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
            return result;
        }
        #endregion

        #region ELIGIBLE CREDITS
        private void FilterDropDownListItems(RadDropDownList dropdown, List<string> itemsToShow)
        {
            for (int i = dropdown.Items.Count - 1; i >= 0; i--)
            {
                if (!itemsToShow.Contains(dropdown.Items[i].Text))
                {
                    dropdown.Items.RemoveAt(i);
                }
            }
        }

        private void RemoveDropDownListItems(RadDropDownList dropdown, List<string> itemsToRemove)
        {
            for (int i = dropdown.Items.Count - 1; i >= 0; i--)
            {
                if (itemsToRemove.Contains(dropdown.Items[i].Text))
                {
                    dropdown.Items.RemoveAt(i);
                }
            }
        }

        public int CountCommaSeparatedItems(string input)
        {
            if (string.IsNullOrEmpty(input) || !input.Contains(','))
            {
                return -1;
            }
            var items = input.Split(',')
                             .Select(s => s.Trim())
                             .Where(s => !string.IsNullOrEmpty(s))
                             .ToArray();
            return items.Length;
        }
        public void ReplaceDropDownListItemText(Telerik.Web.UI.RadDropDownList dropdown, string searchText, string newText)
        {
            if (dropdown != null && !string.IsNullOrEmpty(searchText))
            {
                foreach (DropDownListItem item in dropdown.Items)
                {
                    if (item.Text.Equals(searchText, StringComparison.OrdinalIgnoreCase))
                    {
                        item.Text = newText;
                        break;
                    }
                }
            }
        }

        protected void rgMilitaryCredits_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                RadGrid grid = (RadGrid)sender;
                if (e.Item is GridDataItem)
                {
                    GridDataItem dataBoundItem = e.Item as GridDataItem;
                    bool isCombinedProfile = dataBoundItem["VeteranCreditRecommendationIDList"].Text.Contains(",");
                    RadTextBox rtbCreditRec = (RadTextBox)dataBoundItem.FindControl("rtbCreditRecommendation") as RadTextBox;
                    rtbCreditRec.Visible = false;
                    RadLabel rlCreditRec = (RadLabel)dataBoundItem.FindControl("rlCreditRecommendations") as RadLabel;
                    rlCreditRec.Visible = false;









                    if (dataBoundItem["AceID"].Text != "")
                    {
                        System.Web.UI.WebControls.Literal literal = (System.Web.UI.WebControls.Literal)dataBoundItem.FindControl("lExhibit");

                        if (dataBoundItem["AceID"].Text.Split(',').Length == 1)
                        {
                            HyperLink hp = new HyperLink();
                            hp.Text = dataBoundItem["AceID"].Text;
                            hp.ToolTip = dataBoundItem["AceExhibit"].Text;
                            hp.NavigateUrl = $"javascript:showExhibitInfo('{dataBoundItem["AceExhibitID"].Text}','{dataBoundItem["CreditRecommendationNormalized"].Text}','{dataBoundItem["CriteriaID"].Text}')";
                            hp.Attributes.Add("onclick", "event.stopPropagation();");
                            dataBoundItem["ExhibitLink"].Controls.Add(hp);
                        }
                        else
                        {
                            int counter = 0;
                            foreach (var item in dataBoundItem["AceID"].Text.Split(','))
                            {

                                HyperLink hp = new HyperLink();
                                hp.Text = item.Replace(" ", ", ");
                                hp.ToolTip = dataBoundItem["AceExhibit"].Text.Split('|')[counter];

                                // Splitting 'Criteria' text and selecting based on counter
                                string[] criteriaArray = dataBoundItem["Criteria"].Text.Split(',');
                                string selectedCriteria = (counter < criteriaArray.Length) ? criteriaArray[counter].Trim() : "";

                                // Splitting 'AceExhibitID' text and selecting based on counter
                                string[] aceExhibitArray = dataBoundItem["AceExhibitID"].Text.Split(',');
                                string selectedAceExhibit = (counter < aceExhibitArray.Length) ? aceExhibitArray[counter].Trim() : "";

                                hp.ToolTip = selectedAceExhibit;
                                hp.NavigateUrl = $"javascript:showExhibitInfo('{selectedAceExhibit}','{selectedCriteria}','{dataBoundItem["CriteriaID"].Text}')";


                                hp.Attributes.Add("onclick", "event.stopPropagation();");
                                dataBoundItem["ExhibitLink"].Controls.Add(hp);
                                counter++;

                            }
                        }
                    }

                    Telerik.Web.UI.RadDropDownList ddlAction = (Telerik.Web.UI.RadDropDownList)dataBoundItem.FindControl("ddlAction");
                    if (dataBoundItem["outline_id"].Text != "0")
                    {
                        rlCreditRec.Visible = true;
                    }
                    else
                    {
                        if (dataBoundItem["ExistOtherColleges"].Text == "1")
                        {
                            //btnAdopt.Visible = true;
                        }
                        if (dataBoundItem["CreditRecommendationNormalized"].Text == "")
                        {
                            rtbCreditRec.Visible = true;
                        }
                        else
                        {
                            rlCreditRec.Visible = true;
                            if (((DataRowView)e.Item.DataItem)["NeedsFurtherReview"].ToString() == "True")
                            {
                                rlCreditRec.CssClass = "credit-recommendation-needsfurtherreview";
                                rlCreditRec.ToolTip = "Needs further review";
                            }
                        }
                    }
                    if (dataBoundItem["Elective"].Text == "1")
                    {
                        dataBoundItem.BackColor = Color.LightCyan;
                    }
                    else
                    {
                        if (dataBoundItem["AceID"].Text != hfAceID.Value)
                        {
                            hfAceID.Value = dataBoundItem["AceID"].Text;
                        }
                    }

                    if (dataBoundItem["CourseType"].Text == "2")
                    {
                        dataBoundItem.BackColor = Color.Honeydew;
                    }

                    // Removes all but the "Undo NA - Default Credit" from the ddlAction dropdown menu and turns the icon into NA.
                    if (dataBoundItem["CourseType"].Text == "Defaul Area E Credit" && dataBoundItem["DNA"].Text == "True")
                    {

                        HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                        HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                        HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                        HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                        if (divImplementation != null)
                            divImplementation.Style.Add("Display", "none");
                        if (divOther != null)
                            divOther.Style.Add("Display", "none");
                        if (divNull != null)
                            divNull.Style.Add("Display", "none");
                    }

                    if (dataBoundItem["DNA"].Text == "True")
                    {

                        HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                        HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                        HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                        HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                        if (divImplementation != null)
                            divImplementation.Style.Add("Display", "none");
                        if (divOther != null)
                            divOther.Style.Add("Display", "none");
                        if (divNull != null)
                            divNull.Style.Add("Display", "none");
                    }
                    else
                    {

                        HtmlControl divImplementation = (HtmlControl)dataBoundItem.FindControl("divImplementation");
                        HtmlControl divOther = (HtmlControl)dataBoundItem.FindControl("divOther");
                        HtmlControl divNull = (HtmlControl)dataBoundItem.FindControl("divNull");
                        HtmlControl divNA = (HtmlControl)dataBoundItem.FindControl("divNA");

                        if (dataBoundItem["RoleName"].Text == "Implementation" || dataBoundItem["CourseType"].Text == "Elective credit"
                            || dataBoundItem["CourseType"].Text.Contains("Default Area"))
                        {
                            if (divOther != null)
                                divOther.Style.Add("Display", "none");
                            if (divNull != null)
                                divNull.Style.Add("Display", "none");
                            if (divNA != null)
                                divNA.Style.Add("Display", "none");
                        }
                        else if (dataBoundItem["RoleName"].Text == "DO NOT ARTICULATE")
                        {
                            if (divImplementation != null)
                                divImplementation.Style.Add("Display", "none");
                            if (divOther != null)
                                divOther.Style.Add("Display", "none");
                            if (divNull != null)
                                divNull.Style.Add("Display", "none");
                        }
                        else if (dataBoundItem["RoleName"].Text == "&nbsp;")
                        {
                            if (ddlAction != null && ddlAction.Items.Count >= 9)
                            {
                                ddlAction.Items.Remove(ddlAction.Items[8]);
                            }

                            if (divImplementation != null)
                                divImplementation.Style.Add("Display", "none");
                            if (divOther != null)
                                divOther.Style.Add("Display", "none");
                            if (divNA != null)
                                divNA.Style.Add("Display", "none");
                        }
                        else
                        {
                            if (divImplementation != null)
                                divImplementation.Style.Add("Display", "none");
                            if (divNull != null)
                                divNull.Style.Add("Display", "none");
                            if (divNA != null)
                                divNA.Style.Add("Display", "none");
                        }
                    }

                    if (((DataRowView)e.Item.DataItem)["Notes"].ToString() != "")
                    {
                        HtmlControl divNotes = (HtmlControl)dataBoundItem.FindControl("divNotes");
                        if (divNotes != null)
                            divNotes.Style.Remove("Display");
                    }

                    if (((DataRowView)e.Item.DataItem)["AceExhibit"].ToString() != "")
                    {
                        HtmlControl divAceExhibit = (HtmlControl)dataBoundItem.FindControl("divAceExhibit");
                        if (divAceExhibit != null)
                            divAceExhibit.Style.Remove("Display");
                    }

                    if (dataBoundItem["CourseType"].Text.Contains("Default Area"))
                    {
                        if (dataBoundItem["DNA"].Text == "True")
                        {
                            List<string> itemsToShow = new List<string> {
                                "ACTION",
                                "Undo NA - Default Credit"
                            };
                            FilterDropDownListItems(ddlAction, itemsToShow);
                            ReplaceDropDownListItemText(ddlAction, "Undo NA - Default Credit", "Undo NA");
                        }
                        else
                        {
                            List<string> itemsToShow = new List<string> {
                                "ACTION",
                                "Default Credit Not Applicable (NA)"
                            };
                            FilterDropDownListItems(ddlAction, itemsToShow);
                        }
                    }





                    if (dataBoundItem["CourseType"].Text == "&nbsp;" && (dataBoundItem["DNA"].Text == "False" || dataBoundItem["DNA"].Text == "&nbsp;"))
                    {
                        List<string> itemsToShow = new List<string> {
                        "ACTION",
                        "Articulate as Course",
                        "Articulate as Area",
                        "Articulate as Elective",
                        "Not Applicable (NA)",
                        "Combine CRs",
                        "Add/Edit Notes"
                        };
                        FilterDropDownListItems(ddlAction, itemsToShow);
                    }
                    if (dataBoundItem["CourseType"].Text == "Elective credit")
                    {
                        List<string> itemsToShow = new List<string> {
                        "ACTION",
                        "Undo Elective",
                        "Add/Edit Notes"
                        };
                        FilterDropDownListItems(ddlAction, itemsToShow);
                    }
                    if (dataBoundItem["CourseType"].Text == "Area credit")
                    {
                        List<string> itemsToShow = new List<string> {
                        "ACTION",
                        "View Details",
                        "Articulate as Area",
                        "Articulate as Elective",
                        "Not Applicable (NA)",
                        "Add/Edit Notes"
                        };
                        FilterDropDownListItems(ddlAction, itemsToShow);
                    }

                    if (dataBoundItem["CourseType"].Text.Contains("Course credit"))
                    {
                        List<string> itemsToShow = new List<string> {
                        "ACTION",
                        "View Details",
                        "Articulate as Course",
                        "Articulate as Elective",
                        "Not Applicable (NA)",
                        "Add/Edit Notes"
                        };

                        FilterDropDownListItems(ddlAction, itemsToShow);
                    }

                    if (dataBoundItem["CourseType"].Text.Contains("Course credit") && dataBoundItem["VeteranCreditRecommendationIDList"].Text.Contains(","))
                    {
                        List<string> itemsToShow = new List<string> {
                        "ACTION",
                        "Articulate as Course",
                        "Articulate as Elective",
                        "Not Applicable (NA)",
                        "Add/Edit Notes"
                        };

                        FilterDropDownListItems(ddlAction, itemsToShow);
                    }

                    // this code is no longer used - marked for deletion - ls 1/4/2025
                    //if (CountArticulatedCourses(dataBoundItem["VeteranCreditRecommendationID"].Text) <= 1 && dataBoundItem["VeteranCreditRecommendationID"].Text != "0")
                    //{
                    //    var item = ddlAction.FindItemByText("Exclude Articulated Courses");
                    //    if (item != null)
                    //    {
                    //        ddlAction.Items.Remove(item);
                    //    }
                    //}

                    if (dataBoundItem["DNA"].Text == "True" && !dataBoundItem["CourseType"].Text.Contains("Default Area"))
                    {
                        List<string> itemsToShow = new List<string> {
                        "ACTION",
                        "Not Applicable (NA)",
                        "Add/Edit Notes"
                        };
                        FilterDropDownListItems(ddlAction, itemsToShow);
                        ReplaceDropDownListItemText(ddlAction, "Not Applicable (NA)", "Undo NA");
                    }

                    // #1562 - remove articulation-related actions if invalid criteria id (missing, no updated criteria id, or combined cr)
                    if (dataBoundItem["InvalidCriteriaID"].Text == "1" && !isCombinedProfile)
                    {
                        List<string> itemsToRemove = new List<string> {
                            "Articulate as Course",
                            "Articulate as Area",
                            "Articulate as Elective",
                            "Combine CRs"
                        };
                        RemoveDropDownListItems(ddlAction, itemsToRemove);
                    }
                    if (isCombinedProfile)
                    {
                        // Ensure articulation options are available for combined profiles
                        List<string> itemsToShow = new List<string> {
                            "ACTION",
                            "View Details",
                            "Articulate as Course",
                            "Articulate as Area",
                            "Articulate as Elective",
                            "Not Applicable (NA)",
                            "Add/Edit Notes"
                        };

                        if (dataBoundItem["DNA"].Text == "True")
                        {
                            // Replace "Not Applicable (NA)" with "Undo NA" for items already marked NA
                            itemsToShow.Remove("Not Applicable (NA)");
                            itemsToShow.Add("Make Applicable");
                        }

                        FilterDropDownListItems(ddlAction, itemsToShow);
                    }



                    // check if exhibit exists to compare student's cpl type and learning mode to the exhibit
                    List<int> studentCplTypes = ViewState["VeteranCplTypes"] as List<int> ?? new List<int>();
                    List<int> studentLearningModes = ViewState["VeteranLearningMode"] as List<int> ?? new List<int>();
                    int exhibitID = 0;
                    if (Int32.TryParse(dataBoundItem["AceExhibitID"].Text, out exhibitID) && exhibitID != 0)
                    {
                        // ensures converting an exhibit's cpl and learning mode are converted to respective ints
                        // zero meaning the exhibit does not have a cpl type/learning mode
                        int exhibitCplType = 0;
                        if (!Int32.TryParse(dataBoundItem["CPLType"].Text, out exhibitCplType))
                        {
                            exhibitCplType = 0;
                        }
                        int exhibitLearningMode = 0;
                        if (!Int32.TryParse(dataBoundItem["LearningMode"].Text, out exhibitLearningMode))
                        {
                            exhibitLearningMode = 0;
                        }
                        // the exhibit cpl type and learning mode matches the student's cpl type and learning mode
                        if (studentCplTypes.Contains(exhibitCplType) && studentLearningModes.Contains(exhibitLearningMode))
                        {
                            HtmlControl divExhibitMismatch = (HtmlControl)dataBoundItem.FindControl("divExhibitMismatch");
                            if (divExhibitMismatch != null)
                                divExhibitMismatch.Style.Add("Display", "none");
                        }
                        else
                        {
                            // get exhibit level exhibit mismatch tool tip element
                            RadToolTip exhibitLevelExhibitMismatchTooltip = (RadToolTip)dataBoundItem.FindControl("exhibitLevelExhibitMismatchTooltip");
                            if (exhibitLevelExhibitMismatchTooltip != null)
                            {
                                // Construct the HTML content
                                var exhibitLevelExhibitMismatchTooltipContent = new StringBuilder();
                                // when student does not have exhibit's cpl type AND learning mode
                                if (!studentCplTypes.Contains(exhibitCplType) && !studentLearningModes.Contains(exhibitLearningMode))
                                {
                                    // convert exhibit cpl type (value) to text value
                                    exhibitLevelExhibitMismatchTooltipContent.Append("CPL Type: ");
                                    convertExhibitTypeToText(exhibitLevelExhibitMismatchTooltipContent, ddlCPLType, exhibitCplType.ToString());
                                    // convert exhibit learning mode (value) to text value
                                    exhibitLevelExhibitMismatchTooltipContent.Append(" and Learning Mode: ");
                                    convertExhibitTypeToText(exhibitLevelExhibitMismatchTooltipContent, rcbModelLearning, exhibitLearningMode.ToString());
                                    exhibitLevelExhibitMismatchTooltipContent.Append(" are not selected for the student.");
                                }
                                // when student does not have exhibit's cpl type ONLY
                                else if (!studentCplTypes.Contains(exhibitCplType) && studentLearningModes.Contains(exhibitLearningMode))
                                {
                                    appendExhibitInformation(exhibitLevelExhibitMismatchTooltipContent, ddlCPLType, "CPL Type", exhibitCplType.ToString());
                                }
                                // when student does not have exhibit's learning mode type ONLY
                                else if (studentCplTypes.Contains(exhibitCplType) && !studentLearningModes.Contains(exhibitLearningMode))
                                {
                                    appendExhibitInformation(exhibitLevelExhibitMismatchTooltipContent, rcbModelLearning, "Learning Mode", exhibitLearningMode.ToString());
                                }
                                // Set the HTML content of the RadToolTip
                                exhibitLevelExhibitMismatchTooltip.Text = exhibitLevelExhibitMismatchTooltipContent.ToString();
                            }
                        }
                    }
                    // default area credit
                    else
                    {
                        HtmlControl divExhibitMismatch = (HtmlControl)dataBoundItem.FindControl("divExhibitMismatch");
                        if (divExhibitMismatch != null)
                            divExhibitMismatch.Style.Add("Display", "none");
                    }

                    // #1562 - icon for invalid CriteriaID - hide icon if it's a default area credit or criteria id is valid
                    if (exhibitID == 0 || dataBoundItem["InvalidCriteriaID"].Text == "0")
                    {
                        HtmlControl divNoCriteriaID = (HtmlControl)dataBoundItem.FindControl("divNoCriteriaID");
                        if (divNoCriteriaID != null)
                            divNoCriteriaID.Style.Add("Display", "none");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "Loading Military Credits list", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        // helper function for exhibit mismatch tooltips
        private void appendExhibitInformation(StringBuilder tooltipContent, RadComboBox dropdown, string exhibitType, string exhibitTypeValue)
        {
            tooltipContent.Append(exhibitType + ": ");
            convertExhibitTypeToText(tooltipContent, dropdown, exhibitTypeValue);
            tooltipContent.Append(" is not selected for the student.");
        }

        private void convertExhibitTypeToText(StringBuilder tooltipContent, RadComboBox dropdown, string exhibitTypeValue)
        {
            var exhibitTypeText = dropdown.Items.FindItemByValue(exhibitTypeValue);
            if (exhibitTypeText != null)
            {
                tooltipContent.Append("<b>" + exhibitTypeText.Text + "</b>");
            }
            else
            {
                tooltipContent.Append("<b>N/A</b>");
            }
        }

        protected void rgMilitaryCredits_OnPreRender(object sender, EventArgs e)
        {
            // get student's collection of CPL Types and Learning Modes
            List<int> studentCplTypes = ViewState["VeteranCplTypes"] != null && !ViewState["VeteranCplTypes"].Equals("-1") ? new List<int>(ViewState["VeteranCplTypes"] as List<int>) : new List<int>();
            List<int> studentLearningModes = ViewState["VeteranLearningMode"] != null && !ViewState["VeteranLearningMode"].Equals("-1") ? new List<int>(ViewState["VeteranLearningMode"] as List<int>) : new List<int>();
            RadGrid rgMilitaryCredits = sender as RadGrid;
            if (Request.QueryString["Combined"] == "true" || Session["CombinedProfile"] != null)
            {
                DeduplicateEligibleCredits();
            }

            if (rgMilitaryCredits != null && rgMilitaryCredits.Items.Count > 0)
            {
                foreach (GridDataItem item in rgMilitaryCredits.Items)
                {
                    int exhibitID = 0;
                    // exhibit exists 
                    if (Int32.TryParse(item["AceExhibitID"].Text, out exhibitID) && exhibitID != 0)
                    {
                        int exhibitCplType = 0;
                        if (!Int32.TryParse(item["CPLType"].Text, out exhibitCplType))
                        {
                            exhibitCplType = 0;
                        }
                        int exhibitLearningMode = 0;
                        if (!Int32.TryParse(item["LearningMode"].Text, out exhibitLearningMode))
                        {
                            exhibitLearningMode = 0;
                        }
                        studentCplTypes.Remove(exhibitCplType);
                        studentLearningModes.Remove(exhibitLearningMode);
                    }
                }
            }

            //  Shows/Hides fiels for Non-Credit Colleges
            int collegeId = Convert.ToInt32(Session["CollegeID"]);
            string creditCollegeType = null;

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string sql = "SELECT CreditCollegeType FROM LookupColleges WHERE CollegeID = @CollegeID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CollegeID", collegeId);

                conn.Open();
                var result = cmd.ExecuteScalar();
                creditCollegeType = result != null ? result.ToString() : null;
            }

            bool isNonCredit = creditCollegeType.Equals("Non-Credit", StringComparison.OrdinalIgnoreCase);

            // Show/Hide columns based on Credit Type
            var grid = rgMilitaryCredits.MasterTableView;

            // Show these only for Non-Credit colleges
            grid.GetColumn("NonCredCollegeArticulation").Visible = isNonCredit;
            grid.GetColumn("NonCredCourseName").Visible = isNonCredit;
            grid.GetColumn("NonCredArticulatedUnits").Visible = isNonCredit;

            // Hide these coulmns for Non-Credit colleges
            bool isCredit = !isNonCredit;
            grid.GetColumn("EligibleCredits").Visible = isCredit;
            grid.GetColumn("CreditsInReview").Visible = isCredit;
            grid.GetColumn("Units").Visible = isCredit;
            grid.GetColumn("Transcribed").Visible = isCredit;
            grid.GetColumn("Actions").Visible = isCredit;
            grid.GetColumn("RoleName").Visible = isCredit;
            grid.GetColumn("Course").Visible = isCredit;
            grid.GetColumn("Notes").Visible = isCredit;
            grid.GetColumn("CourseType").Visible = isCredit;
            grid.GetColumn("CplPlanStatus").Visible = isCredit;
            pInstructions.Visible = isCredit;
            divLegend.Visible = isCredit;


        }

        private void DeduplicateEligibleCredits()
        {
            Dictionary<string, GridDataItem> uniqueItems = new Dictionary<string, GridDataItem>();
            List<GridDataItem> duplicatesToHide = new List<GridDataItem>();

            foreach (GridDataItem item in rgMilitaryCredits.Items)
            {
                string criteria = item["Criteria"].Text;
                string creditRecommendation = item["CreditRecommendationNormalized"].Text;
                string key = criteria + "|" + creditRecommendation;

                if (uniqueItems.ContainsKey(key))
                {
                    duplicatesToHide.Add(item);
                }
                else
                {
                    uniqueItems.Add(key, item);
                }
            }

            foreach (GridDataItem duplicateItem in duplicatesToHide)
            {
                duplicateItem.Visible = false;
            }

            Session["CombinedProfile"] = true;
        }
        protected void rgMilitaryCredits_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            GridDataItem itemDetail = e.Item as GridDataItem;
            try
            {

                if (e.CommandName == "ViewCPLPlan")
                {
                    Session["VeteranID"] = hfVeteranID.Value;
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('../military/CPLSummaryReport.aspx')", true);
                }
                if (e.CommandName == "ViewJST")
                {
                    string id = string.Empty;
                    string script = string.Empty;
                    using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        var parameters = new SqlParameter[]
                        {
                            new SqlParameter("@VeteranID", hfVeteranID.Value),
                        };

                        DataTable dt = GlobalUtil.GetDataTableWithParameters("SELECT TOP (1) [id] FROM [dbo].[VeteranDocuments] WHERE [VeteranID] = @VeteranID AND [Field] = 'student_joint_services' AND DocumentTypeID = 1 ORDER BY [id] DESC", CommandType.Text, parameters);
                        if (dt.Rows.Count > 0)
                        {
                            id = dt.Rows[0].ItemArray[0].ToString();
                            script = "javascript:window.open('/modules/popups/ConfirmDownload.aspx?ID=" + id + "')";
                        }
                    }

                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
                if (e.CommandName == "Refresh")
                {
                    rgMilitaryCredits.Rebind();
                }
                if (e.CommandName == "ExhibitACE")
                {
                    string script = "function f(){$find(\"" + modalExhibitACE.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Print", script, true);
                }
                if (e.CommandName == "ExhibitCPL")
                {
                    string script = "function f(){$find(\"" + modalExhibit.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Print", script, true);
                }
                if (e.CommandName == "NewExhibit")
                {
                    string script = "javascript:window.open('/modules/cpl/exhibitList.aspx')";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Exhibit", script, true);
                }
                rgMilitaryCredits.DataBind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "Military Credit List", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rnElegibleCredits.Text = ex.ToString();
                rnElegibleCredits.Show();
            }
        }
        protected void btnAddExhibitACE_Click(object sender, EventArgs e)

        {
            try

            {
                for (int i = 0; i < racbAceExhibitACE.Entries.Count; i++)

                {
                    using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))

                    {
                        connection.Open();
                        using (SqlCommand cmd = new SqlCommand("AddVeteranAceExhibit", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                            cmd.Parameters.AddWithValue("@ExhibitID", racbAceExhibitACE.Entries[i].Value.Trim().Split('|')[0]);
                            cmd.Parameters.AddWithValue("@CriteriaID", racbAceExhibitACE.Entries[i].Value.Trim().Split('|')[1]);
                            cmd.Parameters.AddWithValue("@CollegeID", Session["CollegeID"]);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                rgVeteranOccupationsACE.DataBind();
                rgMilitaryCredits.DataBind();
                racbAceExhibitACE.Entries.Clear();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "adding Exhibit ACE", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnAddExhibit_Click(object sender, EventArgs e)

        {
            try

            {
                for (int i = 0; i < racbAceExhibit.Entries.Count; i++)

                {
                    using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))

                    {
                        connection.Open();
                        using (SqlCommand cmd = new SqlCommand("AddVeteranMAPAceExhibit", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                            cmd.Parameters.AddWithValue("@ExhibitID", racbAceExhibit.Entries[i].Value);
                            cmd.Parameters.AddWithValue("@CollegeID", Session["CollegeID"]);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                rgVeteranOccupations.DataBind();
                rgMilitaryCredits.DataBind();
                racbAceExhibit.Entries.Clear();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "adding Exhibit", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }

        }
        protected void sqlVeteranOccupations_Deleted(object sender, SqlDataSourceStatusEventArgs e)

        {
            rgMilitaryCredits.Rebind();
        }
        protected void ddlAction_SelectedIndexChanged(object sender, DropDownListEventArgs e)
        {
            try
            {
                if (e.Value != null)
                {
                    Page.Validate("StudentInformation");
                    if (!Page.IsValid)
                    {
                        return;
                    }

                    Telerik.Web.UI.RadDropDownList list = sender as Telerik.Web.UI.RadDropDownList;
                    GridDataItem item = (GridDataItem)list.NamingContainer;
                    string script = string.Empty;
                    int outline_id = 0;

                    bool IsRepeat = (item["IsRepeat"].Text == "1");
                    string criteria = item["Criteria"].Text;

                    hfRepeatSelected.Value = criteria;

                    switch (e.Value)
                    {
                        case "1": // Apply Credit
                            outline_id = item["outline_id"].Text == "" ? 0 : Convert.ToInt32(item["outline_id"].Text);
                            if (item["Units"].Text != "0.0" && item["StageOrder"].Text == "4")
                            {
                                var result = AddElegibleCredit(Convert.ToInt32(hfVeteranID.Value), Convert.ToInt32(item["id"].Text), Convert.ToInt32(item["AceExhibitID"].Text), Convert.ToInt32(Session["UserID"].ToString()), Convert.ToInt32(outline_id), item["Criteria"].Text, 0);
                                if (result < 0)
                                {
                                    rnElegibleCredits.Text = "Credits already applied.";
                                    rnElegibleCredits.Show();
                                }
                                else
                                {

                                    rnElegibleCredits.Text = "Success! You have applied the course credits for the selected exhibit.";
                                    rnElegibleCredits.Show();
                                }
                            }
                            else
                            {
                                if (item["Elective"].Text == "1" || item["Elective"].Text == "2")
                                {
                                    var result = 0;
                                    if (item["Elective"].Text == "1")
                                    {
                                        result = AddElegibleCredit(Convert.ToInt32(hfVeteranID.Value), Convert.ToInt32(item["id"].Text), Convert.ToInt32(item["AceExhibitID"].Text), Convert.ToInt32(Session["UserID"].ToString()), Convert.ToInt32(outline_id), item["Criteria"].Text, 0);
                                    }
                                    else
                                    {
                                        result = AddElegibleCredit(Convert.ToInt32(hfVeteranID.Value), Convert.ToInt32(item["id"].Text), Convert.ToInt32(item["AceExhibitID"].Text), Convert.ToInt32(Session["UserID"].ToString()), Convert.ToInt32(outline_id), item["Criteria"].Text, Convert.ToInt32(item["VeteranEligibleID"].Text));
                                    }

                                    if (result < 0)
                                    {
                                        rnElegibleCredits.Text = "Credits already applied.";
                                        rnElegibleCredits.Show();
                                    }
                                    else
                                    {

                                        rnElegibleCredits.Text = "Success! You have applied the elective credit for the selected exhibit.";
                                        rnElegibleCredits.Show();
                                    }
                                }
                                else
                                {
                                    rnElegibleCredits.Text = "Sorry, the articulation you are looking to apply has not yet gone through the full approval process. Please apply this articulation once it is Implemented.";
                                    rnElegibleCredits.Show();
                                }
                            }
                            break;
                        case "2": // Articulate as course
                            if (IsRepeat)

                            {
                                modalRepeat();
                            }
                            else
                            {

                                Session["outline_id"] = null;
                                if (CheckCreditRecommendationExists(item["CreditRecommendationNormalized"].Text) != 0)

                                {
                                    Session["itemArticulate"] = item;
                                    string CreditType = item["CourseType"].Text.Trim();

                                    if (CreditType.Contains("Course credit"))
                                    {
                                        decimal potencialCreditsInt;
                                        decimal courseUnitsInt;
                                        string potencialCredits = item["CriteriaList"].Text;
                                        string courseUnits = item["Course"].Text;

                                        potencialCredits = potencialCredits.Substring(0, potencialCredits.ToLower().IndexOf("hour") - 1);
                                        Decimal.TryParse(potencialCredits, out potencialCreditsInt);

                                        courseUnits = courseUnits.Substring(courseUnits.IndexOf("(") + 1, courseUnits.IndexOf(")") - courseUnits.IndexOf("(") - 1);
                                        Decimal.TryParse(courseUnits, out courseUnitsInt);

                                        decimal remaningCredits = potencialCreditsInt - courseUnitsInt;

                                        if (remaningCredits > 0)
                                        {
                                            showArticulationPopup(item);
                                        }
                                        else
                                        {
                                            var scriptArticulate = "function f(){$find(\"" + modalConfirmArticulate.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", scriptArticulate, true);
                                        }
                                    }
                                    else
                                    {
                                        showArticulationPopup(item);
                                    }

                                }
                                else
                                {
                                    rnElegibleCredits.Text = "Course Articulation is not available for credit recommendations not identified within the ACE Military Guide.";
                                    rnElegibleCredits.Show();
                                }
                            }
                            break;

                        case "3": // Articulate as area

                            if (IsRepeat)
                            {
                                modalRepeat();
                            }
                            else
                            {

                                RadTextBox rtbCreditRec2 = (RadTextBox)item.FindControl("rtbCreditRecommendation") as RadTextBox;
                                criteria = rtbCreditRec2.Text.Replace(",", "|");
                                var unit = new String(criteria.TakeWhile(Char.IsDigit).ToArray());
                                Session["criteria"] = criteria;
                                Session["outline_id"] = Controllers.Course.GetCourseIDByUnits(unit, Convert.ToInt32(Session["CollegeID"]));





                                Session["AceExhibitID"] = item["AceExhibitID"].Text;
                                Session["SelectedAceExhibitID"] = item["AceExhibitID"].Text;
                                Session["SelectedCriteriaID"] = item["CriteriaID"].Text;
                                Session["VeteranID"] = hfVeteranID.Value;

                                Session["SelectedCourse"] = "";
                                Session["SelectedCourseText"] = "";
                                //if (rtbCreditRec2.Visible)    commented out on 10/17/23
                                //{
                                Session["SelectedCriteria"] = item["CreditRecommendationNormalized"].Text;
                                //}
                                //else
                                //{
                                //    Session["SelectedCriteria"] = item["Criteria2"].Text;
                                //}
                                //Session["SelectedCriteriaText"] = rtbCreditRec2.Text; commented out on 10/17/23
                                Session["SelectedCriteriaText"] = item["CreditRecommendationNormalized"].Text;
                                //Session["SelectedAceID"] = item["AceExhibitID"].Text; Commented out on 10/17/23
                                Session["SelectedAceID"] = item["AceID"].Text;
                                //Session["UnitsAvailable"] = item["EligibleCredits"].Text;
                                // Get the Source Type (MAP or ACE)
                                string sourceType = item["Source"].Text.ToUpper();

                                // Pass the Source parameter to the popup URL
                                modalPopup.NavigateUrl = $"~/modules/popups/CreditRecommendations.aspx?Source={sourceType}&AreaCredit=true&SourceID=8";

                                script = "function f(){$find(\"" + modalPopup.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            }

                            break;
                        case "4": // Articulate as elective
                            if (IsRepeat)
                            {
                                modalRepeat();
                            }
                            else
                            {
                                radTextBoxNotes.Text = "";
                                hfCriteria.Value = item["Criteria"].Text;
                                hfCriteriaId.Value = item["CriteriaID"].Text;
                                hfExhibitID.Value = item["AceExhibitID"].Text;
                                hfExhibitText.Value = item["AceExhibit"].Text;
                                hfUnits.Value = new String(item["Criteria"].Text.TakeWhile(Char.IsDigit).ToArray());
                                txtManualUnits.Text = hfUnits.Value;
                                hfCourseType.Value = item["CourseType"].Text;
                                //rbcUnits.DataBind();
                                script = "function f(){$find(\"" + modalElectiveUnits.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            }
                            break;
                        case "5": // Reverse elective
                            hfExhibitID.Value = item["AceExhibitID"].Text;
                            hfOutlineID.Value = item["outline_id"].Text;
                            hfCriteria.Value = item["Criteria"].Text;
                            script = "function f(){$find(\"" + modalConfirmReverseElective.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            break;
                        case "6": // Not Applicable
                            hfJSTOrder.Value = item["JSTOrder"].Text;
                            hfAceID2.Value = item["AceID"].Text;
                            if (item["TeamRevd"] != null && !string.IsNullOrEmpty(item["TeamRevd"].Text))
                            {
                                DateTime teamRevdDate;
                                if (DateTime.TryParse(item["TeamRevd"].Text, out teamRevdDate))
                                {
                                    hfTeamRevd.Value = teamRevdDate.ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else
                                {
                                    // Handle the case where the date couldn't be parsed
                                }
                            }
                            else
                            {
                                // Handle the case where item["TeamRevd"] is null or empty
                            }

                            hfCriteria.Value = item["Criteria"].Text;
                            script = "function f(){$find(\"" + modalNA.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            break;
                        case "7": // View Articulate
                            showArticulation(item["outline_id"].Text, item["CriteriaID"].Text, item["AceExhibitID"].Text, item["AceID"].Text);
                            break;
                        case "8": // Add/Edit Notes
                            hfJSTOrder.Value = item["JSTOrder"].Text;
                            ViewState["CourseType"] = item["CourseType"].Text;
                            if (item["CourseType"].Text == "Elective credit")
                            {



                                ShowNotes(true, hfJSTOrder.Value);







                            }
                            else
                            {
                                ShowNotes(false, hfJSTOrder.Value);
                            }
                            script = "function f(){$find(\"" + modalNotes.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            break;
                        case "9": // Not Applicable
                            hfJSTOrder.Value = item["JSTOrder"].Text;
                            hfAceID2.Value = item["AceID"].Text;
                            if (item["TeamRevd"] != null && !string.IsNullOrEmpty(item["TeamRevd"].Text))
                            {
                                DateTime teamRevdDate;
                                if (DateTime.TryParse(item["TeamRevd"].Text, out teamRevdDate))
                                {
                                    hfTeamRevd.Value = teamRevdDate.ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else
                                {
                                    // Handle the case where the date couldn't be parsed
                                }
                            }
                            else
                            {
                                // Handle the case where item["TeamRevd"] is null or empty
                            }

                            hfCriteria.Value = item["Criteria"].Text;
                            script = "function f(){$find(\"" + modalApplicable.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            break;
                        case "10": // Adjust Credit Recomendation
                            hfIDParent.Value = item["JSTOrder"].Text;
                            script = "function f(){$find(\"" + modalAdjustCredit.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            break;
                        // this code is no longer used - marked for deletion - ls 1/4/2025
                        //case "11": // Exclude Articulted Courses
                        //    if (CountArticulatedCourses(item["VeteranCreditRecommendationID"].Text) > 1 && item["VeteranCreditRecommendationID"].Text != "0")
                        //    {
                        //        var url = $"~/modules/popups/ExcludeArticulationCourses.aspx?VeteranCreditRecommendationID={item["VeteranCreditRecommendationID"].Text}&CreditRecommendation={item["Criteria"].Text}";
                        //        modalExclude.NavigateUrl = url;
                        //        script = "function f(){$find(\"" + modalExclude.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                        //        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                        //    }
                        //    else
                        //    {
                        //        rnElegibleCredits.Text = "Not avalible";
                        //        rnElegibleCredits.Show();
                        //    }
                        //    break;
                        case "12": // Combine CR
                            Session["outline_id"] = null;
                            if (CheckCreditRecommendationExists(item["CreditRecommendationNormalized"].Text) != 0)
                            {
                                RadTextBox rtbCreditRec = (RadTextBox)item.FindControl("rtbCreditRecommendation") as RadTextBox;
                                Session["SelectedCourse"] = "";
                                Session["SelectedCourseText"] = "";
                                Session["VeteranID"] = hfVeteranID.Value;
                                // code is not used - marked for deletion - ls 1/7/2025
                                //if (rtbCreditRec.Visible)
                                //{
                                //    Session["SelectedCriteria"] = item["CreditRecommendationNormalized"].Text;
                                //}
                                //else
                                //{
                                //    Session["SelectedCriteria"] = item["Criteria2"].Text;
                                //}
                                Session["SelectedCriteria"] = item["CreditRecommendationNormalized"].Text;
                                Session["SelectedCriteriaText"] = rtbCreditRec.Text;
                                Session["SelectedAceID"] = item["AceExhibitID"].Text;
                                modalPopup.NavigateUrl = "~/modules/popups/CreditRecommendationsMultiple.aspx?SourceID=8";
                                script = "function f(){$find(\"" + modalPopup.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            }
                            else
                            {
                                rnElegibleCredits.Text = "Course Articulation is not available for credit recommendations not identified within the ACE Military Guide.";
                                rnElegibleCredits.Show();
                            }
                            break;
                        case "13": // NA
                            modalNAGroup.NavigateUrl = $"~/modules/popups/CreditRecommendationsMultipleNA.aspx?VeteranID={hfVeteranID.Value}&VeteranCreditRecommendationID={item["VeteranCreditRecommendationID"].Text}&AceID={item["AceID"].Text}&CreditRecommendation={item["Criteria"].Text}";
                            script = "function f(){$find(\"" + modalNAGroup.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                            break;
                        case "14":
                            // Directly set Default Credit Not Applicable (NA) without showing popup
                            hfveteranEligibleID.Value = item["veteranEligibleID"].Text;
                            btnDefaultAreaCreditNotApplicable(sender, e);
                            break;
                        case "15":
                            // Directly undo NA without showing popup
                            hfveteranEligibleID.Value = item["veteranEligibleID"].Text;
                            btnReverseDefaultAreaCreditNotApplicable(sender, e);
                            break;
                        default:
                            break;
                    }
                }
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "selecting type", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnConfirmArticulate_Click(object sender, EventArgs e)
        {
            GridDataItem item = (GridDataItem)Session["itemArticulate"];
            showArticulationPopup(item);
        }

        private void showArticulationPopup(GridDataItem item)
        {
            RadTextBox rtbCreditRec = (RadTextBox)item.FindControl("rtbCreditRecommendation") as RadTextBox;

            Session["SelectedCourse"] = "";
            Session["SelectedCourseText"] = "";
            Session["SelectedCriteria"] = item["CriteriaList"].Text;
            Session["SelectedCriteriaText"] = item["CreditRecommendationNormalized"].Text;
            Session["SelectedAceID"] = item["AceID"].Text;
            Session["SelectedAceExhibitID"] = item["AceExhibitID"].Text;        // Added on 10/18/23 to Capture selected ExhibitID - Version Number ** PC **
            Session["SelectedCriteriaID"] = item["CriteriaID"].Text;

            // Get the Source (MAP or ACE)
            string sourceType = item["Source"].Text.ToUpper(); // Assuming "Source" column contains MAP or ACE

            // Set the popup URL with the Source parameter
            modalPopup.NavigateUrl = $"~/modules/popups/CreditRecommendations.aspx?Source={sourceType}&SourceID=8";

            // Show the popup
            var script = "function f(){$find(\"" + modalPopup.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

        }
        private void modalRepeat()
        {
            radTextBoxNotes.Text = "";
            rgDuplicateRecs.DataBind();
            rgDuplicateRecs.Rebind();
            rgDuplicateRecs.MasterTableView.DataBind();

            string script2 = "function f(){$find(\"" + modalRepeatRecords.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Print", script2, true);
        }

        #region Action funtions
        public void showArticulation(string outline_id, string CriteriaID, string ExhibitID, string AceID)
        {
            try
            {
                var sql = $"SELECT [id], [TeamRevd], [Title] FROM Articulation WHERE [outline_id] = @outline_id AND CriteriaID = @CriteriaID AND ExhibitID = @ExhibitID AND [CollegeID] = {Convert.ToInt32(Session["CollegeID"].ToString())}";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    var parameters = new SqlParameter[]
                    {
                    new SqlParameter("@outline_id", outline_id),
                    new SqlParameter("@CriteriaID", CriteriaID),
                    new SqlParameter("@ExhibitID", ExhibitID)
                    };
                    DataTable dt = GlobalUtil.GetDataTableWithParameters(sql, CommandType.Text, parameters);
                    if (dt.Rows.Count > 0)
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + String.Format("../popups/AssignOccupationArticulation.aspx?articulationID={0}&outline_id={1}&AceID={2}&Title={3}&TeamRevd={4}&NewWindow=true&isReadOnly=false&ExhibitID={5}", dt.Rows[0].ItemArray[0].ToString(), outline_id, AceID, dt.Rows[0].ItemArray[2].ToString().Replace("'", ""), dt.Rows[0].ItemArray[1].ToString(), ExhibitID) + "');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "showing articulation", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        public static int CheckCreditRecommendationExists(string credit_recommendation)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    cmd.CommandText = $"select [dbo].[CheckCreditRecommendationExists] (@CreditRecommendation);";
                    cmd.Parameters.AddWithValue("@CreditRecommendation", credit_recommendation);
                    result = ((int)cmd.ExecuteScalar());
                }
                finally
                {
                    connection.Close();
                }

            }
            return result;
        }
        protected int AddElegibleCredit(int veteran_id, int articulation_id, int ace_exibit_id, int user_id, int outline_id, string criteria, int area_e_global_credit_id)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {

                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("ApplyEligibleCredits", connection))

                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@VeteranID", veteran_id);
                        cmd.Parameters.AddWithValue("@ArticulationID", articulation_id);
                        cmd.Parameters.AddWithValue("@AceExhibitID", ace_exibit_id);
                        cmd.Parameters.AddWithValue("@UserID", user_id);
                        cmd.Parameters.AddWithValue("@outline_id", outline_id);
                        cmd.Parameters.AddWithValue("@Criteria", criteria);
                        cmd.Parameters.AddWithValue("@DefaultAreaEGlobalCreditID", area_e_global_credit_id);
                        cmd.Parameters.Add("@Id", SqlDbType.Int);
                        cmd.Parameters["@Id"].Direction = ParameterDirection.Output;
                        cmd.ExecuteReader();
                        int id = Convert.ToInt32(cmd.Parameters["@Id"].Value);
                        return id;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "adding Elegible Credit", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
                return 0;
            }
        }

        private void ShowNotes(bool isElective, string id)

        {
            try
            {
                var tableName = isElective ? "VeteranEligibleCredits" : "VeteranCreditRecommendations";
                var sql = $"SELECT [Notes] FROM {tableName} WHERE [Id] = @id";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    var parameters = new SqlParameter[]
                    {
                    new SqlParameter("@id", id),
                    };
                    DataTable dt = GlobalUtil.GetDataTableWithParameters(sql, CommandType.Text, parameters);
                    if (dt.Rows.Count > 0)
                    {
                        txtNotes2.Text = dt.Rows[0].ItemArray[0].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "showing Notes", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private void UpdateNotes(string id, string notes, bool isElective)
        {
            try
            {
                var tableName = isElective ? "VeteranEligibleCredits" : "VeteranCreditRecommendations";
                var sql = $"UPDATE [dbo].[{tableName}] SET [Notes] = @Notes WHERE [Id] = @id";
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.Parameters.AddWithValue("@Notes", notes);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating Notes", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnInsertNotes_Click(object sender, EventArgs e)
        {
            UpdateNotes(hfJSTOrder.Value, txtNotes2.Text, ViewState["CourseType"].ToString() == "Elective credit" ? true : false);
            rgMilitaryCredits.Rebind();
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {


            ProcessCombined(hfJSTOrder.Value, 1);
            rgMilitaryCredits.Rebind();
        }

        protected void btnConfirmUndo_Click(object sender, EventArgs e)
        {


            ProcessCombined(hfJSTOrder.Value, 0);
            rgMilitaryCredits.Rebind();
        }

        private void ProcessCombined(string id, int type)
        {
            try
            {
                // Get the list of IDs from ViewState
                var idList = ViewState["VeteranCreditRecommendationIDList"] as string;

                if (string.IsNullOrWhiteSpace(idList))
                {
                    throw new InvalidOperationException("No IDs found in ViewState.");
                }

                // Convert the string into a list of integers safely
                var ids = idList.Split(',')
                                .Select(s => s.Trim())  // Trim spaces
                                .Where(s => int.TryParse(s, out _)) // Ensure only valid integers
                                .Select(int.Parse)
                                .ToList();

                if (ids.Count == 0)
                {
                    throw new InvalidOperationException("Invalid IDs format.");
                }

                var tableName = "veterancreditrecommendations";

                // Create SQL query dynamically with parameterized values
                var idParameters = string.Join(",", ids.Select((_, i) => $"@id{i}"));
                var sql = $"UPDATE [dbo].[{tableName}] SET [DNA] = @type WHERE [veteranid] = @id AND id IN ({idParameters})";

                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@id", DecryptVetID_SI(Request["VeteranID"]));
                        cmd.Parameters.AddWithValue("@type", type);

                        // Add parameters dynamically
                        for (int i = 0; i < ids.Count; i++)
                        {
                            cmd.Parameters.AddWithValue($"@id{i}", ids[i]);
                        }

                        // Execute the query
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "Updating Notes", Logger.GetStandardErrorMessageEnding(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }


        protected void btnNAAll_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[CollegeNACreditRecommentations] ([AceID],[Criteria],[CollegeID]) VALUES (@AceID, @Criteria, @CollegeID)", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@AceID", hfAceID2.Value);
                        //cmd.Parameters.AddWithValue("@TeamRevd", Convert.ToDateTime(hfTeamRevd.Value));
                        cmd.Parameters.AddWithValue("@Criteria", hfCriteria.Value);
                        cmd.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "adding NA Credit Recomentation", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnNAOnlyOne_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[VeteranCreditRecommendations] SET [DNA] = CAST(1 AS BIT) WHERE [VeteranId] = @VeteranId AND [Id] = @id", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VeteranId", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@id", hfJSTOrder.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating Credit Recommendations", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        protected void btnApplicableAll_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(" DELETE FROM [dbo].[CollegeNACreditRecommentations] WHERE [AceID] = @AceID AND [TeamRevd] = @TeamRevd AND [Criteria] = @Criteria AND [CollegeID] = @CollegeID", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@AceID", hfAceID2.Value);
                        cmd.Parameters.AddWithValue("@TeamRevd", Convert.ToDateTime(hfTeamRevd.Value));
                        cmd.Parameters.AddWithValue("@Criteria", hfCriteria.Value);
                        cmd.Parameters.AddWithValue("@CollegeID", hfCollegeID.Value);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[VeteranCreditRecommendations] SET [DNA] = NULL WHERE [VeteranId] = @VeteranId AND [Id] = @id", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VeteranId", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@id", hfJSTOrder.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating Credit Recommendation status", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnApplicableOnlyOne_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))


                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[VeteranCreditRecommendations] SET [DNA] = CAST(0 AS BIT) WHERE [VeteranId] = @VeteranId AND [Id] = @id", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VeteranId", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@id", hfJSTOrder.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating Applicable status", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnReverseElective_Click(object sender, EventArgs e)
        {
            try
            {
                Controllers.VeteranEligibleCredits.DeleteVeteranEligibleCredit(hfVeteranID.Value, hfExhibitID.Value, hfOutlineID.Value, hfCriteria.Value);
                rgMilitaryCredits.Rebind();
                rnElegibleCredits.Text = "Eligible credits were reversed";
                rnElegibleCredits.Show();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "reversing elegibility", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rnElegibleCredits.Text = ex.Message;
                rnElegibleCredits.Show();
            }
        }
        protected void btnDeleteExhibit_Click(object sender, EventArgs e)
        {
            DeleteCreditRecommendation(hfDeleteId.Value, hfDeleteCriteriaId.Value, hfVeteranID.Value);
            rgMilitaryCredits.Rebind();
            rgVeteranOccupations.Rebind();
        }
        protected void btnDeleteMAPExhibit_Click(object sender, EventArgs e)
        {
            DeleteVeteranMAPExhibit(hfDeleteId.Value, hfVeteranID.Value);
            rgMilitaryCredits.Rebind();
            rgVeteranOccupations.Rebind();
        }
        protected void DeleteCreditRecommendation(string id, string criteria_id, string veteran_id)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("DeleteVeteranExhibit", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ExhibitId", id);
                        cmd.Parameters.AddWithValue("@CriteriaID", criteria_id);
                        cmd.Parameters.AddWithValue("@VeteranID", veteran_id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "deleting Credit Recommentation", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        protected void DeleteVeteranMAPExhibit(string exhibitId, string veteran_id)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("DeleteVeteranMAPExhibit", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ExhibitId", exhibitId);
                        cmd.Parameters.AddWithValue("@VeteranID", veteran_id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "deleting Veteran MA Exhibit", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        protected void btnAdjustCredit_Click(object sender, EventArgs e)
        {
            try
            {
                string ids = hfIDCreditRecomendationsAdjust.Value;

                ids = ids == string.Empty ? string.Empty : ids.Remove(ids.Length - 1);

                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UpdateVeteranCreditRecommendationsAdjusted", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdParent", hfIDParent.Value);
                        cmd.Parameters.AddWithValue("@ids", ids);
                        cmd.ExecuteNonQuery();
                    }
                }

                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "adjusting Credits", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        protected void btnDefaultAreaCreditNotApplicable(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[ElegibleCredits] SET [DNA] = CAST(1 AS BIT) WHERE VeteranID = @VeteranID AND DefaultAreaEGlobalCreditID = @veteranEligibleID", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@veteranEligibleID", hfveteranEligibleID.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating not applicable status", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        protected void btnReverseDefaultAreaCreditNotApplicable(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[ElegibleCredits] SET [DNA] = CAST(0 AS BIT) WHERE VeteranID = @VeteranID AND DefaultAreaEGlobalCreditID = @veteranEligibleID", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@veteranEligibleID", hfveteranEligibleID.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "reversing not applicable status", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }


        #endregion
        #endregion

        #region OBSOLETE METHODS
        public Color ToggleColor(Color color)
        {
            Color col = new Color();
            if (color == Color.AliceBlue)
            {
                col = Color.White;
            }
            else
            {
                col = Color.AliceBlue;
            }
            return col;
        }
        protected void rgVeteranDocs_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = e.Item as GridDataItem;
                ScriptManager.GetCurrent(Page).RegisterPostBackControl(item["AttachmentColumn"].Controls[0]);
            }
        }
        private void UpdateStudentSummary()
        {
            //using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            //{
            //    const string statement = "UPDATE [dbo].[Veteran] SET [ProgramStudy] = @ProgramStudy, [EducationalBenefits] = @EducationalBenefits, [FinancialAide] = @FinancialAide, [CounselingAppt] = @CounselingAppt, [Orientation] = @Orientation, [Assessment] =@Assessment, [Notes] = @Notes WHERE id = @VeteranID";

            //    using (var cmd = new SqlCommand() { Connection = connection, CommandText = statement })
            //    {
            //        cmd.Parameters.AddWithValue("@ProgramStudy", ddlProgram.SelectedValue);
            //        //cmd.Parameters.AddWithValue("@EducationalBenefits", rcbEducationalBenefits.SelectedValue);
            //        cmd.Parameters.AddWithValue("@FinancialAide", ddlFinancial.SelectedValue == "1" ? true : false);
            //        cmd.Parameters.AddWithValue("@CounselingAppt", ddlConseling.SelectedValue == "1" ? true : false);
            //        cmd.Parameters.AddWithValue("@Orientation", ddlOrientation.SelectedValue == "1" ? true : false);
            //        cmd.Parameters.AddWithValue("@Assessment", ddlAssessment.SelectedValue == "1" ? true : false);
            //        cmd.Parameters.AddWithValue("@Notes", reNotes.Content);
            //        cmd.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);

            //        try
            //        {
            //            connection.Open();
            //            int NewIdentifier = Convert.ToInt32(cmd.ExecuteScalar());

            //        }
            //        catch (Exception ex)
            //        {
            //            throw;
            //        }
            //    }
            //}
        }
        private void GetStudentSummary()
        {
            try
            {
                List<String> rows = new List<String>();
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    string query = "SELECT ISNULL(v.FirstName,'') + ' ' + ISNULL(v.MiddleName,'') + ' ' + ISNULL(v.LastName,'')  AS NAME, [CCCApplication], [ProgramStudy], [EducationalBenefits], [FinancialAide],[CounselingAppt],[Orientation],[Assessment],[Notes] FROM Veteran as v where v.id = @VeteranID";
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;
                    connection.Open();

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        txtName.Text = dt.Rows[0].ItemArray[0].ToString();
                        if (dt.Rows[0].ItemArray[2].ToString() != "")
                        {
                            //ddlProgram.SelectedValue = dt.Rows[0].ItemArray[2].ToString();
                        }
                        //if (dt.Rows[0].ItemArray[3].ToString() != "")
                        //{
                        //    rcbEducationalBenefits.SelectedValue = dt.Rows[0].ItemArray[3].ToString();
                        //}
                        ddlFinancial.SelectedValue = dt.Rows[0].ItemArray[4].ToString() == "True" ? "1" : "0";
                        ddlConseling.SelectedValue = dt.Rows[0].ItemArray[5].ToString() == "True" ? "1" : "0";
                        ddlOrientation.SelectedValue = dt.Rows[0].ItemArray[6].ToString() == "True" ? "1" : "0";
                        ddlAssessment.SelectedValue = dt.Rows[0].ItemArray[7].ToString() == "True" ? "1" : "0";
                        reNotes.Content = dt.Rows[0].ItemArray[8].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "getting Student summary", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        private bool ExistID(string id, bool update)
        {
            bool result;
            if (update && hfidn.Value == id)
            {
                result = false;
            }
            else
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand command = new SqlCommand("SELECT TOP (1) * FROM [dbo].[Veteran] WHERE [StudentID] = '" + id + "'", connection);
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        result = true;
                    }
                    else
                    {
                        result = false;
                    }
                    reader.Close();
                }
            }
            return result;
        }
        private bool ExistsDD214(string id)
        {
            bool result;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand("SELECT id FROM [VeteranDocuments] WHERE [VeteranID] = " + id + " AND [Field] = 'student_dd214'", connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
                reader.Close();
            }

            return result;
        }
        private bool ExistsJST(string id)
        {
            bool result;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand("SELECT id FROM [VeteranDocuments] WHERE [VeteranID] = " + id + " AND [Field] = 'student_joint_services'", connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
                reader.Close();
            }

            return result;
        }
        protected void rgSelected_ItemDataBound(object sender, GridItemEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            if (e.Item is GridDataItem)
            {
                GridDataItem dataBoundItem = e.Item as GridDataItem;
                if (dataBoundItem["ArticulationID"].Text == "0" && dataBoundItem["id"].Text != "0" && dataBoundItem["DefaultAreaEGlobalCreditID"].Text == "")
                {
                    dataBoundItem.BackColor = System.Drawing.Color.LightCyan;
                }
                HyperLink hp = (HyperLink)dataBoundItem.FindControl("hlExhibit");
                if (hp != null)
                {
                    hp.Text = dataBoundItem["AceExhibit"].Text;
                    hp.NavigateUrl = "";
                    hp.Attributes.Add("onclick", "event.stopPropagation();");
                    if (dataBoundItem["AceID"].Text != "")
                    {
                        hp.Attributes.Remove("onclick");
                        hp.NavigateUrl = $"javascript:showExhibitInfo('{dataBoundItem["ExhibitID"].Text}','{dataBoundItem["CreditRecommendationNormalized"].Text}')";
                    }
                }
            }
        }
        protected void rgSelected_ItemCommand(object sender, GridCommandEventArgs e)
        {
            RadGrid grid = (RadGrid)sender;
            try
            {
                if (e.CommandName == RadGrid.ExportToExcelCommandName)
                {
                    grid.ExportToExcel();
                }
                if (e.CommandName == "DeleteRow")
                {
                    GridDataItem itemDetail = e.Item as GridDataItem;
                    DeleteElegibleCredit(Convert.ToInt32(itemDetail["id"].Text));
                    rgSelected.Rebind();
                }
                if (e.CommandName == "Delete")
                {
                    if (grid.SelectedItems.Count <= 0)
                    {
                        rnElegibleCredits.Text = "Select an Articulation.";
                        rnElegibleCredits.Show();
                    }
                    else
                    {
                        if (e.CommandName == "Delete")
                        {
                            foreach (GridDataItem item in grid.SelectedItems)
                            {
                                DeleteElegibleCredit(Convert.ToInt32(item["id"].Text));
                            }
                            rgSelected.Rebind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "Articulation Grid " + e.CommandName, Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);

                rnElegibleCredits.Text = ex.ToString();
                rnElegibleCredits.Show();
            }
        }
        protected void DeleteElegibleCredit(int id)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("DeleteElegibleCredits", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "deleting Elegibility Credit", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton btn = (LinkButton)sender;
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand cmd = connection.CreateCommand();
                    connection.Open();
                    try
                    {
                        cmd.CommandText = "DELETE FROM [dbo].[VeteranDocuments] WHERE [id] = @id";
                        cmd.Parameters.AddWithValue("@id", btn.CommandArgument);
                        cmd.ExecuteScalar();
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
                // grab current amount of documents from student after deletion
                int documentCount = 0;
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    SqlCommand cmd = connection.CreateCommand();
                    cmd.CommandText = "SELECT id, filename, ISNULL(VeteranDocuments.DocumentTypeID, 0) AS 'DocumentTypeID', DocumentTypes.DocumentTypeDescription, CASE WHEN IsBlank = '1' AND VeteranDocuments.DocumentTypeID = 9 THEN '' ELSE 'display: none;' END AS IsBlank, CASE WHEN VeteranDocuments.FileName IS NULL THEN '' ELSE RIGHT(VeteranDocuments.FileName, CHARINDEX('.', REVERSE(VeteranDocuments.FileName)) - 1) END AS FileExtension FROM VeteranDocuments left join DocumentTypes on DocumentTypes.DocumentTypeID = VeteranDocuments.DocumentTypeID where VeteranID = @veteranid and VeteranID <> 0 and VeteranID IS NOT NULL";
                    cmd.Parameters.AddWithValue("@veteranid", hfVeteranID.Value);
                    connection.Open();
                    try
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                documentCount++;
                            }
                        }
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
                // simulate cpl doc status being clicked to grey when no more student documents
                if (documentCount <= 0)
                {
                    UpdateStudentStatus(1, 0);
                    hfCPLDoc.Value = "0";
                    divCPLDoc.Style.Remove("color");
                    if (hfNeedsFurtherReview.Value == "True")
                    {
                        divCPLDoc.Style.Add("color", "orange");
                        CPLIcon.Attributes.Add("title", "This JST from the Marine Corps includes multiple ranks. Please verify your student's rank on their JST and review the credit recommendations in the student profile to ensure CPL is properly awarded based on rank");
                    }
                    else
                    {
                        if (hfIsValidPDFFormat.Value == "False")
                        {
                            IsInvalidPDF();
                            CPLIcon.Attributes.Add("title", "This JST is not the original version from jst.doded.mil. Please review the eligible credits and add any missing credit recommendations manually, or upload an original JST");
                        }
                        else
                        {

                            CPLIcon.Attributes.Add("title", "CPL documents not verified");
                        }
                    }
                }
                rlvDocuments.DataBind();
                GetStatusStudent();
                rlDocUpload.Text = "";
                rgMilitaryCredits.DataBind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "deleting Veteran Document", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnElectiveUnits_Click(object sender, EventArgs e)
        {
            // Using the entire value of hfCriteria.Value
            string creditRecommendation = hfCriteria.Value.ToString();

            // Extract the numeric part at the beginning of the string for units
            var unitsPart = new String(creditRecommendation.TakeWhile(Char.IsDigit).ToArray());

            if (GlobalUtil.IsNumeric(unitsPart) && int.TryParse(unitsPart, out int units))
            {
                var outline_id = Controllers.Course.GetCourseIDByUnits(unitsPart, Convert.ToInt32(Session["CollegeID"]));

                if (Controllers.Course.CheckCourseIsElective(outline_id) != 1)
                {
                    rnElegibleCredits.Text = "You can only add elective courses";
                    rnElegibleCredits.Show();
                }
                else
                {
                    string unit_id = "0";
                    string note = radTextBoxNotes.Text;
                    string manualUnitText = string.IsNullOrWhiteSpace(hfManualUnits.Value)
                    ? unitsPart
                    : hfManualUnits.Value.Trim();


                    if (double.TryParse(manualUnitText, out double manualUnits))
                    {
                        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                        {
                            conn.Open();
                            string sql = @"
                            SELECT TOP 1 unit_id 
                            FROM tblLookupUnits 
                            WHERE ABS(CAST(unit AS float) - @Units) < 0.01
                              AND college_id = 1
                              AND unit_id IN (
                                  SELECT unit_id 
                                  FROM Course_IssuedForm 
                                  WHERE college_id = @CollegeID 
                                    AND subject_id = (
                                        SELECT subject_id 
                                        FROM tblSubjects 
                                        WHERE COLLEGE_ID = @CollegeID 
                                          AND SUBJECT = 'CPL' 
                                          AND iselective = 1
                                    )
                              )";


                            using (var cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@Units", manualUnits);
                                cmd.Parameters.AddWithValue("@CollegeID", Session["CollegeID"]);

                                var queryResult = cmd.ExecuteScalar();
                                if (queryResult != null)
                                {
                                    unit_id = queryResult.ToString();
                                }
                                else
                                {
                                    rnElegibleCredits.Text = "No matching elective unit found for the entered credits.";
                                    rnElegibleCredits.Show();
                                    return;
                                }
                            }
                        }
                    }



                    string manualUnitsStr = manualUnits.ToString("0.##", CultureInfo.InvariantCulture);
                    outline_id = Controllers.Course.GetCourseIDByUnits(manualUnitsStr, Convert.ToInt32(Session["CollegeID"]));


                    _ = int.TryParse(hfCriteriaId.Value, out var criteriaId);
                    var result = Controllers.VeteranEligibleCredits.AddVeteranEligibleCredits(
                        Convert.ToInt32(hfVeteranID.Value),
                        hfExhibitID.Value,
                        Convert.ToInt32(Session["UserID"].ToString()),
                        outline_id,
                        creditRecommendation,
                        Convert.ToInt32(unit_id),
                        8,
                        note,
                        criteriaId
                    );

                    if (result == -1)
                    {
                        rnElegibleCredits.Text = "Eligible credits already exist";
                        rnElegibleCredits.Show();
                    }
                    else
                    {
                        var course_description = "";
                        var course_data = norco_db.GetCourseInformation(outline_id);
                        foreach (var course in course_data)
                        {
                            course_description = $"{course.subject}-{course.course_number} {course.course_title}";
                        }

                        rnElegibleCredits.Text = "Success! You set this credit recommendation to elective credit.";
                        radTextBoxNotes.Text = "";
                        rnElegibleCredits.Show();
                        rgMilitaryCredits.DataBind();
                        hfManualUnits.Value = "";
                    }
                    radTextBoxNotes.Text = "";
                }
            }
            else
            {
                // Handle the case where the numeric part could not be extracted or is not valid
                rnElegibleCredits.Text = "Invalid credit recommendation format";
                rnElegibleCredits.Show();
                radTextBoxNotes.Text = "";
            }
        }
        #endregion

        protected void UpdateOptOut(bool opt_out)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[Veteran] SET [OptOut] = @OptOut WHERE [Id] = @VeteranId", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VeteranId", hfVeteranID.Value);
                        cmd.Parameters.AddWithValue("@OptOut", opt_out);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating vetran Opt Out", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }
        protected void rsbOptOut_CheckedChanged(object sender, EventArgs e)
        {
            //pnlMilitaryCredits.Visible = true;
            if (rsbOptOut.Checked == true)
            {
                pnlMilitaryCredits.Visible = false;
            }
            else
            {
                if (IsVRCStaff(Session["RoleID"].ToString()))
                {
                    pnlMilitaryCredits.Visible = false;
                }
                else
                {
                    pnlMilitaryCredits.Visible = true;
                }
            }
            UpdateOptOut((bool)rsbOptOut.Checked);
        }
        protected void btnUpdateGrid_Click(object sender, EventArgs e)
        {
            rgMilitaryCredits.DataBind();
        }
        // this code is no longer used - marked for deletion - ls 1/4/2025
        //public static int CountArticulatedCourses(string veteran_credit_recommendation_id)
        //{
        //    int result = 0;
        //    {
        //        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
        //        {
        //            SqlCommand cmd = connection.CreateCommand();
        //            connection.Open();
        //            try
        //            {
        //                cmd.CommandText = $"select [dbo].[CountArticultedCourses] ({veteran_credit_recommendation_id});";
        //                result = ((int)cmd.ExecuteScalar());
        //            }
        //            finally
        //            {
        //                connection.Close();
        //            }
        //        }
        //        return result;
        //    }
        //}

        protected void btnCancelElectiveUnits_Click(object sender, EventArgs e)
        {
            radTextBoxNotes.Text = "";
            string script = "function f(){ closeRadWindow(); Sys.Application.remove_load(f); }; Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }

        protected void btnCPLDoc_Click(object sender, EventArgs e)
        {
            if (hfCPLDoc.Value == "0")
            {
                if (hfNeedsFurtherReview.Value == "True")
                {
                    var script = "function f(){$find(\"" + modalConfirmCPLDoc.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
                else
                {
                    if (hfIsValidPDFFormat.Value == "False")
                    {
                        var script = "function f(){$find(\"" + modalConfirmCPLDoc.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                    }
                    else
                    {
                        UpdateStudentStatus(1, 1);
                        hfCPLDoc.Value = "1";
                        divCPLDoc.Style.Add("color", "green");
                        CPLIcon.Attributes.Add("title", "CPL documents successfully verified");
                    }
                }
            }
            else
            {
                UpdateStudentStatus(1, 0);
                hfCPLDoc.Value = "0";
                divCPLDoc.Style.Remove("color");
                if (hfNeedsFurtherReview.Value == "True")
                {
                    divCPLDoc.Style.Add("color", "orange");
                    CPLIcon.Attributes.Add("title", "This JST from the Marine Corps includes multiple ranks. Please verify your student's rank on their JST and review the credit recommendations in the student profile to ensure CPL is properly awarded based on rank");
                }
                else
                {
                    if (hfIsValidPDFFormat.Value == "False")
                    {
                        IsInvalidPDF();
                        CPLIcon.Attributes.Add("title", "This JST is not the original version from jst.doded.mil. Please review the eligible credits and add any missing credit recommendations manually, or upload an original JST");
                    }
                    else
                    {

                        CPLIcon.Attributes.Add("title", "CPL documents not verified");
                    }
                }
            }
            rlvDocuments.DataBind();
        }

        protected void btnConfirmCPLDoc_Click(object sender, EventArgs e)
        {
            UpdateStudentStatus(1, 1);
            hfCPLDoc.Value = "1";
            divCPLDoc.Style.Add("color", "green");
            RemoveCssClass(divCPLDoc, "fa-triangle-exclamation");
            RemoveCssClass(CPLIcon, "fa-triangle-exclamation");
            CPLIcon.Attributes.Add("class", "fa-solid fa-check-circle fa-2xl");
            CPLIcon.Attributes.Add("title", "CPL documents successfully verified");
        }

        protected void RadScriptManager1_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
        {
            Logger.LogException_Popup(e.Exception, "Student", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, 0, Convert.ToInt32(Session["UserID"]), null);
        }

        protected void ConfirmCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            // Enable or disable the upload button based on the checkbox state
            rauDocuments.Enabled = confirmCheckbox.Checked;
        }

        protected void ValidateCheckbox(object source, ServerValidateEventArgs args)
        {
            args.IsValid = confirmCheckbox.Checked;
        }

        protected void rlvDocuments_ItemDataBound(object sender, RadListViewItemEventArgs e)
        {
            if (e.Item is RadListViewDataItem)
            {
                RadListViewDataItem dataItem = (RadListViewDataItem)e.Item;
                string veteranID = DataBinder.Eval(dataItem.DataItem, "id").ToString();
                Debug.WriteLine("veteranID: " + veteranID);
                string extension = DataBinder.Eval(dataItem.DataItem, "FileExtension").ToString();
                var btnDownload2 = dataItem.FindControl("btnDownload2") as LinkButton;
                var iconEye = dataItem.FindControl("iconEye") as HtmlGenericControl;
                if (btnDownload2 != null)
                {
                    if (extension.ToLower() != "pdf")
                    {
                        btnDownload2.Enabled = false;
                        btnDownload2.Style.Add("color", "gray");
                        iconEye.Attributes["class"] = "fa fa-eye-slash";
                        btnDownload2.ToolTip = "Preview only availble for PDF files.";
                        iconEye.Style["color"] = "gray";
                    }
                    else
                    {
                        string url = $"'/modules/popups/ViewDocument.aspx?VeteranID={veteranID}'";
                        btnDownload2.OnClientClick = $"javascript:openPopupWindow({url}, 1100, 700, true); return false;";
                    }
                }
                RadDropDownList ddlDocumentType = dataItem.FindControl("ddlDocumentType") as RadDropDownList;
                ddlDocumentType.Enabled = false;
                if (hfPotentialStudent.Value == "True")
                {
                    ddlDocumentType.Enabled = true;
                }
            }
        }
        protected void rgMilitaryCredits_SortCommand(object sender, GridSortCommandEventArgs e)
        {
            GridTableView tableView = e.Item.OwnerTableView;
            if (e.SortExpression == "EligibleCredits" || e.SortExpression == "CreditsInReview" || e.SortExpression == "Units" || e.SortExpression == "Transcribed" || e.SortExpression == "CplPlanStatus")
            {
                e.Canceled = true;
                GridSortExpression expression = new GridSortExpression();
                expression.FieldName = e.SortExpression;

                GridSortExpression sortExpressionFound;
                bool trySortExpression = tableView.SortExpressions.TryGetExpression(e.SortExpression, out sortExpressionFound);


                if (tableView.SortExpressions.Count == 0 || trySortExpression == false)
                {
                    expression.SortOrder = GridSortOrder.Descending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.None)
                {
                    expression.SortOrder = GridSortOrder.Descending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.Descending)
                {
                    expression.SortOrder = GridSortOrder.Ascending;
                }
                else if (tableView.SortExpressions.GetExpression(e.SortExpression).SortOrder == GridSortOrder.Ascending)
                {
                    expression.SortOrder = GridSortOrder.None;
                }
            }

            if (e.SortExpression == "CplPlanStatusOrder")
            {
                GridSortExpression sortExpr;
                bool exists = tableView.SortExpressions.TryGetExpression("CplPlanStatusOrder", out sortExpr);

                e.Canceled = true; // We always cancel the default sort to control the cycle.

                // Determines the following state of order
                GridSortOrder nextOrder;
                if (!exists || sortExpr == null || sortExpr.SortOrder == GridSortOrder.None)
                {
                    nextOrder = GridSortOrder.Descending;
                }
                else if (sortExpr.SortOrder == GridSortOrder.Descending)
                {
                    nextOrder = GridSortOrder.Ascending;
                }
                else // Ascending
                {
                    nextOrder = GridSortOrder.None;
                }

                tableView.SortExpressions.Clear();

                if (nextOrder != GridSortOrder.None)
                {
                    GridSortExpression expr = new GridSortExpression
                    {
                        FieldName = "CplPlanStatusOrder",
                        SortOrder = nextOrder
                    };
                    tableView.SortExpressions.Add(expr);
                }

                tableView.Rebind();
                return;
            }
        }

        protected void btnDoRecRepeat_Click(object sender, EventArgs e)
        {
            try
            {



                foreach (var fila in rgDuplicateRecs.Items)
                {

                    GridDataItem item = (GridDataItem)fila;

                    // Buscar el control RadRadioButton en la fila
                    RadRadioButton rbDuplicateRec = (RadRadioButton)item.FindControl("rbDuplicateRec");

                    if (rbDuplicateRec != null)
                    {
                        // Acceder a los atributos personalizados si los necesitas
                        string aceID = rbDuplicateRec.Attributes["data-aceid"];
                        string criteria = rbDuplicateRec.Attributes["data-criteria"];
                        string teamRevd = rbDuplicateRec.Attributes["data-teamrevd"];
                        string jstOrder = rbDuplicateRec.Attributes["data-jstorder"];


                        int isChecked = 1;
                        if (jstOrder == hfJSTOrder.Value)
                        {
                            isChecked = 0;
                        }

                        using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                        {
                            connection.Open();

                            using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[VeteranCreditRecommendations] SET [DNA] = " + isChecked + " WHERE [VeteranId] = @VeteranId AND [Id] = @id", connection))

                            {
                                cmd.CommandType = CommandType.Text;
                                cmd.Parameters.AddWithValue("@VeteranId", hfVeteranID.Value);
                                cmd.Parameters.AddWithValue("@id", jstOrder);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Puedes hacer algo con el control, por ejemplo, imprimir en consola

                        System.Diagnostics.Debug.WriteLine($"Fila {item.ItemIndex}: AceID={aceID}, Criteria={criteria}, TeamRevd={teamRevd}, JSTOrder={jstOrder}");
                    }
                }
                rgMilitaryCredits.Rebind();
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "updating Credit Recommendations", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void ddlDocumenttype_SelectedIndexChanged(object sender, DropDownListEventArgs e)
        {
            RadDropDownList ddlDocumentType = sender as RadDropDownList;
            RadListViewDataItem item = ddlDocumentType.NamingContainer as RadListViewDataItem;

            if (item != null)
            {
                int documentID = int.Parse(ddlDocumentType.DefaultMessage);
                int documentTypeID = int.Parse(ddlDocumentType.SelectedValue);
                UpdateStudentDocument(documentID, documentTypeID);
                rlvDocuments.DataBind();
            }
        }

        private void UpdateStudentDocument(int id, int documentTypeID)
        {
            try
            {
                using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE VeteranDocuments SET DocumentTypeID = @DocumentTypeID WHERE id = @id", connection))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@DocumentTypeID", documentTypeID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException_Popup(ex, "Updating Student Document ", Logger.GetStandardErrorMessageEnding().ToString(), RadWindowManager1, 1, _MenuID, Convert.ToInt32(Session["UserID"]), null);
            }
        }

        protected void btnHiddenPostback_Click(object sender, EventArgs e)
        {
            GetStatusStudent();
        }

        private bool IsPotentialDuplicate()
        {
            bool result = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("CheckVeteranPotentialDuplicate", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    if (reader.HasRows)
                    {
                        if (reader["IsPotentialDuplicate"] is bool)
                        {
                            result = (bool)reader["IsPotentialDuplicate"];
                        }
                        else
                        {
                            result = false;
                        }
                    }
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        private int getServiceNameByID(string ServiceName)
        {
            int result = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = connection.CreateCommand();
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand("select id from LookupService where code=@ServiceName", connection);
                    command.CommandType = CommandType.Text;
                    command.Parameters.AddWithValue("@ServiceName", ServiceName);
                    SqlDataReader reader = command.ExecuteReader();
                    reader.Read();
                    if (reader.HasRows)
                    {
                            result = (Int32)reader["id"];
                    }
                }
                finally
                {
                    connection.Close();
                }
            }
            return result;
        }

        private bool HasEnhancedAccess()
        {
            // Check for explicit superuser/administrator flags
            bool isSuperUser = (Session["isSuperUser"] != null && Convert.ToBoolean(Session["isSuperUser"])) ||
                              (Session["isAdministrator"] != null && Convert.ToBoolean(Session["isAdministrator"])) ||
                              (Session["SuperUser"] != null && Convert.ToBoolean(Session["SuperUser"]));

            // Check if user is an ambassador - ambassadors should always have enhanced access
            bool isAmbassador = Session["RoleName"] != null && Session["RoleName"].ToString() == "Ambassador";

            // Return true if user is either a superuser or ambassador
            return isSuperUser || isAmbassador;
        }
    }
}
