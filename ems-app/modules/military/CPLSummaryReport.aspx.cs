using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using SendGrid.Helpers.Mail;
using System.Net;
using System.Web;
using System.Web.UI;

namespace ems_app.modules.military
{
    public partial class CPLSummaryReport : System.Web.UI.Page
    {
        private double total;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["VeteranID"]!=null)
                {
                    hfCollege.Value = Session["CollegeID"].ToString();
                    hfVeteranID.Value = Session["VeteranID"].ToString();
                    hCollegeName.Text += Session["College"].ToString();
                    GetStudent(hfVeteranID.Value);
                    total = 0;

                    hfCourse.Value = GetDataCourse();
                    hfOccupational.Value = GetDataOccupational();
                    hfOccupationalElectives.Value = GetDataOccupationalElectives();
                    hfTotal.Value = total.ToString();
                    GetMAPCohortInformation();

                

                    GetStudentCredits();
                    GetStatusStudent();
                    GetMAPCohortInformation();
                    bool isNonCredit = false;
                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        string sql = "SELECT CreditCollegeType FROM LookupColleges WHERE CollegeID = @CollegeID";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@CollegeID", hfCollege.Value);

                        conn.Open();
                        var result = cmd.ExecuteScalar();
                        string creditCollegeType = result != null ? result.ToString() : null;
                        isNonCredit = creditCollegeType != null && creditCollegeType.Equals("Non-Credit", StringComparison.OrdinalIgnoreCase);

                    }

                    string userData = "";
                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
                    {
                        string sql = "SELECT CONCAT(u.FirstName, ' ',u.LastName) as uFullName FROM TBLUSERS u WHERE u.UserID = @UserID";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                        conn.Open();
                        var result = cmd.ExecuteScalar();
                        userData = result != null ? result.ToString() : null;
                        Session["userData"] = userData;
                    }

                    var grid = rgApprovedCredits.MasterTableView;

                    litHeader.Text = isNonCredit
                       ? "<h2 class='section-header p-2 text-center'>Potential Credits at Credit-Bearing Colleges</h2>"
                       : "<h2 class='section-header p-2 text-center'>Credit Recommendations Not Applied</h2>";

                    // Show columns for Non-Credit Colleges
                    grid.GetColumn("PotentialColleges").Visible = isNonCredit;
                    grid.GetColumn("PotentialCredits").Visible = isNonCredit;
                    grid.GetColumn("Course").Visible = isNonCredit;
                    grid.GetColumn("Source").Visible = isNonCredit;

                    // Hide Columns for Non-Credit Colleges
                    pnlAppliedMapCredits.Visible = !isNonCredit;
                    pnlTranscriptionNote.Visible = !isNonCredit;
                    pnlAppliedCreditsLabel.Visible = !isNonCredit;
                    grid.GetColumn("Level").Visible = !isNonCredit;
                    grid.GetColumn("VersionNumber").Visible = !isNonCredit;

                    string message = "Hi,\r\n" +
                    "The credit for prior learning (CPL) report is now available for one of your students. It can be accessed through the attached document.\r\n\r\n" +
                    "If you have any questions about this plan, please reach out to me or the MAP support team (mapsupport@theinfotechpartners.com).\r\n\r\n" +
                    "Best,\r\n" + userData;

                    txtMessage.Text = message;

                    string reportName = isNonCredit ? "NonCreditCPL" : "MilitaryCredits";

                    var url = $"'../reports/{reportName}.aspx?VeteranID={hfVeteranID.Value}&CollegeID={hfCollege.Value}&CounselorEmail={rlCounselorEmail.Text.Trim()}'";

                    btnPrintMilitaryCredits.OnClientClick = $"javascript:OpenPopupWindow({url},1000,600,false)";

                    Session.Remove("VeteranID");
                    HttpCookie cookie = new HttpCookie("VeteranID");
                    cookie.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(cookie);

                }
                else
                {
                    Response.Redirect("~/modules/dashboard/Default.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
                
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
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand("GetStudentStatus", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@collegeid", hfCollege.Value);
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
                        divCPLDoc.Style.Add("color", "green");
                        divCPLDoc.Attributes.Add("title", "CPL documents successfully verified");

                    }
                    else
                    {
                        if (dr["NeedsFurtherReview"].ToString() == "True")
                        {
                            divCPLDoc.Style.Add("color", "orange");
                            divCPLDoc.Attributes.Add("title", "This JST from the Marine Corps includes multiple ranks. Please verify your student's rank on their JST and review the credit recommendations in the student profile to ensure CPL is properly awarded based on rank");
                        } else
                        {
                            if ( HaveVeteranDocs(Convert.ToInt32(hfVeteranID.Value)) && dr["IsValidPDFFormat"].ToString() == "False")
                            {
                                IsInvalidPDF();
                            }
                            else
                            {
                                divCPLDoc.Style.Remove("color");
                            }
                        }
                    }
                    rlDocUpload.Text = dt.Rows[0].ItemArray[1].ToString();

                    if (dt.Rows[0].ItemArray[2].ToString().Trim() == "1")
                    {
                        divEdPlan.Style.Add("color", "green");
                    }
                    else
                    {
                        divEdPlan.Style.Remove("color");
                    }
                    rlEdPlan.Text = dt.Rows[0].ItemArray[3].ToString();

                    if (dt.Rows[0].ItemArray[6].ToString().Trim() == "1")
                    {
                        divAnalysis.Style.Add("color", "green");
                    }
                    else
                    {
                        divAnalysis.Style.Remove("color");
                    }
                    rlAnalysis.Text = dt.Rows[0].ItemArray[7].ToString();

                    if (dt.Rows[0].ItemArray[10].ToString().Trim() == "1")
                    {
                        divCounselor.Style.Add("color", "green");
                    }
                    else
                    {
                        divCounselor.Style.Remove("color");
                    }
                    rlCounselor.Text = dt.Rows[0].ItemArray[11].ToString();

                    if (dt.Rows[0].ItemArray[12].ToString().Trim() == "1")
                    {
                        divStudent.Style.Add("color", "green");
                    }
                    else
                    {
                        divStudent.Style.Remove("color");
                    }
                    rlStudent.Text = dt.Rows[0].ItemArray[13].ToString();

                    if (dt.Rows[0].ItemArray[14].ToString().Trim() == "1")
                    {
                        divTranscribed.Style.Add("color", "green");
                    }
                    else
                    {
                        divTranscribed.Style.Remove("color");
                    }
                    rlTranscribed.Text = dt.Rows[0].ItemArray[15].ToString();
                }
            }
        }

        private void GetStudentCredits()
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand command = new SqlCommand("GetStudentCredits", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@id", hfVeteranID.Value);
                command.Parameters.AddWithValue("@CollegeID", hfCollege.Value);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;

                connection.Open();

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    rlAppliedCredits.Text = $"Applied Credits : {dt.Rows[0].ItemArray[1].ToString().Trim()}";
                }
            }
        }

        private void GetStudent(string id)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                //SqlCommand command = new SqlCommand("SELECT [FirstName],[MiddleName],[LastName],[StudentID],[MobilePhone],[Email],[ServiceID] FROM [dbo].[Veteran] WHERE [id] = '" + id + "'", connection);
                SqlCommand command = new SqlCommand("SELECT V.id, [FirstName],[MiddleName],[LastName],[StudentID],[MobilePhone],[Email],[ServiceID], V.EducationalBenefits, EB.Description as 'educational benefits', (SELECT STRING_AGG(C.CPLTypeDescription, ', ') FROM VeteranCPLType VCT JOIN CPLType C ON VCT.CPLType = C.ID WHERE VeteranID = V.id AND VCT.Value = 1) as 'cpltype', (SELECT STRING_AGG(LM.CPLModeofLearningDescription, ', ') FROM VeteranLearningMode VLM JOIN CPLModeofLearning LM ON VLM.LearningMode = LM.ID WHERE VeteranID = V.id AND VLM.Value = 1) as 'LearningMode', LS.Description as 'branch', (SELECT STUFF((SELECT ',' + PIF.program FROM VeteranProgramStudy VPS JOIN Program_IssuedForm PIF ON VPS.ProgramStudy = PIF.program_id WHERE VPS.VeteranID = v.id FOR XML PATH('')) ,1,1,'')) AS program, ISNULL(V.TransferDestination,'') AS TransferDestination, V.MobilePhone, V.OriginID, VO.Description as 'origin', STUFF((CASE WHEN VPG.LocalAAAS = 1 THEN ', LocalAAAS' ELSE '' END + CASE WHEN VPG.ADT = 1 THEN ', ADT' ELSE '' END + CASE WHEN VPG.CSU = 1 THEN ', CSU' ELSE '' END + CASE WHEN VPG.UC = 1 THEN ', UC' ELSE '' END + CASE WHEN VPG.Certificate = 1 THEN ', Certificate' ELSE '' END + CASE WHEN VPG.CareerAdvancement = 1 THEN ', Career Advancement' ELSE '' END + CASE WHEN VPG.Other = 1 THEN ', Other' ELSE '' END), 1, 1, '') AS programgoals, CS.Description AS cplstatus, ( SELECT CASE statusid WHEN 1 THEN 'CPL Docs' WHEN 2 THEN 'Ed Plan' WHEN 4 THEN 'Analysis' WHEN 6 THEN 'Counselor' WHEN 7 THEN 'Student' WHEN 8 THEN 'Transcribed' ELSE '' END AS CPLStatus FROM (SELECT MAX(statusid) AS statusid FROM [dbo].[VeteranStatusLog] WHERE veteranid = V.id) AS a ) as CPLStatusTracker, (SELECT STRING_AGG(dt.documenttypeDescription, ', ') from VeteranDocuments vd left outer join DocumentTypes dt on vd.DocumentTypeID = dt.documenttypeid where vd.VeteranID = V.id ) as 'Documents', v.StudentPlanNotes, (SELECT CatalogYear FROM LookupCatalogYear AS cy WHERE cy.ID = V.CatalogYear) FROM Veteran AS V LEFT JOIN EducationalBenefits EB ON V.EducationalBenefits = EB.ID LEFT JOIN LookupService LS ON V.ServiceID = LS.id LEFT JOIN VeteranOrigin VO ON V.OriginID = VO.ID LEFT JOIN VeteranProgramGoals VPG ON VPG.VeteranID = V.id LEFT JOIN CPLStatus CS ON V.CPLStatusID = CS.ID WHERE  V.id = '" + id + "'", connection);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                connection.Open();

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    rlEmail.Text += dt.Rows[0].ItemArray[6].ToString().Trim();
                    rlCPLType.Text += dt.Rows[0].ItemArray[10].ToString().Trim();
                    rlLearningMode.Text += dt.Rows[0].ItemArray[11].ToString().Trim();
                    rlID.Text += dt.Rows[0].ItemArray[4].ToString().Trim();
                    rlBranch.Text += dt.Rows[0].ItemArray[12].ToString().Trim();
                    rlPhone.Text += dt.Rows[0].ItemArray[5].ToString().Trim();
                    rlCPLStatus.Text += dt.Rows[0].ItemArray[19].ToString().Trim();
                    rlname.Text += dt.Rows[0].ItemArray[1].ToString().Trim();
                    rlLastName.Text += dt.Rows[0].ItemArray[3].ToString().Trim();
                    rlTransferDestination.Text += dt.Rows[0].ItemArray[14].ToString().Trim();
                    rlProgramGoals.Text += dt.Rows[0].ItemArray[18].ToString().Trim();
                    rlProgramStudy.Text += dt.Rows[0].ItemArray[13].ToString().Trim();
                    rlUploadedDocs.Text += dt.Rows[0].ItemArray[21].ToString().Trim();
                    rlCPLStatus.Text += dt.Rows[0].ItemArray[20].ToString().Trim();
                    rlNotes.Text += dt.Rows[0].ItemArray[22].ToString().Trim();
                    rlCatalogYear.Text += dt.Rows[0].ItemArray[23].ToString().Trim();
                }
            }
        }

        private string GetDataCourse()
        {
            List<String> rows = new List<String>();
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string query = "SELECT DISTINCT a.AceID + ' ' + a.Title, u.unit , [subject] + '-' + course_number + ' ' + course_title, u.unit FROM VeteranACECourse as v \n" +
                               "INNER JOIN ACEExhibit as ae on ae.AceID = v.AceID \n" +
                               "INNER JOIN Articulation as a on a.aceid = ae.AceID and a.TeamRevd = ae.TeamRevd \n" +
                               "INNER JOIN Course_IssuedForm as c on c.outline_id = a.outline_id and c.status = 0 and c.college_id = 1 \n" +
                               "INNER JOIN tblSubjects as s on s.subject_id = c.subject_id \n" +
                               "INNER JOIN Stages as st on a.ArticulationStage = st.id and st.[Order] = 4 \n" +
                               "INNER JOIN tblLookupUnits u on c.unit_id = u.unit_id \n" +
                               "WHERE v.veteranid = @VeteranID and a.Articulate = 1";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                connection.Open();

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow dataRow in dt.Rows)
                {
                    rows.Add(string.Join(";", dataRow.ItemArray.Select(item => item.ToString())));
                    total += Convert.ToDouble(dataRow.ItemArray[3]);
                }
            }

            return string.Join("|", rows.Select(item => item.ToString()));
        }
        private string GetDataOccupational()
        {
            List<String> rows = new List<String>();
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string query = "SELECT DISTINCT a.AceID + ' ' + a.Title, u.unit , [subject] + '-' + course_number + ' ' + course_title, u.unit FROM VeteranOccupation as v \n" +
                               "INNER JOIN ACEExhibit as ae on ae.Occupation = v.OccupationCode \n" +
                               "INNER JOIN Articulation as a on a.aceid = ae.AceID \n" +
                               "INNER JOIN Course_IssuedForm as c on c.outline_id = a.outline_id and c.status = 0 and c.college_id = 1 \n" +
                               "INNER JOIN tblSubjects as s on s.subject_id = c.subject_id \n" +
                               "INNER JOIN Stages as st on a.ArticulationStage = st.id and st.[Order] = 4 \n" +
                               "INNER JOIN tblLookupUnits u on c.unit_id = u.unit_id \n" +
                               "WHERE v.veteranid = @VeteranID and s.subject not in ('HES', 'CPL', 'MIL-SD', 'MIL-PE') and a.Articulate = 1";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                connection.Open();

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow dataRow in dt.Rows)
                {
                    rows.Add(string.Join(";", dataRow.ItemArray.Select(item => item.ToString())));
                    total += Convert.ToDouble(dataRow.ItemArray[3].ToString());
                }
            }

            return string.Join("|", rows.Select(item => item.ToString()));
        }
        private string GetDataOccupationalElectives()
        {
            List<String> rows = new List<String>();
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                string query = "SELECT DISTINCT a.AceID + ' ' + a.Title, u.unit , [subject] + '-' + course_number + ' ' + course_title, u.unit FROM VeteranOccupation as v \n" +
                               "INNER JOIN ACEExhibit as ae on ae.Occupation = v.OccupationCode \n" +
                               "INNER JOIN Articulation as a on a.aceid = ae.AceID \n" +
                               "INNER JOIN Course_IssuedForm as c on c.outline_id = a.outline_id and c.status = 0 and c.college_id = 1 \n" +
                               "INNER JOIN tblSubjects as s on s.subject_id = c.subject_id \n" +
                               "INNER JOIN Stages as st on a.ArticulationStage = st.id and st.[Order] = 4 \n" +
                               "INNER JOIN tblLookupUnits u on c.unit_id = u.unit_id \n" +
                               "WHERE v.veteranid = @VeteranID and s.subject in ('HES', 'CPL', 'MIL-SD', 'MIL-PE') and a.Articulate = 1";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@VeteranID", hfVeteranID.Value);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                connection.Open();

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow dataRow in dt.Rows)
                {
                    rows.Add(string.Join(";", dataRow.ItemArray.Select(item => item.ToString())));
                    total += Convert.ToDouble(dataRow.ItemArray[3]);
                }
            }

            return string.Join("|", rows.Select(item => item.ToString()));
        }


        protected void btnSendMail_Click(object sender, EventArgs e)
        {
            foreach (var item in txtSendEmail.Text.Split(';'))
            {
                if (!IsValidEmail(item.Trim()))
                {
                    rnMessages.Text = "Invalid email : " + item;
                    rnMessages.Show();
                    return;
                }
            }

            //  Determine if college is Non-Credit
            string creditCollegeType = "";
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand("SELECT CreditCollegeType FROM LookupColleges WHERE CollegeID = @CollegeID", connection))
                {
                    cmd.Parameters.AddWithValue("@CollegeID", hfCollege.Value);
                    var typeResult = cmd.ExecuteScalar();
                    creditCollegeType = typeResult != null ? typeResult.ToString() : "";
                }
            }

            // 📄 Choose report file path
            string reportPath = creditCollegeType != null && creditCollegeType.Equals("Non-Credit", StringComparison.OrdinalIgnoreCase)
                ? "reports\\NonCreditCPL.trdp"
                : "reports\\MilitaryCredits.trdp";

            var reportProcessor = new Telerik.Reporting.Processing.ReportProcessor();
            var deviceInfo = new System.Collections.Hashtable();
            var reportSource = new Telerik.Reporting.UriReportSource
            {
                Uri = reportPath
            };
            reportSource.Parameters.Add("CollegeID", hfCollege.Value);
            reportSource.Parameters.Add("VeteranID", hfVeteranID.Value);
            reportSource.Parameters.Add("CounselorEmail", rlCounselorEmail.Text.Trim());

            Telerik.Reporting.Processing.RenderingResult result = reportProcessor.RenderReport("PDF", reportSource, deviceInfo);

            if (!result.HasErrors)
            {
                string fileAttachedName = rlname.Text + "_" + rlLastName.Text + "_CPLReport.pdf";
                string studentName = rlname.Text + " " + rlLastName.Text;

                var att = new Attachment
                {
                    Content = Convert.ToBase64String(result.DocumentBytes),
                    Filename = fileAttachedName,
                    Type = "application/pdf",
                    Disposition = "attachment"
                };

                string userName = Session["userData"].ToString();
                if (GlobalUtil.SendEmail2("Credit For Prior Learning Report", $@"<p>Hi,</p>
                   <p>The credit for prior learning (CPL) report is now available for one of your students. It can be accessed through the attached document.</p>
                   <p>If you have any questions about this plan, please reach out to me or the MAP support team (mapsupport@theinfotechpartners.com)</p>
                   <p>Best,<br/>{userName}</p>
                   <p style=""color: red;"">Disclaimer: This email contains Personally Identifiable Information (PII) and educational records. Recipients are responsible for ensuring compliance with the Family Educational Rights and Privacy Act (FERPA).</p>", "mapadmin@mappingarticulatedpathways.org", txtSendEmail.Text, "", true, att))
                {
                    //rnMessages.Text = "Email sent successfully";
                    //rnMessages.Show();
                    txtSendEmail.Text = string.Empty;
                    string script = "function f(){ closeModal(); } window.onload = f;";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseRadWindow", script, true);

                }
                else
                {
                    rnMessages.Text = "No Email was sent, there were problems";
                    rnMessages.Show();
                    txtSendEmail.Text = string.Empty;
                }
            }
            else
            {
                rnMessages.Text = "Problems with the pdf: " + result.Errors.FirstOrDefault().Message;
                rnMessages.Show();
                return;
            }

        }

        bool IsValidEmail(string email)
        {

            string pattern = "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$";
            bool isValidFormat = System.Text.RegularExpressions.Regex.IsMatch(email, pattern);

            if (isValidFormat == false)
            {
                return false;
            }

            if (email.ToUpper().Contains("EDU") == false)
            {
                return false;
            }

            if (email.EndsWith("."))
            {
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        private bool HaveVeteranDocs(int veteranID)
        {
            bool exists = false;
            string queryString = "SELECT count(*) FROM VeteranDocuments" +
              " WHERE VeteranID = @VeteranID ";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(queryString, conn);
                conn.Open();

                cmd.Parameters.Add(new SqlParameter("@VeteranID", veteranID));

                exists = (int)cmd.ExecuteScalar() > 0;
            }

            return exists;
        }

        public DataTable GetMAPCohortInformation()
        {
            DataTable myDataTable = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand("GetMAPCohortInformation", conn);
                cmd.Parameters.Add("@CollegeID", SqlDbType.Int).Value = hfCollege.Value;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(myDataTable);
                if (myDataTable.Rows.Count > 0)
                {
                    rlCounselorEmail.Text = myDataTable.Rows[0]["CPL_COUNCELOR_CONTACT_EMAIL"].ToString().Trim();
                }
            }
            finally
            {
                conn.Close();
            }
            return myDataTable;
        }

    }
}